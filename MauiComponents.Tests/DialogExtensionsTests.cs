namespace MauiComponents.Tests;

public sealed class DialogExtensionsTests
{
    [Fact]
    public async Task SelectAsyncPassesToken()
    {
        using var source = new CancellationTokenSource();
        var dialog = new FakeDialog();

        var result = await dialog.SelectAsync(["a", "b"], static x => x, 1, "title", "cancel", source.Token);

        Assert.Equal("b", result);
        Assert.Equal(source.Token, dialog.Token);
    }

    private sealed class FakeDialog : IDialog
    {
        public CancellationToken Token { get; private set; }

        public ValueTask<int> SelectAsync(string[] items, int selected = -1, string? title = null, string? cancel = null, CancellationToken token = default)
        {
            Token = token;
            return ValueTask.FromResult(selected);
        }

        public ValueTask InformationAsync(string message, string? title = null, string ok = "OK", CancellationToken token = default) => throw new NotSupportedException();

        public ValueTask<bool> ConfirmAsync(string message, string? title = null, string ok = "OK", string cancel = "Cancel", bool defaultPositive = false, CancellationToken token = default) => throw new NotSupportedException();

        public ValueTask<Confirm3Result> Confirm3Async(string message, string? title = null, string ok = "Yes", string cancel = "No", string neutral = "Maybe", bool defaultPositive = false, CancellationToken token = default) => throw new NotSupportedException();

        public ValueTask<PromptResult> PromptAsync(string? defaultValue = null, string? message = null, string? title = null, string ok = "OK", string cancel = "Cancel", string? placeHolder = null, PromptParameter? parameter = null, CancellationToken token = default) => throw new NotSupportedException();

        public IDisposable Indicator() => throw new NotSupportedException();

        public IDisposable Lock() => throw new NotSupportedException();

        public ILoading Loading(string text = "") => throw new NotSupportedException();

        public IProgress Progress() => throw new NotSupportedException();

        public void Snackbar(string message, int duration = 1000, Color? color = null, Color? textColor = null) => throw new NotSupportedException();

        public ValueTask ToastAsync(string text, bool longDuration = false, double textSize = 14) => throw new NotSupportedException();
    }
}
