namespace MauiComponents.Tests;

using System.Globalization;

using CommunityToolkit.Maui.Media;

public sealed class SpeechServiceTests : IAsyncDisposable
{
    private readonly FakeSpeechToText speechToText = new();

    public ValueTask DisposeAsync() => speechToText.DisposeAsync();

    [Fact]
    public async Task RecognizeCancelStopsListening()
    {
        using var service = new SpeechService(TextToSpeech.Default, speechToText);
        await service.RecognizeAsync(CultureInfo.InvariantCulture);

        Cancel(service);

        Assert.Equal(SpeechToTextState.Stopped, speechToText.CurrentState);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RecognizeCancelRaisesCompletedOnce(bool async)
    {
        using var service = new SpeechService(TextToSpeech.Default, speechToText);
        var events = new List<(bool Complete, string Text)>();
        service.Recognized += (_, e) => events.Add((e.Complete, e.Text));
        await service.RecognizeAsync(CultureInfo.InvariantCulture);
        speechToText.Update("partial");

        if (async)
        {
            await service.RecognizeCancelAsync();
        }
        else
        {
            Cancel(service);
        }

        speechToText.Complete("late");

        Assert.Equal([(false, "partial"), (true, "partial")], events);
    }

    [Fact]
    public async Task RecognizeAfterCancelListensAgain()
    {
        using var service = new SpeechService(TextToSpeech.Default, speechToText);
        await service.RecognizeAsync(CultureInfo.InvariantCulture);
        Cancel(service);

        Assert.True(await service.RecognizeAsync(CultureInfo.InvariantCulture));
        Assert.Equal(SpeechToTextState.Listening, speechToText.CurrentState);
    }

    private static void Cancel(SpeechService service) => service.RecognizeCancel();
}
