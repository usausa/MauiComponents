namespace MauiComponentsExample.Devices;

using System.Globalization;
using System.Windows.Input;

using MauiComponents;

using Smart.Maui.ViewModels;
using Smart.Mvvm;

[ObservableGeneratorOption(Reactive = true, ViewModel = true)]
public sealed partial class SpeechPageViewModel : ExtendViewModelBase
{
    private readonly ISpeechService speechService;

    [ObservableProperty]
    public partial string Text { get; set; } = "こんにちは";

    [ObservableProperty]
    public partial string Status { get; set; } = "-";

    [ObservableProperty]
    public partial string RecognizedText { get; set; } = string.Empty;

    public ICommand SpeakCommand { get; }

    public ICommand SpeakCancelCommand { get; }

    public ICommand RecognizeCommand { get; }

    public ICommand RecognizeStopCommand { get; }

    public ICommand RecognizeCancelCommand { get; }

    public SpeechPageViewModel(ISpeechService speechService)
    {
        this.speechService = speechService;

        SpeakCommand = MakeDelegateCommand(() => _ = speechService.SpeakAsync(Text).AsTask());
        SpeakCancelCommand = MakeDelegateCommand(speechService.SpeakCancel);
        RecognizeCommand = MakeAsyncCommand(async () =>
        {
            RecognizedText = string.Empty;
            Status = await speechService.RecognizeAsync(CultureInfo.GetCultureInfo("ja-JP")) ? "Listening" : "Denied";
        });
        RecognizeStopCommand = MakeAsyncCommand(async () => await speechService.RecognizeStopAsync());
        RecognizeCancelCommand = MakeAsyncCommand(async () => await speechService.RecognizeCancelAsync());
    }

    public void Start() => speechService.Recognized += OnRecognized;

    public void Stop()
    {
        speechService.SpeakCancel();
        speechService.RecognizeCancel();
        speechService.Recognized -= OnRecognized;
    }

    private void OnRecognized(object? sender, SpeechRecognizeEventArgs e)
    {
        RecognizedText = e.Text;
        if (e.Complete)
        {
            Status = "Completed";
        }
    }
}
