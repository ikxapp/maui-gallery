#nullable enable
namespace MauiGallery.Views.XAML;

public partial class PreferencesDemoPage : ContentPage
{
    static readonly string NotesFile = Path.Combine(FileSystem.AppDataDirectory, "notes.txt");
    bool loading;

    public PreferencesDemoPage()
    {
        InitializeComponent();
        Load(countVisit: true);
    }

    void Load(bool countVisit)
    {
        loading = true;
        var count = Preferences.Default.Get("visits", 0) + (countVisit ? 1 : 0);
        Preferences.Default.Set("visits", count);
        visits.Text = count == 1 ? "First visit to this page" : $"Visit number {count} to this page";
        name.Text = Preferences.Default.Get("name", string.Empty);
        notifications.IsToggled = Preferences.Default.Get("notifications", true);
        fontSize.Value = Preferences.Default.Get("fontSize", 17.0);
        notes.Text = File.Exists(NotesFile) ? File.ReadAllText(NotesFile) : string.Empty;
        ApplyFontSize();
        loading = false;
    }

    void OnNameChanged(object? sender, TextChangedEventArgs e)
    {
        if (!loading) Preferences.Default.Set("name", e.NewTextValue ?? string.Empty);
    }

    void OnNotificationsToggled(object? sender, ToggledEventArgs e)
    {
        if (!loading) Preferences.Default.Set("notifications", e.Value);
    }

    void OnFontSizeChanged(object? sender, ValueChangedEventArgs e)
    {
        ApplyFontSize();
        if (!loading) Preferences.Default.Set("fontSize", fontSize.Value);
    }

    void OnNotesChanged(object? sender, TextChangedEventArgs e)
    {
        if (!loading) File.WriteAllText(NotesFile, e.NewTextValue ?? string.Empty);
    }

    void ApplyFontSize()
    {
        fontSizeLabel.Text = $"Notes text size {fontSize.Value:F0}";
        notes.FontSize = fontSize.Value;
    }

    void OnClear(object? sender, EventArgs e)
    {
        Preferences.Default.Clear();
        File.Delete(NotesFile);
        Load(countVisit: false);
    }
}
