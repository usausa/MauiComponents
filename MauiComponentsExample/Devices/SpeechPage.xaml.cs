namespace MauiComponentsExample.Devices;

public sealed partial class SpeechPage
{
    public SpeechPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as SpeechPageViewModel)?.Start();
    }

    protected override void OnDisappearing()
    {
        (BindingContext as SpeechPageViewModel)?.Stop();
        base.OnDisappearing();
    }
}
