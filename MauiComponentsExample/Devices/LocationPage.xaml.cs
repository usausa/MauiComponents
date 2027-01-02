namespace MauiComponentsExample.Devices;

public sealed partial class LocationPage
{
    public LocationPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as LocationPageViewModel)?.Start();
    }

    protected override void OnDisappearing()
    {
        (BindingContext as LocationPageViewModel)?.Stop();
        base.OnDisappearing();
    }
}
