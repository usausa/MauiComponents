namespace MauiComponentsExample.Networks;

using System.Windows.Input;

using MauiComponents;

using Smart.Maui.ViewModels;
using Smart.Mvvm;

[ObservableGeneratorOption(Reactive = true, ViewModel = true)]
public sealed partial class WiFiPageViewModel : ExtendViewModelBase
{
    private readonly IWiFiManager wifiManager;

    [ObservableProperty]
    public partial string Status { get; set; } = string.Empty;

    [ObservableProperty]
    public partial WiFiConnection? Connection { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<WiFiAccessPoint> AccessPoints { get; set; } = [];

    [ObservableProperty]
    public partial string ConnectSsid { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ConnectPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ConnectResult { get; set; } = string.Empty;

    public ICommand PermissionCommand { get; }

    public ICommand ScanCommand { get; }

    public ICommand SettingsCommand { get; }

    public ICommand ConnectCommand { get; }

    public ICommand DisconnectCommand { get; }

    public WiFiPageViewModel(IWiFiManager wifiManager)
    {
        this.wifiManager = wifiManager;

        PermissionCommand = MakeAsyncCommand(Permissions.RequestAsync<Permissions.LocationWhenInUse>);
        ScanCommand = MakeDelegateCommand(() => wifiManager.StartScan());
        SettingsCommand = MakeDelegateCommand(wifiManager.OpenSettings);
#if IOS
        ConnectCommand = MakeAsyncCommand(async () => ConnectResult = $"{await wifiManager.ConnectAsync(ConnectSsid, ConnectPassword)}");
        DisconnectCommand = MakeDelegateCommand(() => wifiManager.Disconnect(ConnectSsid));
#else
        ConnectCommand = MakeDelegateCommand(static () => { });
        DisconnectCommand = MakeDelegateCommand(static () => { });
#endif
    }

    public void Start()
    {
        wifiManager.StateChanged += OnStateChanged;
        wifiManager.Enabled = true;
        Refresh();
    }

    public void Stop()
    {
        wifiManager.Enabled = false;
        wifiManager.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(object? sender, EventArgs e) => Refresh();

    private void Refresh()
    {
        Connection = wifiManager.Connection;
        AccessPoints = wifiManager.AccessPoints;
        Status = Connection is not null ? "Connected" : "Disconnected";
    }
}
