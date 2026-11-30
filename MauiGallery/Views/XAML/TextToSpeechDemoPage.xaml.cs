#nullable enable
namespace MauiGallery.Views.XAML;

public partial class TextToSpeechDemoPage : ContentPage
{
    List<Locale> locales = [];
    CancellationTokenSource? speaking;

    public TextToSpeechDemoPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (locales.Count > 0)
            return;

        // One entry per language and country, sorted by name, with the system language preselected.
        locales = (await TextToSpeech.Default.GetLocalesAsync())
            .GroupBy(l => $"{l.Language}-{l.Country}")
            .Select(g => g.First())
            .OrderBy(l => l.Name)
            .ToList();
        locale.ItemsSource = locales.Select(l => $"{l.Name} ({l.Language}{(string.IsNullOrEmpty(l.Country) ? "" : "-" + l.Country)})").ToList();
        var current = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        locale.SelectedIndex = Math.Max(0, locales.FindIndex(l => l.Language.StartsWith(current, StringComparison.OrdinalIgnoreCase)));
    }

    protected override void OnDisappearing()
    {
        speaking?.Cancel();
        base.OnDisappearing();
    }

    void OnPitchChanged(object? sender, ValueChangedEventArgs e) => pitchLabel.Text = $"Pitch {e.NewValue:F1}";

    void OnVolumeChanged(object? sender, ValueChangedEventArgs e) => volumeLabel.Text = $"Volume {e.NewValue:P0}";

    async void OnSpeak(object? sender, EventArgs e)
    {
        speaking?.Cancel();
        speaking = new CancellationTokenSource();
        speak.IsEnabled = false;
        stop.IsEnabled = true;
        try
        {
            var options = new SpeechOptions
            {
                Pitch = (float)pitch.Value,
                Volume = (float)volume.Value,
                Locale = locale.SelectedIndex >= 0 && locale.SelectedIndex < locales.Count ? locales[locale.SelectedIndex] : null,
            };
            await TextToSpeech.Default.SpeakAsync(text.Text ?? string.Empty, options, speaking.Token);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            speak.IsEnabled = true;
            stop.IsEnabled = false;
        }
    }

    void OnStop(object? sender, EventArgs e) => speaking?.Cancel();
}
