namespace MauiComponents.Tests;

using CommunityToolkit.Maui.Media;

internal sealed class FakeSpeechToText : ISpeechToText
{
    public event EventHandler<SpeechToTextRecognitionResultUpdatedEventArgs>? RecognitionResultUpdated;

    public event EventHandler<SpeechToTextRecognitionResultCompletedEventArgs>? RecognitionResultCompleted;

    public event EventHandler<SpeechToTextStateChangedEventArgs>? StateChanged
    {
        add { }
        remove { }
    }

    public SpeechToTextState CurrentState { get; private set; } = SpeechToTextState.Stopped;

    public Task StartListenAsync(SpeechToTextOptions options, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        CurrentState = SpeechToTextState.Listening;
        return Task.CompletedTask;
    }

    public Task StopListenAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        CurrentState = SpeechToTextState.Stopped;
        return Task.CompletedTask;
    }

    public Task<bool> RequestPermissions(CancellationToken cancellationToken = default) => Task.FromResult(true);

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public void Update(string text) => RecognitionResultUpdated?.Invoke(this, new SpeechToTextRecognitionResultUpdatedEventArgs(text));

    public void Complete(string text) => RecognitionResultCompleted?.Invoke(this, new SpeechToTextRecognitionResultCompletedEventArgs(new SpeechToTextResult(text, null)));
}
