using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MnemoCalendar.Helpers;

public static class ConfigWriter
{
    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        WriteIndented = true
    };

    /// <summary>
    /// Update a single value in the .config file using a dot-separated path (e.g. "data.default.theme").
    /// </summary>
    public static void Update(string keyPath, string newValue)
    {
        if (string.IsNullOrWhiteSpace(keyPath))
            return;

        string filePath = PathHelper.BaseDirectory("mnemo.config.json");
        if (!File.Exists(filePath))
            return;

        string jsonString = File.ReadAllText(filePath);
        JsonNode? root = JsonNode.Parse(jsonString);
        if (root is not JsonObject)
            return;

        string[] segments = keyPath.Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 0)
            return;

        JsonNode? current = root;

        // Browse to the parent node of the key that is to be modified.
        for (int i = 0; i < segments.Length - 1; i++)
        {
            string segment = segments[i];
            if (current is not JsonObject obj)
                return;

            // Create path if it does not exist.
            if (obj[segment] is null)
            {
                obj[segment] = new JsonObject();
            }

            current = obj[segment];
        }

        // Assign new value for the desired key.
        if (current is JsonObject targetObject)
        {
            string leafKey = segments[^1];
            targetObject[leafKey] = newValue;

            File.WriteAllText(filePath, root.ToJsonString(WriteOptions));
        }
    }
}