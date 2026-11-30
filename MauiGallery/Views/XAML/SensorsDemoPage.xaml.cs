#nullable enable
using System.Numerics;

namespace MauiGallery.Views.XAML;

public partial class SensorsDemoPage : ContentPage
{
    const double BallSize = 44;

    Vector3 acceleration;
    Vector3 rotation;
    double? heading;
    Point position;
    Point velocity;
    IDispatcherTimer? timer;

    public SensorsDemoPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (Accelerometer.Default.IsSupported)
        {
            Accelerometer.Default.ReadingChanged += OnAccelerometer;
            Accelerometer.Default.Start(SensorSpeed.Game);
        }
        if (Gyroscope.Default.IsSupported)
        {
            Gyroscope.Default.ReadingChanged += OnGyroscope;
            Gyroscope.Default.Start(SensorSpeed.UI);
        }
        if (Compass.Default.IsSupported)
        {
            Compass.Default.ReadingChanged += OnCompass;
            Compass.Default.Start(SensorSpeed.UI);
        }

        // Move the ball and refresh the numbers at a steady 60 Hz instead of on every reading.
        timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(16);
        timer.Tick += (_, _) => Step();
        timer.Start();
    }

    protected override void OnDisappearing()
    {
        timer?.Stop();
        if (Accelerometer.Default.IsMonitoring) Accelerometer.Default.Stop();
        if (Gyroscope.Default.IsMonitoring) Gyroscope.Default.Stop();
        if (Compass.Default.IsMonitoring) Compass.Default.Stop();
        Accelerometer.Default.ReadingChanged -= OnAccelerometer;
        Gyroscope.Default.ReadingChanged -= OnGyroscope;
        Compass.Default.ReadingChanged -= OnCompass;
        base.OnDisappearing();
    }

    void OnAccelerometer(object? sender, AccelerometerChangedEventArgs e) => acceleration = e.Reading.Acceleration;
    void OnGyroscope(object? sender, GyroscopeChangedEventArgs e) => rotation = e.Reading.AngularVelocity;
    void OnCompass(object? sender, CompassChangedEventArgs e) => heading = e.Reading.HeadingMagneticNorth;

    void OnFieldSizeChanged(object? sender, EventArgs e)
    {
        position = new Point((field.Width - BallSize) / 2, (field.Height - BallSize) / 2);
        Place();
    }

    void Step()
    {
        if (field.Width <= 0)
            return;

        // Screen y grows downwards, the accelerometer's y grows towards the top of the phone.
        velocity = new Point((velocity.X + acceleration.X * 1.2) * 0.96, (velocity.Y - acceleration.Y * 1.2) * 0.96);
        var x = position.X + velocity.X;
        var y = position.Y + velocity.Y;
        var maxX = field.Width - BallSize;
        var maxY = field.Height - BallSize;
        if (x < 0 || x > maxX) { velocity = new Point(-velocity.X * 0.5, velocity.Y); x = Math.Clamp(x, 0, maxX); }
        if (y < 0 || y > maxY) { velocity = new Point(velocity.X, -velocity.Y * 0.5); y = Math.Clamp(y, 0, maxY); }
        position = new Point(x, y);
        Place();

        InfoRows.Fill(readings, "Readings",
            ("Accelerometer (g)", Accelerometer.Default.IsSupported ? Format(acceleration) : "Not supported"),
            ("Gyroscope (rad/s)", Gyroscope.Default.IsSupported ? Format(rotation) : "Not supported"),
            ("Compass", !Compass.Default.IsSupported ? "Not supported" : heading is double h ? $"{h:F0}° {Direction(h)}" : "Waiting…"));
    }

    void Place() => AbsoluteLayout.SetLayoutBounds(ball, new Rect(position.X, position.Y, BallSize, BallSize));

    static string Format(Vector3 v) => $"{v.X:F2}  {v.Y:F2}  {v.Z:F2}";

    static string Direction(double degrees) =>
        new[] { "N", "NE", "E", "SE", "S", "SW", "W", "NW" }[(int)Math.Round(degrees / 45) % 8];
}
