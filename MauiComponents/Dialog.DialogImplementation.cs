namespace MauiComponents;

using CommunityToolkit.Maui.Core;

public sealed partial class DialogImplementation : IDialog
{
    // ReSharper disable once NotAccessedField.Local
#pragma warning disable IDE0052
    private readonly IDeviceDisplay deviceDisplay;
#pragma warning restore IDE0052

    public DialogConfig Config { get; }

    public DialogImplementation(IDeviceDisplay deviceDisplay)
        : this(new DialogConfig(), deviceDisplay)
    {
    }

    public DialogImplementation(
        DialogConfig config,
        IDeviceDisplay deviceDisplay)
    {
        Config = config;
        this.deviceDisplay = deviceDisplay;
    }

    public partial ValueTask InformationAsync(string message, string? title, string ok, CancellationToken token);

    public partial ValueTask<bool> ConfirmAsync(string message, string? title, string ok, string cancel, bool defaultPositive, CancellationToken token);

    public partial ValueTask<Confirm3Result> Confirm3Async(string message, string? title, string ok, string cancel, string neutral, bool defaultPositive, CancellationToken token);

    public partial ValueTask<int> SelectAsync(string[] items, int selected, string? title, string? cancel, CancellationToken token);

    public partial ValueTask<PromptResult> PromptAsync(string? defaultValue, string? message, string? title, string ok, string cancel, string? placeHolder, PromptParameter? parameter, CancellationToken token);

    public partial IDisposable Indicator();

    public partial void Snackbar(string message, int duration, Color? color, Color? textColor);

    public async ValueTask ToastAsync(string text, bool longDuration, double textSize)
    {
        var toast = CommunityToolkit.Maui.Alerts.Toast.Make(text, longDuration ? ToastDuration.Long : ToastDuration.Short, textSize);
        await toast.Show().ConfigureAwait(true);
    }

    public IDisposable Lock()
    {
        var window = Application.Current!.Windows[0];
        return new LockOverlay(window, Config);
    }

    public ILoading Loading(string text = "")
    {
        var window = Application.Current!.Windows[0];
        return new LoadingOverlay(window, Config, text);
    }

    public IProgress Progress()
    {
        var window = Application.Current!.Windows[0];
        return new ProgressOverlay(window, Config);
    }

    private sealed class LockOverlay : WindowOverlay, IDisposable
    {
        public LockOverlay(IWindow window, DialogConfig configs)
            : base(window)
        {
            AddWindowElement(new ElementOverlay(configs));
            EnableDrawableTouchHandling = true;

            window.AddOverlay(this);
        }

        public void Dispose()
        {
            Window.RemoveOverlay(this);
        }

        private sealed class ElementOverlay : IWindowOverlayElement
        {
            private readonly DialogConfig configs;

            public ElementOverlay(DialogConfig configs)
            {
                this.configs = configs;
            }

            public void Draw(ICanvas canvas, RectF dirtyRect)
            {
                canvas.FillColor = configs.LockBackgroundColor;
                canvas.FillRectangle(dirtyRect);
            }

            public bool Contains(Point point) => true;
        }
    }

    private sealed class LoadingOverlay : WindowOverlay, ILoading
    {
        private readonly ElementOverlay overlay;

        public LoadingOverlay(IWindow window, DialogConfig options, string text)
            : base(window)
        {
            overlay = new ElementOverlay(options) { Text = text };
            AddWindowElement(overlay);
            EnableDrawableTouchHandling = true;

            window.AddOverlay(this);
        }

        public void Dispose()
        {
            Window.RemoveOverlay(this);
        }

        public void Update(string text)
        {
            overlay.Text = text;
            Invalidate();
        }

        private sealed class ElementOverlay : IWindowOverlayElement
        {
            private readonly DialogConfig options;

            public string Text { get; set; } = string.Empty;

            public ElementOverlay(DialogConfig options)
            {
                this.options = options;
            }

            public void Draw(ICanvas canvas, RectF dirtyRect)
            {
                canvas.FillColor = options.LoadingBackgroundColor;
                canvas.FillRectangle(dirtyRect);

                if (!String.IsNullOrEmpty(Text))
                {
                    var messageRect = new RectF(
                        options.LoadingMessageSideMargin,
                        (dirtyRect.Height / 2) - (options.LoadingMessageHeight / 2),
                        dirtyRect.Width - (options.LoadingMessageSideMargin * 2),
                        options.LoadingMessageHeight);

                    canvas.FillColor = options.LoadingMessageBackgroundColor;
                    canvas.FillRoundedRectangle(messageRect, options.LoadingMessageCornerRadius);

                    canvas.FontColor = options.LoadingMessageColor;
                    canvas.FontSize = options.LoadingMessageFontSize;
                    canvas.DrawString(Text, messageRect, HorizontalAlignment.Center, VerticalAlignment.Center);
                }
            }

            public bool Contains(Point point) => true;
        }
    }

    private sealed class ProgressOverlay : WindowOverlay, IProgress
    {
        private readonly ElementOverlay overlay;

        public ProgressOverlay(IWindow window, DialogConfig options)
            : base(window)
        {
            overlay = new ElementOverlay(options);
            AddWindowElement(overlay);
            EnableDrawableTouchHandling = true;

            window.AddOverlay(this);
        }

        public void Dispose()
        {
            Window.RemoveOverlay(this);
        }

        public void Update(double value)
        {
            overlay.Value = value switch
            {
                > 100 => 100,
                < 0 => 0,
                _ => value
            };
            Invalidate();
        }

        private sealed class ElementOverlay : IWindowOverlayElement
        {
            private readonly DialogConfig options;

            public double Value { get; set; }

            public ElementOverlay(DialogConfig options)
            {
                this.options = options;
            }

            public void Draw(ICanvas canvas, RectF dirtyRect)
            {
                canvas.FillColor = options.ProgressBackgroundColor;
                canvas.FillRectangle(dirtyRect);

                canvas.FillColor = options.ProgressAreaBackgroundColor;
                canvas.FillRoundedRectangle(
                    new RectF(
                        (dirtyRect.Width / 2) - options.ProgressAreaSize,
                        (dirtyRect.Height / 2) - options.ProgressAreaSize,
                        options.ProgressAreaSize * 2,
                        options.ProgressAreaSize * 2),
                    options.ProgressAreaCornerRadius);

                var arcRect = new RectF(
                    (dirtyRect.Width / 2) - options.ProgressSize,
                    (dirtyRect.Height / 2) - options.ProgressSize,
                    options.ProgressSize * 2,
                    options.ProgressSize * 2);

                canvas.StrokeSize = options.ProgressWidth;
                canvas.StrokeColor = options.ProgressCircleColor2;
                canvas.DrawArc(arcRect, 0, 360, false, false);

                canvas.StrokeColor = options.ProgressCircleColor1;
                var endAngle = 90 - (int)(360 * Value / 100);
                if (endAngle <= -270)
                {
                    canvas.DrawArc(arcRect, 0, 360, false, false);
                }
                else
                {
                    canvas.DrawArc(arcRect, 90, endAngle, true, false);
                }

                canvas.FontColor = options.ProgressValueColor;
                canvas.FontSize = options.ProgressValueFontSize;
                canvas.DrawString($"{Value:F1}%", arcRect, HorizontalAlignment.Center, VerticalAlignment.Center);
            }

            public bool Contains(Point point) => true;
        }
    }
}
