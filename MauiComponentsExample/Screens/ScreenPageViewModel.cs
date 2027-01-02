namespace MauiComponentsExample.Screens;

using System.Globalization;
using System.Windows.Input;

using MauiComponents;

using Smart.Maui.ViewModels;
using Smart.Mvvm;

[ObservableGeneratorOption(Reactive = true, ViewModel = true)]
public sealed partial class ScreenPageViewModel : ExtendViewModelBase
{
    private readonly IScreen screen;

    private readonly IDeviceDisplay deviceDisplay;

    private readonly float defaultBrightness;

    [ObservableProperty]
    public partial DisplayOrientation Orientation { get; set; }

    [ObservableProperty]
    public partial bool IsFullscreen { get; set; }

    [ObservableProperty]
    public partial bool IsKeepScreenOn { get; set; }

    [ObservableProperty]
    public partial bool IsDetectScreenState { get; set; }

    [ObservableProperty]
    public partial string ScreenState { get; set; } = "-";

    [ObservableProperty]
    public partial double Brightness { get; set; }

    [ObservableProperty]
    public partial ImageSource? ScreenshotImage { get; set; }

    public ICommand OrientationCommand { get; }

    public ICommand ResetBrightnessCommand { get; }

    public ICommand ScreenshotCommand { get; }

    public ScreenPageViewModel(IScreen screen, IDeviceDisplay deviceDisplay)
    {
        this.screen = screen;
        this.deviceDisplay = deviceDisplay;
        defaultBrightness = screen.GetScreenBrightness();
        Brightness = defaultBrightness;

        OrientationCommand = MakeDelegateCommand<DisplayOrientation>(screen.SetOrientation);
        ResetBrightnessCommand = MakeDelegateCommand(ResetBrightness);
        ScreenshotCommand = MakeAsyncCommand(async () =>
        {
            await using var stream = await screen.TakeScreenshotAsync();
            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer);
            var bytes = buffer.ToArray();
            ScreenshotImage = ImageSource.FromStream(() => new MemoryStream(bytes));
        });

        SubscribeIsFullscreen(screen.SetFullscreen);
        SubscribeIsKeepScreenOn(screen.KeepScreenOn);
        SubscribeIsDetectScreenState(screen.EnableDetectScreenState);
        SubscribeBrightness(x => screen.SetScreenBrightness((float)x));
    }

    public void Start()
    {
        Orientation = screen.GetOrientation();
        deviceDisplay.MainDisplayInfoChanged += OnMainDisplayInfoChanged;
        screen.ScreenStateChanged += OnScreenStateChanged;
    }

    public void Stop()
    {
        deviceDisplay.MainDisplayInfoChanged -= OnMainDisplayInfoChanged;
        screen.ScreenStateChanged -= OnScreenStateChanged;
        IsFullscreen = false;
        IsKeepScreenOn = false;
        IsDetectScreenState = false;
        ResetBrightness();
    }

    private void ResetBrightness()
    {
        Brightness = defaultBrightness;
        screen.SetScreenBrightness(-1);
    }

    private void OnMainDisplayInfoChanged(object? sender, DisplayInfoChangedEventArgs e) =>
        Orientation = screen.GetOrientation();

    private void OnScreenStateChanged(object? sender, ScreenStateEventArgs e) =>
        ScreenState = String.Create(CultureInfo.InvariantCulture, $"{DateTime.Now:HH:mm:ss} {(e.ScreenOn ? "On" : "Off")}");
}
