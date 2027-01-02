namespace MauiComponentsExample.Screens;

using System.Globalization;

using MauiComponents;

using Smart.Maui.ViewModels;
using Smart.Mvvm;

[ObservableGeneratorOption(Reactive = true, ViewModel = true)]
public sealed partial class DisplayPageViewModel : ExtendViewModelBase
{
    private const double UpdateInterval = 500;

    private readonly IDisplay display;

    private int frames;

    private double total;

    private double max;

    public IReadOnlyList<string> Items { get; } = [.. Enumerable.Range(1, 200).Select(static x => String.Create(CultureInfo.InvariantCulture, $"Item-{x}"))];

    [ObservableProperty]
    public partial bool IsMonitoring { get; set; }

    [ObservableProperty]
    public partial double FramesPerSecond { get; set; }

    [ObservableProperty]
    public partial double MaxFrameTime { get; set; }

    public DisplayPageViewModel(IDisplay display)
    {
        this.display = display;

        SubscribeIsMonitoring(x =>
        {
            if (x)
            {
                display.StartMonitor();
            }
            else
            {
                display.StopMonitor();
            }
        });
    }

    public void Start()
    {
        display.FrameUpdated += OnFrameUpdated;
        IsMonitoring = true;
    }

    public void Stop()
    {
        IsMonitoring = false;
        display.FrameUpdated -= OnFrameUpdated;
    }

    private void OnFrameUpdated(double time)
    {
        frames++;
        total += time;
        max = Math.Max(max, time);
        if (total < UpdateInterval)
        {
            return;
        }

        FramesPerSecond = frames * 1000 / total;
        MaxFrameTime = max;
        frames = 0;
        total = 0;
        max = 0;
    }
}
