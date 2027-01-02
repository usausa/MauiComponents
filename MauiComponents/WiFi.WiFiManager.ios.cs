namespace MauiComponents;

using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

using CoreFoundation;

using Foundation;

using Network;

using NetworkExtension;

using UIKit;

using NWPath = Network.NWPath;
using NWPathStatus = Network.NWPathStatus;

#pragma warning disable CA1822
public sealed partial class WiFiManager
{
    private const string DefaultInterfaceName = "en0";

    private const int MaxSignalLevel = 4;

    private const int ConnectRetryCount = 20;

    private const int ConnectRetryInterval = 500;

#pragma warning disable CA2213
    private NWPathMonitor? monitor;

    private NSObject? activeObserver;
#pragma warning restore CA2213

    private NWPath? currentPath;

    private int revision;

    public partial bool IsSupported => true;

    public partial bool IsRadioOn => FindAddresses(DefaultInterfaceName).Any();

    public partial bool StartScan() => false;

    public partial void OpenSettings()
    {
        using var url = new NSUrl(UIApplication.OpenSettingsUrlString);
        UIApplication.SharedApplication.OpenUrl(url, new UIApplicationOpenUrlOptions(), null);
    }

    public async ValueTask<WiFiConnectResult> ConnectAsync(string ssid, string? password = null, bool wep = false, bool hidden = false, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();

        using var configuration = String.IsNullOrEmpty(password)
            ? new NEHotspotConfiguration(ssid)
            : new NEHotspotConfiguration(ssid, password, wep);
        configuration.Hidden = hidden;

        try
        {
            await NEHotspotConfigurationManager.SharedManager.ApplyConfigurationAsync(configuration).WaitAsync(token).ConfigureAwait(true);
        }
        catch (NSErrorException e)
        {
            return (NEHotspotConfigurationError)e.Error.Code switch
            {
                NEHotspotConfigurationError.AlreadyAssociated => WiFiConnectResult.Connected,
                NEHotspotConfigurationError.UserDenied => WiFiConnectResult.Canceled,
                _ => WiFiConnectResult.Failed
            };
        }

        for (var i = 0; i < ConnectRetryCount; i++)
        {
            var network = await NEHotspotNetwork.FetchCurrentAsync().WaitAsync(token).ConfigureAwait(true);
            if (IsConnected(network))
            {
                return WiFiConnectResult.Connected;
            }

            await Task.Delay(ConnectRetryInterval, token).ConfigureAwait(true);
        }

        return WiFiConnectResult.Failed;

        bool IsConnected(NEHotspotNetwork? network) => network?.Ssid == ssid;
    }

    public void Disconnect(string ssid) =>
        NEHotspotConfigurationManager.SharedManager.RemoveConfiguration(ssid);

    public async ValueTask<IReadOnlyList<string>> GetConfiguredSsidsAsync()
    {
        return Normalize(await NEHotspotConfigurationManager.SharedManager.GetConfiguredSsidsAsync().ConfigureAwait(true));

        static string[] Normalize(string[]? values) => values ?? [];
    }

    private partial void Start()
    {
        activeObserver = NSNotificationCenter.DefaultCenter.AddObserver(
            UIApplication.DidBecomeActiveNotification,
            _ => Refresh());

        monitor = new NWPathMonitor(NWInterfaceType.Wifi)
        {
            SnapshotHandler = path =>
            {
                currentPath = path;
                Refresh();
            }
        };
        monitor.SetQueue(DispatchQueue.MainQueue);
        monitor.Start();
    }

    private partial void Stop()
    {
        revision++;

        if (activeObserver is not null)
        {
            NSNotificationCenter.DefaultCenter.RemoveObserver(activeObserver);
            activeObserver = null;
        }

        monitor?.Cancel();
        monitor = null;
        currentPath = null;

        UpdateAccessPoints([]);
        Update(null);
    }

    private void Refresh()
    {
        if (currentPath is null)
        {
            return;
        }

        var current = ++revision;
        if (currentPath.Status != NWPathStatus.Satisfied)
        {
            UpdateIfChanged(null);
            return;
        }

        NEHotspotNetwork.FetchCurrent(x => OnFetched(current, x));
    }

    private void OnFetched(int current, NEHotspotNetwork? network)
    {
        var ssid = network?.Ssid ?? string.Empty;
        var bssid = network?.Bssid ?? string.Empty;
        var strength = network?.SignalStrength ?? 0;
        DispatchQueue.MainQueue.DispatchAsync(() =>
        {
            if ((current == revision) && (currentPath is not null))
            {
                UpdateIfChanged(Compose(currentPath, ssid, bssid, strength));
            }
        });
    }

    private void UpdateIfChanged(WiFiConnection? connection)
    {
        if (connection != Connection)
        {
            Update(connection);
        }
    }

    private static WiFiConnection Compose(NWPath path, string ssid, string bssid, double strength)
    {
        var name = DefaultInterfaceName;
        path.EnumerateInterfaces(x =>
        {
            if (x.InterfaceType == NWInterfaceType.Wifi)
            {
                name = x.Name;
                return false;
            }

            return true;
        });

        var gateway = string.Empty;
        path.EnumerateGateways(x =>
        {
            if (IPAddress.TryParse(x.Hostname, out var address) && (address.AddressFamily == AddressFamily.InterNetwork))
            {
                gateway = address.ToString();
                return false;
            }

            return true;
        });

        return new WiFiConnection(
            ssid,
            bssid,
            0,
            (int)Math.Round(strength * MaxSignalLevel),
            MaxSignalLevel,
            0,
            0,
            0,
            0,
            string.Empty,
            FindAddresses(name).FirstOrDefault()?.ToString() ?? string.Empty,
            gateway,
            string.Empty);
    }

    private static IEnumerable<IPAddress> FindAddresses(string name) =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(x => x.Name == name)
            .SelectMany(static x => x.GetIPProperties().UnicastAddresses)
            .Select(static x => x.Address)
            .Where(static x => x.AddressFamily == AddressFamily.InterNetwork);
}
#pragma warning restore CA1822
