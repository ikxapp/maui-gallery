#nullable enable
namespace MauiGallery.Views.XAML;

public partial class GeolocationDemoPage : ContentPage
{
    public GeolocationDemoPage()
    {
        InitializeComponent();
        InfoRows.Fill(rows, "Position", ("Latitude", "–"), ("Longitude", "–"), ("Accuracy", "–"), ("Address", "–"));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Geolocation.Default.LocationChanged += OnLocationChanged;
    }

    protected override void OnDisappearing()
    {
        StopTracking();
        Geolocation.Default.LocationChanged -= OnLocationChanged;
        base.OnDisappearing();
    }

    async Task<bool> EnsurePermission()
    {
        var permission = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (permission != PermissionStatus.Granted)
            permission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        if (permission == PermissionStatus.Granted)
            return true;
        status.Text = "Location permission was not granted. Allow it for MAUI Gallery in Settings.";
        return false;
    }

    async void OnLocate(object? sender, EventArgs e)
    {
        if (!await EnsurePermission())
            return;

        SetBusy(true, "Locating…");
        try
        {
            var location = await Geolocation.Default.GetLocationAsync(new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(15)));
            if (location is null)
            {
                status.Text = "No location available";
                return;
            }
            await Show(location);
            status.Text = $"Located at {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    async void OnTrack(object? sender, EventArgs e)
    {
        if (Geolocation.Default.IsListeningForeground)
        {
            StopTracking();
            return;
        }
        if (!await EnsurePermission())
            return;

        if (await Geolocation.Default.StartListeningForegroundAsync(new GeolocationListeningRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(1))))
        {
            track.Text = "Stop following";
            status.Text = "Following your location";
        }
    }

    void StopTracking()
    {
        if (Geolocation.Default.IsListeningForeground)
            Geolocation.Default.StopListeningForeground();
        track.Text = "Follow my location";
    }

    async void OnLocationChanged(object? sender, GeolocationLocationChangedEventArgs e)
    {
        await Show(e.Location);
        status.Text = $"Updated at {DateTime.Now:HH:mm:ss}";
    }

    async Task Show(Location location)
    {
        var address = "–";
        try
        {
            var placemark = (await Geocoding.Default.GetPlacemarksAsync(location))?.FirstOrDefault();
            if (placemark is not null)
                address = string.Join(", ", new[] { placemark.Thoroughfare, placemark.Locality, placemark.AdminArea, placemark.CountryName }
                    .Where(part => !string.IsNullOrWhiteSpace(part)));
        }
        catch (Exception)
        {
            // Reverse geocoding needs a network connection; show the coordinates anyway.
        }

        InfoRows.Fill(rows, "Position",
            ("Latitude", $"{location.Latitude:F5}"),
            ("Longitude", $"{location.Longitude:F5}"),
            ("Accuracy", location.Accuracy is double meters ? $"{meters:F0} m" : "–"),
            ("Address", address));
    }

    void SetBusy(bool value, string? text = null)
    {
        busy.IsVisible = busy.IsRunning = value;
        locate.IsEnabled = !value;
        if (text is not null)
            status.Text = text;
    }
}
