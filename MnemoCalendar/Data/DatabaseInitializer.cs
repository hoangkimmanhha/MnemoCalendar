using System.IO;
using System.Windows;
using Microsoft.Data.Sqlite;
using MnemoCalendar.Helpers;
using MnemoCalendar.Repositories;
using MnemoCalendar.Models;

namespace MnemoCalendar.Data;

public class DatabaseInitializer
{
    /// <summary>
    /// Create database if it doesn't exist, then add default tags.
    /// </summary>
    public static void Initialize(string db = "database.main")
    {
        using var connection = new SqliteConnection(ConnectionStringBuilder.GetConnectionString(CreateDBFolder(db)));
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = File.ReadAllText(GetSchemaPath());
        command.ExecuteNonQuery();

        EnsureColumnExists(connection, "events", "reminder_minute", "TEXT NULL");

        // Add default tags.
        var sqliteTagRepository = new SqliteTagRepository(db);
        foreach (var (name, color) in ConfigReader.ParseDictionary("default.tag.items"))
        {
            sqliteTagRepository.CreateTag(new Tag
            {
                Name = name,
                ColorHex = color
            });
        }
    }

    private static void EnsureColumnExists(SqliteConnection connection, string tableName, string columnName, string columnDefinition)
    {
        using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = $"PRAGMA table_info({tableName});";

        bool exists = false;
        using (var reader = checkCmd.ExecuteReader())
        {
            while (reader.Read())
            {
                if (string.Equals(reader.GetString(1), columnName, StringComparison.OrdinalIgnoreCase))
                {
                    exists = true;
                    break;
                }
            }
        }

        if (!exists)
        {
            using var alterCmd = connection.CreateCommand();
            alterCmd.CommandText = $"ALTER TABLE {tableName} ADD COLUMN {columnName} {columnDefinition};";
            alterCmd.ExecuteNonQuery();
        }
    }

    private static string GetSchemaPath()
    {
        string schemaPath = PathHelper.BaseDirectory("Data", ConfigReader.Parse("schema")!);
        if (!File.Exists(schemaPath))
        {
            throw new FileNotFoundException("Cannot found schema file at: ", schemaPath);
        }

        return schemaPath;
    }
    /// <summary>
    /// Create database folder at "%LOCALAPPDATA%/MnemoCalendar/."
    /// </summary>
    /// <returns>string fullDatabasePath</returns>
    private static string CreateDBFolder(string db = "database.main")
    {
        Directory.CreateDirectory(PathHelper.LocalAppData()); // Create folder if not exists

        return PathHelper.LocalAppData(ConfigReader.Parse(db)!);
    }
}