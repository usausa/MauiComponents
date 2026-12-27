namespace MauiComponents.Controls;

using System.Collections.Specialized;

internal sealed class ItemsObserver<T> : IDisposable
    where T : class
{
    private readonly WeakReference<T> owner;

    private readonly INotifyCollectionChanged collection;

    private readonly Action<T> changed;

    public ItemsObserver(T owner, INotifyCollectionChanged collection, Action<T> changed)
    {
        this.owner = new WeakReference<T>(owner);
        this.collection = collection;
        this.changed = changed;
        collection.CollectionChanged += OnCollectionChanged;
    }

    public void Dispose()
    {
        collection.CollectionChanged -= OnCollectionChanged;
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (owner.TryGetTarget(out var target))
        {
            changed(target);
        }
        else
        {
            Dispose();
        }
    }
}
