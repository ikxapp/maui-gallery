#nullable enable
namespace MauiGallery.Views.XAML;

public partial class ShareDemoPage : ContentPage
{
    public ShareDemoPage()
    {
        InitializeComponent();
    }

    async void OnShareText(object? sender, EventArgs e)
    {
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = "Share text",
            Text = text.Text,
        });
    }

    async void OnShareFile(object? sender, EventArgs e)
    {
        // Write a small file to the cache directory and hand it to the share sheet.
        var file = Path.Combine(FileSystem.CacheDirectory, "maui-gallery.txt");
        await File.WriteAllTextAsync(file, $"{text.Text}\nShared from MAUI Gallery at {DateTime.Now:F}\n");
        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Share a file",
            File = new ShareFile(file),
        });
    }

    async void OnCopy(object? sender, EventArgs e)
    {
        await Clipboard.Default.SetTextAsync(text.Text);
        status.Text = "Copied to the clipboard";
    }

    async void OnPaste(object? sender, EventArgs e)
    {
        if (!Clipboard.Default.HasText)
        {
            status.Text = "The clipboard has no text";
            return;
        }
        text.Text = await Clipboard.Default.GetTextAsync();
        status.Text = "Pasted from the clipboard";
    }

    async void OnBrowser(object? sender, EventArgs e)
    {
        if (!Uri.TryCreate(text.Text, UriKind.Absolute, out var uri) || (uri.Scheme != "https" && uri.Scheme != "http"))
        {
            status.Text = "Enter an http or https address first";
            return;
        }
        await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
    }

    void OnSettings(object? sender, EventArgs e) => AppInfo.Current.ShowSettingsUI();
}
