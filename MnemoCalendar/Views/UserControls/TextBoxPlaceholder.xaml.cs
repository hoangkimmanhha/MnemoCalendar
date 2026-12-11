using System.Windows;
using System.Windows.Controls;

namespace MnemoCalendar.Views.UserControls;

public partial class TextBoxPlaceholder : UserControl
{
    public TextBoxPlaceholder()
    {
        InitializeComponent();
    }

    public string Placeholder
    {
        get { return (string)GetValue(PlaceholderProperty); }
        set { SetValue(PlaceholderProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Placeholder. This enables animation, styling, binding, etc...
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(TextBoxPlaceholder), new PropertyMetadata(string.Empty));

    public string Text
    {
        get { return (string)GetValue(TextProperty); }
        set { SetValue(TextProperty, value); }
    }

    // Using a DependencyProperty as the backing store for Text.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(TextBoxPlaceholder), new PropertyMetadata(string.Empty));
}
