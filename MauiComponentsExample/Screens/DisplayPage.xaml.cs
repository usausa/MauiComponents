namespace MauiComponentsExample.Screens;

public sealed partial class DisplayPage
{
    public DisplayPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as DisplayPageViewModel)?.Start();
    }

    protected override void OnDisappearing()
    {
        (BindingContext as DisplayPageViewModel)?.Stop();
        base.OnDisappearing();
    }
}
