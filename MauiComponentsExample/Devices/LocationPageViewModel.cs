namespace MauiComponentsExample.Devices;

using System.Globalization;
using System.Windows.Input;

using MauiComponents;

using Smart.Maui.ViewModels;
using Smart.Mvvm;

[ObservableGeneratorOption(Reactive = true, ViewModel = true)]
public sealed partial class LocationPageViewModel : ExtendViewModelBase
{
    private readonly ILocationService locationService;

    [ObservableProperty]
    public partial string Status { get; set; } = "-";

    [ObservableProperty]
    public partial string Position { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int UpdateCount { get; set; }

    public ICommand PermissionCommand { get; }

    public ICommand LastCommand { get; }

    public ICommand CurrentCommand { get; }

    public ICommand StartCommand { get; }

    public ICommand StopCommand { get; }

    public LocationPageViewModel(ILocationService locationService)
    {
        this.locationService = locationService;

        PermissionCommand = MakeAsyncCommand(async () => Status = $"{await Permissions.RequestAsync<Permissions.LocationWhenInUse>()}");
        LastCommand = MakeAsyncCommand(() => ShowAsync(locationService.GetLastLocationAsync));
        CurrentCommand = MakeAsyncCommand(() => ShowAsync(() => locationService.GetLocationAsync()));
        StartCommand = MakeDelegateCommand(() =>
        {
            locationService.Start(interval: 5000);
            Status = "Running";
        });
        StopCommand = MakeDelegateCommand(() =>
        {
            locationService.Stop();
            Status = "Stopped";
        });
    }

    public void Start()
    {
        locationService.LocationChanged += OnLocationChanged;
        locationService.LocationFailed += OnLocationFailed;
    }

    public void Stop()
    {
        locationService.Stop();
        locationService.LocationChanged -= OnLocationChanged;
        locationService.LocationFailed -= OnLocationFailed;
    }

    private async Task ShowAsync(Func<ValueTask<Location?>> resolver)
    {
        try
        {
            var location = await resolver();
            Status = location is null ? "Not found" : "Found";
            Position = Format(location);
        }
        catch (Exception e) when (e is PermissionException or FeatureNotEnabledException or FeatureNotSupportedException)
        {
            Status = e.Message;
        }
    }

    private void OnLocationChanged(object? sender, LocationEventArgs e)
    {
        UpdateCount++;
        Position = Format(e.Location);
    }

    private void OnLocationFailed(object? sender, LocationFailedEventArgs e) => Status = e.Exception.Message;

    private static string Format(Location? location) =>
        location is null ? string.Empty : String.Create(CultureInfo.InvariantCulture, $"{location.Latitude:F5}, {location.Longitude:F5} ({location.Accuracy:F0}m) {location.Timestamp.ToLocalTime():HH:mm:ss}");
}
