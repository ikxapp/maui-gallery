using MauiGallery.Models;

namespace MauiGallery.Views.XAML;

public partial class CarouselViewDemoPage : ContentPage
{
    public IReadOnlyList<Animal> Animals { get; } = AnimalData.All;

    public CarouselViewDemoPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
}
