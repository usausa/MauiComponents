namespace MauiComponents.Tests;

internal sealed class FakeGeolocation : IGeolocation
{
    public event EventHandler<GeolocationLocationChangedEventArgs>? LocationChanged
    {
        add { }
        remove { }
    }

    public event EventHandler<GeolocationListeningFailedEventArgs>? ListeningFailed
    {
        add { }
        remove { }
    }

    public Func<Task<Location?>> LastKnown { get; set; } = static () => Task.FromResult<Location?>(null);

    public Func<GeolocationRequest, CancellationToken, Task<Location?>> Current { get; set; } = static (_, _) => Task.FromResult<Location?>(null);

    public bool IsListeningForeground => false;

    public bool IsEnabled => true;

    public Task<Location?> GetLastKnownLocationAsync() => LastKnown();

    public Task<Location?> GetLocationAsync(GeolocationRequest request, CancellationToken cancelToken) => Current(request, cancelToken);

    public Task<bool> StartListeningForegroundAsync(GeolocationListeningRequest request) => throw new NotSupportedException();

    public void StopListeningForeground() => throw new NotSupportedException();

    public static Func<GeolocationRequest, CancellationToken, Task<Location?>> MauiMobileLike(Location? best) =>
        async (request, token) =>
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token);
            if (request.Timeout > TimeSpan.Zero)
            {
                linked.CancelAfter(request.Timeout);
            }

            var tcs = new TaskCompletionSource<Location?>(TaskCreationOptions.RunContinuationsAsynchronously);
            var registration = linked.Token.Register(() => tcs.TrySetResult(best));
            await using (registration.ConfigureAwait(false))
            {
                return await tcs.Task.ConfigureAwait(false);
            }
        };

    public static Func<GeolocationRequest, CancellationToken, Task<Location?>> MauiWindowsLike() =>
        async (request, token) =>
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token);
            if (request.Timeout > TimeSpan.Zero)
            {
                linked.CancelAfter(request.Timeout);
            }

            await Task.Delay(Timeout.Infinite, linked.Token).ConfigureAwait(false);
            return null;
        };
}
