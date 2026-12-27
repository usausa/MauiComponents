namespace MauiComponents;

using CommunityToolkit.Maui.Core;

using CoreGraphics;

using Microsoft.Maui.Platform;

using UIKit;

public sealed partial class DialogImplementation
{
#pragma warning disable CA1822
    public async partial ValueTask InformationAsync(string message, string? title, string ok, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        var tcs = new TaskCompletionSource<bool>();
#pragma warning disable CA2000
        var alert = UIAlertController.Create(title, message, UIAlertControllerStyle.Alert);
#pragma warning restore CA2000
#pragma warning disable CA2000
        alert.AddAction(UIAlertAction.Create(ok, UIAlertActionStyle.Default, _ => tcs.TrySetResult(true)));
#pragma warning restore CA2000
        await PresentAsync(alert, tcs, token).ConfigureAwait(true);
    }
#pragma warning restore CA1822

#pragma warning disable CA1822
    public async partial ValueTask<bool> ConfirmAsync(string message, string? title, string ok, string cancel, bool defaultPositive, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        var tcs = new TaskCompletionSource<bool>();
#pragma warning disable CA2000
        var alert = UIAlertController.Create(title, message, UIAlertControllerStyle.Alert);
#pragma warning restore CA2000
        AddAction(alert, ok, UIAlertActionStyle.Default, defaultPositive, () => tcs.TrySetResult(true));
        AddAction(alert, cancel, UIAlertActionStyle.Cancel, !defaultPositive, () => tcs.TrySetResult(false));

        return await PresentAsync(alert, tcs, token).ConfigureAwait(true);
    }
#pragma warning restore CA1822

#pragma warning disable CA1822
    public async partial ValueTask<Confirm3Result> Confirm3Async(string message, string? title, string ok, string cancel, string neutral, bool defaultPositive, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        var tcs = new TaskCompletionSource<Confirm3Result>();
#pragma warning disable CA2000
        var alert = UIAlertController.Create(title, message, UIAlertControllerStyle.Alert);
#pragma warning restore CA2000
        AddAction(alert, ok, UIAlertActionStyle.Default, defaultPositive, () => tcs.TrySetResult(Confirm3Result.Positive));
        AddAction(alert, neutral, UIAlertActionStyle.Default, false, () => tcs.TrySetResult(Confirm3Result.Neutral));
        AddAction(alert, cancel, UIAlertActionStyle.Cancel, !defaultPositive, () => tcs.TrySetResult(Confirm3Result.Negative));

        return await PresentAsync(alert, tcs, token).ConfigureAwait(true);
    }
#pragma warning restore CA1822

    private static void AddAction(UIAlertController alert, string title, UIAlertActionStyle style, bool preferred, Action handler)
    {
        using var action = UIAlertAction.Create(title, style, _ => handler());
        alert.AddAction(action);
        if (preferred)
        {
            alert.PreferredAction = action;
        }
    }

#pragma warning disable CA1822
    public async partial ValueTask<int> SelectAsync(string[] items, int selected, string? title, string? cancel, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        var tcs = new TaskCompletionSource<int>();
#pragma warning disable CA2000
        var alert = UIAlertController.Create(title, null, UIAlertControllerStyle.ActionSheet);
#pragma warning restore CA2000
        for (var i = 0; i < items.Length; i++)
        {
            var index = i;
#pragma warning disable CA2000
            alert.AddAction(UIAlertAction.Create(items[i], UIAlertActionStyle.Default, _ => tcs.TrySetResult(index)));
#pragma warning restore CA2000
        }

        if ((cancel is not null) || (alert.PopoverPresentationController is not null))
        {
#pragma warning disable CA2000
            alert.AddAction(UIAlertAction.Create(cancel ?? string.Empty, UIAlertActionStyle.Cancel, _ => tcs.TrySetResult(-1)));
#pragma warning restore CA2000
        }

        return await PresentAsync(alert, tcs, token).ConfigureAwait(true);
    }
#pragma warning restore CA1822

#pragma warning disable CA1822
    public async partial ValueTask<PromptResult> PromptAsync(string? defaultValue, string? message, string? title, string ok, string cancel, string? placeHolder, PromptParameter? parameter, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        var param = parameter ?? PromptParameter.Default;
        var tcs = new TaskCompletionSource<PromptResult>();
        UITextField? textField = null;

#pragma warning disable CA2000
        var alert = UIAlertController.Create(title, message, UIAlertControllerStyle.Alert);
#pragma warning restore CA2000
        alert.AddTextField(field =>
        {
            textField = field;
            field.Text = defaultValue;
            field.Placeholder = placeHolder;
            field.KeyboardType = param.PromptType switch
            {
                PromptType.Number => param.Sign ? UIKeyboardType.NumbersAndPunctuation : UIKeyboardType.NumberPad,
                PromptType.Decimal => param.Sign ? UIKeyboardType.NumbersAndPunctuation : UIKeyboardType.DecimalPad,
                _ => UIKeyboardType.Default
            };
            field.ShouldChangeCharacters = (f, range, replacement) =>
                PromptFilter.CanReplace(f.Text ?? string.Empty, (int)range.Location, (int)range.Length, replacement, param);

            if (!String.IsNullOrEmpty(defaultValue))
            {
                field.SelectAll(field);
            }
        });

#pragma warning disable CA2000
        alert.AddAction(UIAlertAction.Create(
            ok,
            UIAlertActionStyle.Default,
            _ => tcs.TrySetResult(new PromptResult(true, textField?.Text ?? string.Empty))));
#pragma warning restore CA2000
#pragma warning disable CA2000
        alert.AddAction(UIAlertAction.Create(
            cancel,
            UIAlertActionStyle.Cancel,
            _ => tcs.TrySetResult(PromptResult.Cancel)));
#pragma warning restore CA2000

        return await PresentAsync(alert, tcs, token).ConfigureAwait(true);
    }
#pragma warning restore CA1822

    public partial IDisposable Indicator()
    {
        var window = Platform.GetCurrentUIViewController()!.View!.Window!;
        var overlay = new IndicatorOverlay(window.Bounds, Config);
        window.AddSubview(overlay);
        return overlay;
    }

#pragma warning disable CA1822
    public partial void Snackbar(string message, int duration, Microsoft.Maui.Graphics.Color? color, Microsoft.Maui.Graphics.Color? textColor)
    {
        var options = new SnackbarOptions();
        if (color is not null)
        {
            options.BackgroundColor = color;
        }

        if (textColor is not null)
        {
            options.TextColor = textColor;
        }

        _ = CommunityToolkit.Maui.Alerts.Snackbar.Make(message, actionButtonText: string.Empty, duration: TimeSpan.FromMilliseconds(duration), visualOptions: options).Show();
    }
#pragma warning restore CA1822

    private static async Task<T> PresentAsync<T>(UIAlertController alert, TaskCompletionSource<T> tcs, CancellationToken token)
    {
        var vc = Platform.GetCurrentUIViewController()!;
        if (alert.PopoverPresentationController is { } popover)
        {
            popover.SourceView = vc.View!;
            popover.SourceRect = new CGRect(
                vc.View!.Bounds.GetMidX(), vc.View.Bounds.GetMidY(), 0, 0);
            popover.PermittedArrowDirections = UIPopoverArrowDirection.Any;
        }

        await vc.PresentViewControllerAsync(alert, true).ConfigureAwait(true);

        var registration = token.Register(() => Dismiss(alert, () => tcs.TrySetCanceled(token)));
        await using (registration.ConfigureAwait(true))
        {
            return await tcs.Task.ConfigureAwait(true);
        }
    }

    private static void Dismiss(UIAlertController alert, Action completed) =>
        MainThread.BeginInvokeOnMainThread(() => alert.DismissViewController(true, completed));

    private sealed class IndicatorOverlay : UIView
    {
        private readonly UIActivityIndicatorView indicator;

        public IndicatorOverlay(CGRect frame, DialogConfig config)
            : base(frame)
        {
            AutoresizingMask = UIViewAutoresizing.FlexibleWidth | UIViewAutoresizing.FlexibleHeight;
            BackgroundColor = config.LockBackgroundColor.ToPlatform();

            indicator = new UIActivityIndicatorView(UIActivityIndicatorViewStyle.Large)
            {
                AutoresizingMask = UIViewAutoresizing.FlexibleMargins,
                Center = new CGPoint(Bounds.GetMidX(), Bounds.GetMidY()),
                Color = config.IndicatorColor.ToPlatform()
            };
            var scale = config.IndicatorSize / indicator.Bounds.Width;
            indicator.Transform = CGAffineTransform.MakeScale(scale, scale);
            indicator.StartAnimating();
            AddSubview(indicator);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                RemoveFromSuperview();
                indicator.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
