namespace MauiComponents.Tests;

using System.Collections.ObjectModel;

using MauiComponents.Controls;

public sealed class ItemsSourceChangeTests
{
    [Fact]
    public void TabStripFollowsItems()
    {
        var items = new ObservableCollection<string> { "A" };
        var view = new TabStrip { ItemTemplate = new DataTemplate(static () => new Label()), ItemsSource = items };

        AssertFollows(items, "B", x => view.ItemsSource = x, () => ((Layout)((Layout)((ScrollView)view.Content).Content)[0]).ToArray());
    }

    [Fact]
    public void ChipGroupFollowsItems()
    {
        var items = new ObservableCollection<string> { "A" };
        var view = new ChipGroup { ItemsSource = items };

        AssertFollows(items, "B", x => view.ItemsSource = x, () => ((Layout)view.Content).ToArray());
    }

    [Fact]
    public void SegmentedViewFollowsItems()
    {
        var items = new ObservableCollection<string> { "A" };
        var view = new SegmentedView { ItemsSource = items };

        AssertFollows(items, "B", x => view.ItemsSource = x, () => ((Layout)((Border)view.Content).Content!).OfType<Label>().ToArray());
    }

    [Fact]
    public void TreeViewFollowsRootNodes()
    {
        var items = new ObservableCollection<TreeNode> { new("A") };
        var view = new TreeView { ItemsSource = items };

        AssertFollows(items, new TreeNode("B"), x => view.ItemsSource = x, () => ((Layout)view.Content).ToArray());
    }

    private static void AssertFollows<T>(ObservableCollection<T> items, T item, Action<ObservableCollection<T>> replace, Func<IView[]> getViews)
    {
        items.Add(item);
        Assert.Equal(2, getViews().Length);

        items.RemoveAt(0);
        Assert.Single(getViews());

        ObservableCollection<T> next = [item, item, item];
        replace(next);
        var views = getViews();
        Assert.Equal(3, views.Length);

        items.Add(item);
        Assert.Equal(views, getViews());

        next.Clear();
        Assert.Empty(getViews());
    }
}
