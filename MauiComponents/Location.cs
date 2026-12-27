namespace MauiComponents;

using Microsoft.Maui.Devices.Sensors;

public sealed class LocationEventArgs : EventArgs
{
    public Location Location { get; }

    public LocationEventArgs(Location location)
    {
        Location = location;
    }
}

public sealed class LocationFailedEventArgs : EventArgs
{
    public Exception Exception { get; }

    public LocationFailedEventArgs(Exception exception)
    {
        Exception = exception;
    }
}

public interface ILocationService : IDisposable
{
    event EventHandler<LocationEventArgs>? LocationChanged;

    event EventHandler<LocationFailedEventArgs>? LocationFailed;

    bool IsRunning { get; }

    void Start(GeolocationAccuracy accuracy = GeolocationAccuracy.Medium, int interval = 15000);

#pragma warning disable CA1716
    void Stop();
#pragma warning restore CA1716

    ValueTask<Location?> GetLastLocationAsync();

    ValueTask<Location?> GetLocationAsync(GeolocationAccuracy accuracy = GeolocationAccuracy.Medium, int timeout = 15000, CancellationToken cancel = default);
}
