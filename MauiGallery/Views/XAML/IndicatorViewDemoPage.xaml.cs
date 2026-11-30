using MauiGallery.Models;

namespace MauiGallery.Views.XAML;

public partial class IndicatorViewDemoPage : ContentPage
{
    public IReadOnlyList<Animal> Animals { get; } = AnimalData.All;

    public IndicatorViewDemoPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
}
