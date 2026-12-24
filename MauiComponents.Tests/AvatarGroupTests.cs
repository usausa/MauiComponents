namespace MauiComponents.Tests;

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;

using MauiComponents.Controls;

public sealed class AvatarGroupTests
{
    [Fact]
    public void RebuildsContentWhenCollectionChanges()
    {
        var items = new CountingCollection { "1.png" };
        var group = new AvatarGroup { ItemsSource = items };

        items.Add("2.png");

        Assert.Equal(2, GetPanel(group).Count);
    }

    [Fact]
    public void RebuildsContentAfterGarbageCollection()
    {
        var items = new CountingCollection { "1.png" };
        var group = new AvatarGroup { ItemsSource = items };
        CollectGarbage();

        items.Add("2.png");

        Assert.Equal(2, GetPanel(group).Count);
    }

    [Fact]
    public void StopsObservingPreviousItemsSource()
    {
        var previous = new CountingCollection { "1.png" };
        var current = new CountingCollection { "1.png" };
        var group = new AvatarGroup { ItemsSource = previous };

        group.ItemsSource = current;

        Assert.Equal(0, previous.Observers);
        Assert.Equal(1, current.Observers);
    }

    [Fact]
    public void ReleasesControlWhileCollectionIsAlive()
    {
        var items = new CountingCollection { "1.png" };
        var reference = CreateAndDiscard(items);

        CollectGarbage();
        items.Add("2.png");

        Assert.False(reference.IsAlive);
        Assert.Equal(0, items.Observers);
    }

    private static Layout GetPanel(AvatarGroup group) => (Layout)group.Content;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference CreateAndDiscard(CountingCollection items) =>
        new(new AvatarGroup { ItemsSource = items });

    private static void CollectGarbage()
    {
        for (var i = 0; i < 3; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    private sealed class CountingCollection : ObservableCollection<string>
    {
        public int Observers { get; private set; }

        public override event NotifyCollectionChangedEventHandler? CollectionChanged
        {
            add
            {
                base.CollectionChanged += value;
                Observers++;
            }
            remove
            {
                base.CollectionChanged -= value;
                Observers--;
            }
        }
    }
}
