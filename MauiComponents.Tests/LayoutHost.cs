namespace MauiComponents.Tests;

using Microsoft.Maui.Handlers;

internal static class LayoutHost
{
    public static void Attach(View view)
    {
        AttachHandlers(view);
        view.DescendantAdded += static (_, e) => AttachHandlers((VisualElement)e.Element);
    }

    public static void Layout(View view, double width, double height)
    {
        ((IView)view).Measure(width, height);
        ((IView)view).Arrange(new Rect(0, 0, width, height));
    }

    private static void AttachHandlers(VisualElement element)
    {
        element.Handler ??= new LayoutHandler();
        foreach (var child in ((IVisualTreeElement)element).GetVisualChildren().OfType<VisualElement>())
        {
            AttachHandlers(child);
        }
    }

    private sealed class LayoutHandler() : ViewHandler<IView, object>(new PropertyMapper<IView>())
    {
        protected override object CreatePlatformView() => new();

        public override Size GetDesiredSize(double widthConstraint, double heightConstraint)
        {
            var width = Math.Min(Double.IsNaN(VirtualView.Width) ? widthConstraint : VirtualView.Width, VirtualView.MaximumWidth);
            var height = Math.Min(Double.IsNaN(VirtualView.Height) ? heightConstraint : VirtualView.Height, VirtualView.MaximumHeight);
            var size = VirtualView is ICrossPlatformLayout layout ? layout.CrossPlatformMeasure(width, height) : Size.Zero;
            return new Size(
                Double.IsNaN(VirtualView.Width) ? Math.Min(size.Width, width) : width,
                Double.IsNaN(VirtualView.Height) ? Math.Min(size.Height, height) : height);
        }

        public override void PlatformArrange(Rect rect) =>
            (VirtualView as ICrossPlatformLayout)?.CrossPlatformArrange(new Rect(Point.Zero, rect.Size));
    }
}
