#nullable enable
namespace MauiGallery.Views.XAML;

public partial class HapticsDemoPage : ContentPage
{
    public HapticsDemoPage()
    {
        InitializeComponent();
    }

    void OnClick(object? sender, EventArgs e) => Run("Click", () => HapticFeedback.Default.Perform(HapticFeedbackType.Click));

    void OnLongPress(object? sender, EventArgs e) => Run("Long press", () => HapticFeedback.Default.Perform(HapticFeedbackType.LongPress));

    void OnVibrate(object? sender, EventArgs e) => Run("Vibration", () => Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(500)));

    void Run(string name, Action action)
    {
        try
        {
            action();
            status.Text = $"{name} sent at {DateTime.Now:HH:mm:ss}";
        }
        catch (FeatureNotSupportedException)
        {
            status.Text = $"{name} is not supported on this device";
        }
    }
}
