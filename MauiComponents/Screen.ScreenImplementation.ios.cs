namespace MauiComponents;

using CoreFoundation;

using Foundation;

using UIKit;

public sealed partial class ScreenImplementation
{
    private const float BrightnessTolerance = 0.01f;

    private const int BrightnessSettleTime = 1000;

#pragma warning disable CA2213
    private NSObject? screenOnObserver;
    private NSObject? screenOffObserver;

    private NSObject? brightnessSuspendObserver;
    private NSObject? brightnessResumeObserver;

    private UIWindow? fullscreenWindow;
#pragma warning restore CA2213

    private float? requestedBrightness;

    private float originalBrightness;

    private bool isBrightnessSuspended;

    private long? brightnessChangedAt;

    private int brightnessRevision;

    private partial void PlatformDispose()
    {
        EnableDetectScreenState(false);
        SetFullscreen(false);
        ResetBrightness();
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

    public partial void SetScreenBrightness(float brightness)
    {
        if (brightness < 0)
        {
            ResetBrightness();
            return;
        }

        var screen = GetScreen();
        if (screen is null)
        {
            return;
        }

        if (requestedBrightness is null)
        {
            if (!IsBrightnessSettling())
            {
                originalBrightness = (float)screen.Brightness;
            }

            brightnessSuspendObserver = NSNotificationCenter.DefaultCenter.AddObserver(
                UIApplication.WillResignActiveNotification,
                _ => SuspendBrightness());
            brightnessResumeObserver = NSNotificationCenter.DefaultCenter.AddObserver(
                UIApplication.DidBecomeActiveNotification,
                _ => ResumeBrightness());
        }

        requestedBrightness = Math.Min(brightness, 1);
        if (!isBrightnessSuspended)
        {
            ApplyBrightness(screen, requestedBrightness.Value);
        }
    }
#pragma warning restore CA1024

    private void SuspendBrightness()
    {
        if (ReplaceBrightness(requestedBrightness, originalBrightness))
        {
            isBrightnessSuspended = true;
        }
        else
        {
            ReleaseBrightness();
        }
    }

    private void ResumeBrightness()
    {
        if (!isBrightnessSuspended)
        {
            return;
        }

        isBrightnessSuspended = false;
        if (!ReplaceBrightness(originalBrightness, requestedBrightness))
        {
            ReleaseBrightness();
        }
    }

    private void ResetBrightness()
    {
        if (!isBrightnessSuspended)
        {
            ReplaceBrightness(requestedBrightness, originalBrightness);
        }

        ReleaseBrightness();
    }

    private void ReleaseBrightness()
    {
        if (requestedBrightness is null)
        {
            return;
        }

        NSNotificationCenter.DefaultCenter.RemoveObserver(brightnessSuspendObserver!);
        NSNotificationCenter.DefaultCenter.RemoveObserver(brightnessResumeObserver!);
        brightnessSuspendObserver = null;
        brightnessResumeObserver = null;
        requestedBrightness = null;
        isBrightnessSuspended = false;
    }

    private bool ReplaceBrightness(float? current, float? value)
    {
        if ((current is null) || (value is null) || (GetScreen() is not { } screen) || (!IsBrightnessSettling() && (Math.Abs((float)screen.Brightness - current.Value) > BrightnessTolerance)))
        {
            return false;
        }

        ApplyBrightness(screen, value.Value);
        return true;
    }

    private void ApplyBrightness(UIScreen screen, float value)
    {
        var settling = IsBrightnessSettling();
        var revision = ++brightnessRevision;
        screen.Brightness = value;
        brightnessChangedAt = Environment.TickCount64;

        if (settling)
        {
            DispatchQueue.MainQueue.DispatchAfter(new DispatchTime(DispatchTime.Now, TimeSpan.FromMilliseconds(BrightnessSettleTime)), () =>
            {
                if ((revision == brightnessRevision) && (Math.Abs((float)screen.Brightness - value) > BrightnessTolerance))
                {
                    screen.Brightness = value;
                    brightnessChangedAt = Environment.TickCount64;
                }
            });
        }
    }

    private bool IsBrightnessSettling() =>
        (brightnessChangedAt is not null) && (Environment.TickCount64 - brightnessChangedAt.Value < BrightnessSettleTime);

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
