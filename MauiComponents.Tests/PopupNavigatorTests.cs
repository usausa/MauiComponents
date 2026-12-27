namespace MauiComponents.Tests;

using Microsoft.Maui.Dispatching;

public sealed class PopupNavigatorTests
{
    private readonly ContentPage page = new();

    private readonly PopupFactory factory = new();

    private readonly PopupNavigator navigator;

    public PopupNavigatorTests()
    {
        DispatcherProvider.SetCurrent(new TestDispatcherProvider());
        IApplication application = new TestApplication(page);
        application.CreateWindow(null);

        var config = new PopupNavigatorConfig();
        config.Register(1, typeof(ContentView));
        config.Register(2, typeof(ContentView));
        navigator = new PopupNavigator(factory, [], config);
    }

    [Fact]
    public async Task DismissedByUserReturnsDefault()
    {
        var value = navigator.PopupAsync<bool>(1);
        Dismiss();
        Assert.False(await value.ConfigureAwait(true));

        var nullable = navigator.PopupAsync<bool?>(1);
        Dismiss();
        Assert.Null(await nullable.ConfigureAwait(true));

        var parameter = navigator.PopupAsync<string, int>(1, "parameter");
        Dismiss();
        Assert.Equal(0, await parameter.ConfigureAwait(true));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ClosedResultIsReturnedAsNullable(bool result)
    {
        var value = navigator.PopupAsync<bool?>(1);
        await navigator.CloseAsync(result);

        Assert.Equal(result, await value.ConfigureAwait(true));
    }

    [Fact]
    public async Task ClosedResultIsReturnedAsBaseType()
    {
        var value = navigator.PopupAsync<string, object?>(1, "parameter");
        await navigator.CloseAsync("result");

        Assert.Equal("result", await value.ConfigureAwait(true));
    }

    [Fact]
    public async Task ClosedWithoutResultReturnsDefault()
    {
        var value = navigator.PopupAsync<bool?>(1);
        await navigator.CloseAsync();

        Assert.Null(await value.ConfigureAwait(true));
    }

    [Fact]
    public async Task NestedPopupsReturnOwnResult()
    {
        var outer = navigator.PopupAsync<string?>(1);
        var inner = navigator.PopupAsync<string?>(2);

        await navigator.CloseAsync("inner");
        Assert.Equal("inner", await inner.ConfigureAwait(true));

        await navigator.CloseAsync("outer");
        Assert.Equal("outer", await outer.ConfigureAwait(true));
    }

    [Fact]
    public async Task PopupOpenedFromOnClosingKeepsEachResult()
    {
        var closingCount = 0;
        var confirmed = default(bool?);
        factory.BindingContext = new ClosingContext(async () =>
        {
            closingCount++;
            if (closingCount == 1)
            {
                factory.BindingContext = null;
                confirmed = await navigator.PopupAsync<bool?>(2).ConfigureAwait(true);
            }
        });

        var value = navigator.PopupAsync<bool?>(1);
        var close = navigator.CloseAsync(true);
        await navigator.CloseAsync(false);
        await close.ConfigureAwait(true);

        Assert.True(await value.ConfigureAwait(true));
        Assert.False(confirmed);
        Assert.Equal(1, closingCount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DismissedWhileClosingKeepsPopupBelowOpen(bool withResult)
    {
        var gate = new TaskCompletionSource();
        var below = navigator.PopupAsync<string?>(1);
        factory.BindingContext = new ClosingContext(() => gate.Task);
        var above = navigator.PopupAsync<string?>(2);

        var close = withResult ? navigator.CloseAsync("above") : navigator.CloseAsync();
        Dismiss();
        Assert.Null(await above.ConfigureAwait(true));
        gate.SetResult();
        await close.ConfigureAwait(true);

        Assert.Single(page.Navigation.ModalStack);
        await navigator.CloseAsync("below");
        Assert.Equal("below", await below.ConfigureAwait(true));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ClosingCompletedJustAfterDismissKeepsPopupBelowOpen(bool withResult)
    {
        var gate = new TaskCompletionSource();
        var below = navigator.PopupAsync<string?>(1);
        factory.BindingContext = new ClosingContext(() => gate.Task);
        var above = navigator.PopupAsync<string?>(2);

        var close = withResult ? navigator.CloseAsync("above") : navigator.CloseAsync();
        Dismiss();
        gate.SetResult();
        await close.ConfigureAwait(true);
        Assert.Null(await above.ConfigureAwait(true));

        Assert.Single(page.Navigation.ModalStack);
        await navigator.CloseAsync("below");
        Assert.Equal("below", await below.ConfigureAwait(true));
    }

    [Fact]
    public async Task ClosedWhileDismissingKeepsPopupBelowOpen()
    {
        var closing = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var gate = new TaskCompletionSource();
        var closingCount = 0;
        var below = navigator.PopupAsync<string?>(1);
        factory.BindingContext = new ClosingContext(() =>
        {
            closingCount++;
            closing.TrySetResult();
            return gate.Task;
        });
        var above = navigator.PopupAsync<string?>(2);

        Dismiss();
        await closing.Task.ConfigureAwait(true);
        var close = navigator.CloseAsync("above");
        gate.SetResult();
        await close.ConfigureAwait(true);
        Assert.Null(await above.ConfigureAwait(true));

        Assert.Equal(1, closingCount);
        Assert.Single(page.Navigation.ModalStack);
        await navigator.CloseAsync("below");
        Assert.Equal("below", await below.ConfigureAwait(true));
    }

    [Fact]
    public async Task ResultOfPopupWithoutResultIsNotCarriedOver()
    {
        var first = navigator.PopupAsync(1);
        await navigator.CloseAsync("first");
        await first.ConfigureAwait(true);

        var second = navigator.PopupAsync<string?>(2);
        Dismiss();

        Assert.Null(await second.ConfigureAwait(true));
    }

    [Fact]
    public async Task ResultOfFailedCloseIsNotReturned()
    {
        var value = navigator.PopupAsync<string?>(1);
        await page.Navigation.PushModalAsync(new ContentPage());
        await Assert.ThrowsAnyAsync<Exception>(() => navigator.CloseAsync("failed").AsTask());
        await page.Navigation.PopModalAsync();
        Dismiss();

        Assert.Null(await value.ConfigureAwait(true));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FailedCloseCanBeRetried(bool withResult)
    {
        var value = navigator.PopupAsync<string?>(1);
        await page.Navigation.PushModalAsync(new ContentPage());
        await Assert.ThrowsAnyAsync<Exception>(() => CloseAsync().AsTask());
        await page.Navigation.PopModalAsync();
        await CloseAsync();

        Assert.Empty(page.Navigation.ModalStack);
        Assert.Equal(withResult ? "result" : null, await value.ConfigureAwait(true));

        ValueTask CloseAsync() => withResult ? navigator.CloseAsync("result") : navigator.CloseAsync();
    }

    [Fact]
    public async Task CloseBeforeShownCanBeRetried()
    {
        var gate = new TaskCompletionSource();
        factory.BindingContext = new InitializeContext(() => gate.Task);
        var value = navigator.PopupAsync<string, string?>(1, "parameter");

        await Assert.ThrowsAnyAsync<Exception>(() => navigator.CloseAsync("early").AsTask());
        gate.SetResult();
        while (page.Navigation.ModalStack.Count == 0)
        {
            await Task.Delay(1, TestContext.Current.CancellationToken);
        }

        await navigator.CloseAsync("result");
        Assert.Equal("result", await value.ConfigureAwait(true));
    }

    private void Dismiss() => page.Navigation.ModalStack[^1].SendBackButtonPressed();

    private sealed class TestApplication(Page page) : Application
    {
        protected override Window CreateWindow(IActivationState? activationState) => new(page);
    }

    private sealed class PopupFactory : IPopupFactory
    {
        public object? BindingContext { get; set; }

        public ContentView Create(Type type) => new() { BindingContext = BindingContext };
    }

    private sealed class InitializeContext(Func<Task> initialize) : IPopupInitializeAsync<string>
    {
        public async ValueTask Initialize(string parameter) => await initialize().ConfigureAwait(true);
    }

    private sealed class ClosingContext(Func<Task> closing) : IPopupClosingAsync
    {
        public async ValueTask OnClosing() => await closing().ConfigureAwait(true);
    }

    private sealed class TestDispatcherProvider : IDispatcherProvider
    {
        public IDispatcher GetForCurrentThread() => new TestDispatcher();
    }

    private sealed class TestDispatcher : IDispatcher
    {
        public bool IsDispatchRequired => false;

        public bool Dispatch(Action action)
        {
            action();
            return true;
        }

        public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();

        public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
    }
}
