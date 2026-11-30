namespace MauiGallery.Views.XAML;

// Fills a layout with "name  value" rows under a section title; used by the Device demo pages.
static class InfoRows
{
    public static void Fill(Layout layout, string title, params (string Name, string Value)[] rows)
    {
        layout.Clear();
        layout.Add(new Label { Text = title, Style = Resource<Style>("SectionHeader") });
        foreach (var (name, value) in rows)
        {
            var grid = new Grid { ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)], ColumnSpacing = 12 };
            grid.Add(new Label { Text = name, Style = Resource<Style>("BodySecondary") }, 0);
            grid.Add(new Label { Text = value, Style = Resource<Style>("Body"), HorizontalTextAlignment = TextAlignment.End }, 1);
            layout.Add(grid);
        }
    }

    static T Resource<T>(string key) where T : class =>
        Application.Current!.Resources.TryGetValue(key, out var value) ? (T)value : null!;
}
