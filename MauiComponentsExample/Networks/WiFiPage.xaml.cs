namespace MauiComponentsExample.Networks;

public sealed partial class WiFiPage
{
    public WiFiPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as WiFiPageViewModel)?.Start();
    }

    protected override void OnDisappearing()
    {
        (BindingContext as WiFiPageViewModel)?.Stop();
        base.OnDisappearing();
    }
}
