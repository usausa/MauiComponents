namespace MauiComponents;

using Foundation;

using UIKit;

public sealed partial class ScreenImplementation
{
#pragma warning disable CA2213
    private NSObject? screenOnObserver;
    private NSObject? screenOffObserver;

    private UIWindow? fullscreenWindow;
#pragma warning restore CA2213

    private partial void PlatformDispose()
    {
        EnableDetectScreenState(false);
        SetFullscreen(false);
    }

    // ------------------------------------------------------------
    // Fullscreen
    // ------------------------------------------------------------

    public partial void SetFullscreen(bool value)
    {
        if (value)
        {
            if ((fullscreenWindow is not null) || (GetKeyWindow() is not { WindowScene: { } scene } window))
            {
                return;
            }

            fullscreenWindow = new UIWindow(scene)
            {
                BackgroundColor = UIColor.Clear,
                RootViewController = new FullscreenViewController(window),
                UserInteractionEnabled = false,
                WindowLevel = window.WindowLevel + 1,
                Hidden = false
            };
        }
        else
        {
            if (fullscreenWindow is null)
            {
                return;
            }

            fullscreenWindow.Hidden = true;
            fullscreenWindow.WindowScene = null;
            fullscreenWindow.Dispose();
            fullscreenWindow = null;
        }
    }

    // ------------------------------------------------------------
    // Orientation
    // ------------------------------------------------------------

#pragma warning disable CA1822
    public partial void SetOrientation(DisplayOrientation orientation)
    {
        if (!OperatingSystem.IsIOSVersionAtLeast(16))
        {
            return;
        }

        var window = GetKeyWindow();
        if (window?.WindowScene is null)
        {
            return;
        }

        window.RootViewController?.SetNeedsUpdateOfSupportedInterfaceOrientations();
        using var preferences = new UIWindowSceneGeometryPreferencesIOS(orientation switch
        {
            DisplayOrientation.Landscape => UIInterfaceOrientationMask.Landscape,
            DisplayOrientation.Portrait => UIInterfaceOrientationMask.Portrait,
            _ => UIInterfaceOrientationMask.All
        });
        window.WindowScene.RequestGeometryUpdate(preferences, null);
    }
#pragma warning restore CA1822

    // ------------------------------------------------------------
    // State
    // ------------------------------------------------------------

    public partial void EnableDetectScreenState(bool value)
    {
        if (value)
        {
            if (screenOnObserver is not null)
            {
                return;
            }

            screenOnObserver = NSNotificationCenter.DefaultCenter.AddObserver(
                UIApplication.DidBecomeActiveNotification,
                _ => RaiseScreenStateChanged(ScreenStateEventArgs.On));
            screenOffObserver = NSNotificationCenter.DefaultCenter.AddObserver(
                UIApplication.DidEnterBackgroundNotification,
                _ => RaiseScreenStateChanged(ScreenStateEventArgs.Off));
        }
        else
        {
            if (screenOnObserver is null)
            {
                return;
            }

            NSNotificationCenter.DefaultCenter.RemoveObserver(screenOnObserver);
            NSNotificationCenter.DefaultCenter.RemoveObserver(screenOffObserver!);
            screenOnObserver = null;
            screenOffObserver = null;
        }
    }

    // ------------------------------------------------------------
    // Brightness
    // ------------------------------------------------------------

#pragma warning disable CA1024
#pragma warning disable CA1822
    public partial float GetScreenBrightness()
    {
        return (float)(GetScreen()?.Brightness ?? 0);
    }
#pragma warning restore CA1822

#pragma warning disable CA1822
    public partial void SetScreenBrightness(float brightness)
    {
        var screen = GetScreen();
        if (screen is null)
        {
            return;
        }

        screen.Brightness = brightness;
    }
#pragma warning restore CA1822
#pragma warning restore CA1024

    // ------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------

    private static UIScreen? GetScreen() =>
        UIApplication.SharedApplication.ConnectedScenes
            .OfType<UIWindowScene>()
            .FirstOrDefault()?.Screen;

    private static UIWindow? GetKeyWindow() =>
        UIApplication.SharedApplication.ConnectedScenes
            .OfType<UIWindowScene>()
            .SelectMany(s => s.Windows)
            .FirstOrDefault(w => w.IsKeyWindow);

    private sealed class FullscreenViewController : UIViewController
    {
        private readonly UIWindow window;

        public FullscreenViewController(UIWindow window)
        {
            this.window = window;
        }

        public override bool PrefersStatusBarHidden() => true;

        public override bool PrefersHomeIndicatorAutoHidden => true;

        public override UIInterfaceOrientationMask GetSupportedInterfaceOrientations() =>
            window.RootViewController?.GetSupportedInterfaceOrientations() ?? base.GetSupportedInterfaceOrientations();
    }
}
