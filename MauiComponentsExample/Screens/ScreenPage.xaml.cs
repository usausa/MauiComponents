namespace MauiComponentsExample.Screens;

public sealed partial class ScreenPage
{
    public ScreenPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as ScreenPageViewModel)?.Start();
    }

    protected override void OnDisappearing()
    {
        (BindingContext as ScreenPageViewModel)?.Stop();
        base.OnDisappearing();
    }
}
