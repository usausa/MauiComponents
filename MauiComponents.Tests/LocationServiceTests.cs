namespace MauiComponents.Tests;

public sealed class LocationServiceTests
{
    private static readonly Location Tokyo = new(35.681236, 139.767125);

    private static CancellationToken TestToken => TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetLocationAsyncThrowsWhenCallerCancelsAndGeolocationThrows()
    {
        var geolocation = new FakeGeolocation { Current = FakeGeolocation.MauiWindowsLike() };
        using var service = new LocationService(geolocation);
        using var cts = new CancellationTokenSource();

        var task = service.GetLocationAsync(cancel: cts.Token).AsTask();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
    }

    [Fact]
    public async Task GetLocationAsyncThrowsWhenCallerCancelsAndGeolocationReturnsNull()
    {
        var geolocation = new FakeGeolocation { Current = FakeGeolocation.MauiMobileLike(null) };
        using var service = new LocationService(geolocation);
        using var cts = new CancellationTokenSource();

        var task = service.GetLocationAsync(cancel: cts.Token).AsTask();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
    }

    [Fact]
    public async Task GetLocationAsyncThrowsWhenCallerCancelsAndGeolocationReturnsBestLocation()
    {
        var geolocation = new FakeGeolocation { Current = FakeGeolocation.MauiMobileLike(Tokyo) };
        using var service = new LocationService(geolocation);
        using var cts = new CancellationTokenSource();

        var task = service.GetLocationAsync(cancel: cts.Token).AsTask();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
    }

    [Fact]
    public async Task GetLocationAsyncReturnsNullWhenTimeoutExpires()
    {
        var geolocation = new FakeGeolocation { Current = FakeGeolocation.MauiMobileLike(null) };
        using var service = new LocationService(geolocation);

        var location = await service.GetLocationAsync(timeout: 50, cancel: TestToken);

        Assert.Null(location);
    }

    [Fact]
    public async Task GetLocationAsyncReturnsNullWhenTimeoutExpiresWithOperationCanceledException()
    {
        var geolocation = new FakeGeolocation { Current = FakeGeolocation.MauiWindowsLike() };
        using var service = new LocationService(geolocation);

        var location = await service.GetLocationAsync(timeout: 50, cancel: TestToken);

        Assert.Null(location);
    }

    [Fact]
    public async Task GetLocationAsyncThrowsPermissionException()
    {
        var geolocation = new FakeGeolocation { Current = static (_, _) => Task.FromException<Location?>(new PermissionException("LocationWhenInUse permission was not granted: Denied")) };
        using var service = new LocationService(geolocation);

        await Assert.ThrowsAsync<PermissionException>(() => service.GetLocationAsync(cancel: TestToken).AsTask());
    }

    [Fact]
    public async Task GetLocationAsyncThrowsFeatureNotEnabledException()
    {
        var geolocation = new FakeGeolocation { Current = static (_, _) => Task.FromException<Location?>(new FeatureNotEnabledException("Location services are not enabled on device.")) };
        using var service = new LocationService(geolocation);

        await Assert.ThrowsAsync<FeatureNotEnabledException>(() => service.GetLocationAsync(cancel: TestToken).AsTask());
    }

    [Fact]
    public async Task GetLocationAsyncThrowsFeatureNotSupportedException()
    {
        var geolocation = new FakeGeolocation { Current = static (_, _) => Task.FromException<Location?>(new FeatureNotSupportedException("Android LocationManager is not available")) };
        using var service = new LocationService(geolocation);

        await Assert.ThrowsAsync<FeatureNotSupportedException>(() => service.GetLocationAsync(cancel: TestToken).AsTask());
    }

    [Fact]
    public async Task GetLocationAsyncReturnsNullOnUnexpectedException()
    {
        var geolocation = new FakeGeolocation { Current = static (_, _) => Task.FromException<Location?>(new InvalidOperationException("Unexpected")) };
        using var service = new LocationService(geolocation);

        var location = await service.GetLocationAsync(cancel: TestToken);

        Assert.Null(location);
    }

    [Fact]
    public async Task GetLocationAsyncReturnsNullWhenGeolocationReturnsNull()
    {
        var geolocation = new FakeGeolocation();
        using var service = new LocationService(geolocation);

        var location = await service.GetLocationAsync(cancel: TestToken);

        Assert.Null(location);
    }

    [Fact]
    public async Task GetLocationAsyncReturnsLocation()
    {
        var geolocation = new FakeGeolocation { Current = static (_, _) => Task.FromResult<Location?>(Tokyo) };
        using var service = new LocationService(geolocation);

        var location = await service.GetLocationAsync(cancel: TestToken);

        Assert.Same(Tokyo, location);
    }

    [Fact]
    public async Task GetLastLocationAsyncThrowsPermissionException()
    {
        var geolocation = new FakeGeolocation { LastKnown = static () => Task.FromException<Location?>(new PermissionException("LocationWhenInUse permission was not granted or restricted: Denied")) };
        using var service = new LocationService(geolocation);

        await Assert.ThrowsAsync<PermissionException>(() => service.GetLastLocationAsync().AsTask());
    }

    [Fact]
    public async Task GetLastLocationAsyncThrowsFeatureNotEnabledException()
    {
        var geolocation = new FakeGeolocation { LastKnown = static () => Task.FromException<Location?>(new FeatureNotEnabledException("Location services are not enabled on device.")) };
        using var service = new LocationService(geolocation);

        await Assert.ThrowsAsync<FeatureNotEnabledException>(() => service.GetLastLocationAsync().AsTask());
    }

    [Fact]
    public async Task GetLastLocationAsyncThrowsFeatureNotSupportedException()
    {
        var geolocation = new FakeGeolocation { LastKnown = static () => Task.FromException<Location?>(new FeatureNotSupportedException("Android LocationManager is not available")) };
        using var service = new LocationService(geolocation);

        await Assert.ThrowsAsync<FeatureNotSupportedException>(() => service.GetLastLocationAsync().AsTask());
    }

    [Fact]
    public async Task GetLastLocationAsyncReturnsNullOnUnexpectedException()
    {
        var geolocation = new FakeGeolocation { LastKnown = static () => Task.FromException<Location?>(new InvalidOperationException("Unexpected")) };
        using var service = new LocationService(geolocation);

        var location = await service.GetLastLocationAsync();

        Assert.Null(location);
    }

    [Fact]
    public async Task GetLastLocationAsyncReturnsNullWhenGeolocationReturnsNull()
    {
        var geolocation = new FakeGeolocation();
        using var service = new LocationService(geolocation);

        var location = await service.GetLastLocationAsync();

        Assert.Null(location);
    }
}
