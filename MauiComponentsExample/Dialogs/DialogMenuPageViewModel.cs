namespace MauiComponentsExample.Dialogs;

using System.Globalization;
using System.Windows.Input;

using MauiComponents;

using Smart.Maui.ViewModels;

public sealed class DialogMenuPageViewModel : ExtendViewModelBase
{
    private int count;

    public ICommand InformationCommand { get; }
    public ICommand ConfirmCommand { get; }
    public ICommand Confirm3Command { get; }
    public ICommand SelectCommand { get; }
    public ICommand InputCommand { get; }
#if IOS
    public ICommand SelectDateCommand { get; }
    public ICommand SelectTimeCommand { get; }
    public ICommand SnackbarActionCommand { get; }
#else
    public ICommand? SelectDateCommand => null;
    public ICommand? SelectTimeCommand => null;
    public ICommand? SnackbarActionCommand => null;
#endif
    public ICommand IndicatorCommand { get; }
    public ICommand LockCommand { get; }
    public ICommand LoadingCommand { get; }
    public ICommand ProgressCommand { get; }
    public ICommand SnackbarCommand { get; }
    public ICommand ToastCommand { get; }

    public ICommand PopupCommand { get; }

    public DialogMenuPageViewModel(IDialog dialog, IPopupNavigator popupNavigator)
    {
        InformationCommand = MakeAsyncCommand(async () => await dialog.InformationAsync("Information"));
        ConfirmCommand = MakeAsyncCommand(async () =>
        {
            var result = await dialog.ConfirmAsync("Confirm");
            await dialog.InformationAsync($"Result={result}");
        });
        Confirm3Command = MakeAsyncCommand(async () =>
        {
            var result = await dialog.Confirm3Async("Confirm3");
            await dialog.InformationAsync($"Result={result}");
        });
        SelectCommand = MakeAsyncCommand(async () =>
        {
            var result = await dialog.SelectAsync(["Item-1", "Item-2", "Item-3"], cancel: "Cancel");
            await dialog.InformationAsync($"Result={result}");
        });
        InputCommand = MakeAsyncCommand(async () =>
        {
            var result = await dialog.PromptAsync(defaultValue: "123", parameter: new PromptParameter { PromptType = PromptType.Number, MaxLength = 5 });
            if (result.Accepted)
            {
                await dialog.InformationAsync($"Result={result.Text}");
            }
        });
#if IOS
        SelectDateCommand = MakeAsyncCommand(async () =>
        {
            var result = await dialog.SelectDateAsync(title: "Date");
            await dialog.InformationAsync($"Result={result}");
        });
        SelectTimeCommand = MakeAsyncCommand(async () =>
        {
            var result = await dialog.SelectTimeAsync(title: "Time");
            await dialog.InformationAsync($"Result={result}");
        });
        SnackbarActionCommand = MakeAsyncCommand(async () =>
        {
            var result = await dialog.SnackbarAsync("Item deleted", "Undo");
            await dialog.InformationAsync($"Result={result}");
        });
#endif
        IndicatorCommand = MakeAsyncCommand(async () =>
        {
            using var loading = dialog.Indicator();

            await Task.Delay(3000);
        });
        LockCommand = MakeAsyncCommand(async () =>
        {
            using var loading = dialog.Lock();

            await Task.Delay(3000);
        });
        LoadingCommand = MakeAsyncCommand(async () =>
        {
            using var loading = dialog.Loading();

            loading.Update("Connecting...");
            await Task.Delay(1000);
            loading.Update("Downloading...");
            await Task.Delay(2000);
            loading.Update("Updating...");
            await Task.Delay(1000);
        });
        ProgressCommand = MakeAsyncCommand(async () =>
        {
            using var loading = dialog.Progress();

            for (var i = 0; i <= 1000; i += 2)
            {
                loading.Update(i / 10d);
                await Task.Delay(1);
            }
        });
        SnackbarCommand = MakeDelegateCommand(() => dialog.Snackbar("Warning", 3000, Colors.Orange));
        PopupCommand = MakeAsyncCommand(async () =>
        {
            var result = await popupNavigator.PopupAsync<string, bool>(DialogId.Sample, DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
            await dialog.InformationAsync($"Result={result}");
        });
        ToastCommand = MakeAsyncCommand(async () =>
        {
            count++;
            await dialog.ToastAsync($"Count={count}");
        });
    }
}
