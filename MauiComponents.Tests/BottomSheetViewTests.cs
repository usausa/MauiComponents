namespace MauiComponents.Tests;

using MauiComponents.Controls;

public sealed class BottomSheetViewTests
{
    private const double GrabberHeight = 20;

    private const double Tolerance = 0.001;

    [Fact]
    public void FollowsContentHeightWhileOpen()
    {
        var content = CreateRows(2);
        var view = Open(new BottomSheetView { SheetContent = content });
        var opened = GetSheet(view).Height;

        content.Children.Add(new BoxView { HeightRequest = 100 });
        Layout(view);
        var grown = GetSheet(view).Height;

        content.Children.RemoveAt(0);
        content.Children.RemoveAt(0);
        content.Children.RemoveAt(0);
        content.Children.Add(new BoxView { HeightRequest = 30 });
        Layout(view);
        var shrunk = GetSheet(view).Height;

        Assert.Equal(200 + GrabberHeight, opened);
        Assert.Equal(300 + GrabberHeight, grown);
        Assert.Equal(30 + GrabberHeight, shrunk);
    }

    [Fact]
    public void MovesToHalfWhenContentGrowsBeyondHalf()
    {
        var content = CreateRows(2);
        var view = Open(new BottomSheetView { SheetContent = content, BackdropOpacity = 0.4 });
        var opened = GetSheet(view).TranslationY;

        content.Children.Add(new BoxView { HeightRequest = 380 });
        Layout(view);

        Assert.Equal(0, opened);
        Assert.Equal(100, GetSheet(view).TranslationY);
        Assert.Equal(0.4 * (1 - (100d / 600)), GetBackdrop(view).Opacity, Tolerance);
    }

    [Fact]
    public void LimitsHeightByExpandedRatio()
    {
        var view = Open(new BottomSheetView { SheetContent = CreateRows(20), ExpandedRatio = 0.9 });
        var opened = GetSheet(view).Height;

        view.ExpandedRatio = 0.6;
        Layout(view);

        Assert.Equal(900, opened);
        Assert.Equal(600, GetSheet(view).Height);
    }

    [Fact]
    public void AppliesHalfExpandedRatioWhileOpen()
    {
        var view = Open(new BottomSheetView { SheetContent = CreateRows(6), HalfExpandedRatio = 0.5, BackdropOpacity = 0.4 });
        var opened = GetSheet(view).TranslationY;

        view.HalfExpandedRatio = 0.3;

        Assert.Equal(120, opened);
        Assert.Equal(320, GetSheet(view).TranslationY);
        Assert.Equal(0.4 * (1 - (320d / 620)), GetBackdrop(view).Opacity, Tolerance);
    }

    [Fact]
    public void MovesToHalfWhenViewIsResized()
    {
        var view = Open(new BottomSheetView { SheetContent = CreateRows(6) });
        var opened = GetSheet(view).TranslationY;

        Layout(view, 1100);

        Assert.Equal(120, opened);
        Assert.Equal(70, GetSheet(view).TranslationY);
    }

    [Fact]
    public void AppliesBackdropOpacityWhileOpen()
    {
        var view = Open(new BottomSheetView { SheetContent = CreateRows(1), BackdropOpacity = 0.4 });
        var opened = GetBackdrop(view).Opacity;

        view.BackdropOpacity = 0.8;

        Assert.Equal(0.4, opened, Tolerance);
        Assert.Equal(0.8, GetBackdrop(view).Opacity, Tolerance);
    }

    [Fact]
    public void KeepsBackdropTransparentWhileClosed()
    {
        var view = Open(new BottomSheetView { SheetContent = CreateRows(1), BackdropOpacity = 0.4 });
        view.IsOpen = false;

        view.BackdropOpacity = 0.8;

        Assert.Equal(0, GetBackdrop(view).Opacity);
    }

    [Fact]
    public void RecreatesContentWhenSheetTemplateChanges()
    {
        var view = Open(new BottomSheetView { SheetTemplate = new DataTemplate(static () => CreateRows(1)) });
        var opened = GetSheet(view).Height;

        view.SheetTemplate = new DataTemplate(static () => CreateRows(3));
        Layout(view);
        var changed = GetSheet(view).Height;

        view.IsOpen = false;
        view.SheetTemplate = new DataTemplate(static () => CreateRows(2));
        view.IsOpen = true;
        Layout(view);

        Assert.Equal(100 + GrabberHeight, opened);
        Assert.Equal(300 + GrabberHeight, changed);
        Assert.Equal(200 + GrabberHeight, GetSheet(view).Height);
    }

    [Fact]
    public void KeepsSheetContentWhenSheetTemplateChanges()
    {
        var content = CreateRows(1);
        var view = Open(new BottomSheetView { SheetContent = content });

        view.SheetTemplate = new DataTemplate(static () => CreateRows(3));

        Assert.Same(content, view.SheetContent);
    }

    [Fact]
    public async Task StaysExpandedWhenContentGrows()
    {
        var content = CreateRows(6);
        var view = Open(new BottomSheetView { SheetContent = content });
        var pan = GetPan(view);
        pan.SendPanStarted(view, 1);
        pan.SendPan(view, 0, -100, 1);
        await Task.Delay(150, TestContext.Current.CancellationToken);
        pan.SendPanCompleted(view, 1);
        var expanded = GetSheet(view).TranslationY;

        content.Children.Add(new BoxView { HeightRequest = 100 });
        Layout(view);

        Assert.Equal(0, expanded);
        Assert.Equal(0, GetSheet(view).TranslationY);
    }

    [Fact]
    public void KeepsPositionWhileDragging()
    {
        var view = Open(new BottomSheetView { SheetContent = CreateRows(6) });
        var pan = GetPan(view);
        pan.SendPanStarted(view, 1);
        pan.SendPan(view, 0, 50, 1);

        view.HalfExpandedRatio = 0.3;

        Assert.Equal(170, GetSheet(view).TranslationY);
    }

    private static BottomSheetView Open(BottomSheetView view)
    {
        view.Duration = 0;
        LayoutHost.Attach(view);
        Layout(view);
        view.IsOpen = true;
        Layout(view);
        return view;
    }

    private static void Layout(BottomSheetView view, double height = 1000) => LayoutHost.Layout(view, 400, height);

    private static Border GetSheet(BottomSheetView view) => (Border)view.Children[1];

    private static IPanGestureController GetPan(BottomSheetView view) => (IPanGestureController)GetSheet(view).Content!.GestureRecognizers[0];

    private static BoxView GetBackdrop(BottomSheetView view) => (BoxView)view.Children[0];

    private static VerticalStackLayout CreateRows(int count)
    {
        var layout = new VerticalStackLayout();
        for (var i = 0; i < count; i++)
        {
            layout.Children.Add(new BoxView { HeightRequest = 100 });
        }

        return layout;
    }
}
