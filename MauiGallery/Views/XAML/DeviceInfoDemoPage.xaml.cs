#nullable enable
namespace MauiGallery.Views.XAML;

public partial class DeviceInfoDemoPage : ContentPage
{
    public DeviceInfoDemoPage()
    {
        InitializeComponent();

        InfoRows.Fill(deviceRows, "Device",
            ("Model", DeviceInfo.Current.Model),
            ("Manufacturer", DeviceInfo.Current.Manufacturer),
            ("Name", DeviceInfo.Current.Name),
            ("Platform", $"{DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}"),
            ("Idiom", DeviceInfo.Current.Idiom.ToString()),
            ("Type", DeviceInfo.Current.DeviceType.ToString()));

        InfoRows.Fill(appRows, "App",
            ("Name", AppInfo.Current.Name),
            ("Bundle ID", AppInfo.Current.PackageName),
            ("Version", $"{AppInfo.Current.VersionString} ({AppInfo.Current.BuildString})"),
            ("Theme", AppInfo.Current.RequestedTheme.ToString()),
            ("Runtime", System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        DeviceDisplay.Current.MainDisplayInfoChanged += OnDisplayChanged;
        Battery.Default.BatteryInfoChanged += OnBatteryChanged;
        Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
        ShowDisplay();
        ShowPower();
    }

    protected override void OnDisappearing()
    {
        DeviceDisplay.Current.MainDisplayInfoChanged -= OnDisplayChanged;
        Battery.Default.BatteryInfoChanged -= OnBatteryChanged;
        Connectivity.Current.ConnectivityChanged -= OnConnectivityChanged;
        base.OnDisappearing();
    }

    void OnDisplayChanged(object? sender, DisplayInfoChangedEventArgs e) => ShowDisplay();
    void OnBatteryChanged(object? sender, BatteryInfoChangedEventArgs e) => ShowPower();
    void OnConnectivityChanged(object? sender, ConnectivityChangedEventArgs e) => ShowPower();

    void ShowDisplay()
    {
        var info = DeviceDisplay.Current.MainDisplayInfo;
        InfoRows.Fill(displayRows, "Display (rotate the phone)",
            ("Pixels", $"{info.Width:F0} × {info.Height:F0}"),
            ("Density", $"{info.Density:F1}x"),
            ("Orientation", info.Orientation.ToString()),
            ("Refresh rate", $"{info.RefreshRate:F0} Hz"));
    }

    void ShowPower()
    {
        var battery = Battery.Default;
        var level = battery.ChargeLevel < 0 ? "Unknown" : $"{battery.ChargeLevel:P0}";
        InfoRows.Fill(powerRows, "Battery and network",
            ("Charge", level),
            ("State", battery.State.ToString()),
            ("Power source", battery.PowerSource.ToString()),
            ("Low power mode", battery.EnergySaverStatus.ToString()),
            ("Network", Connectivity.Current.NetworkAccess.ToString()),
            ("Connection", string.Join(", ", Connectivity.Current.ConnectionProfiles)));
    }
}
