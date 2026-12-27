namespace MauiComponents;

using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Extensions;

public sealed partial class PopupNavigator : IPopupNavigator
{
    private readonly IPopupFactory popupFactory;

    private readonly IPopupPlugin[] plugins;

    private readonly Func<Type, object, PopupOptions>? optionFactory;

    private readonly Dictionary<object, Type> popupTypes;

    private readonly List<PopupEntry> popups = [];

    public PopupNavigator(IPopupFactory popupFactory, IEnumerable<IPopupPlugin> plugins, PopupNavigatorConfig config)
    {
        this.popupFactory = popupFactory;
        this.plugins = plugins.ToArray();
        optionFactory = config.OptionFactory;
        popupTypes = new Dictionary<object, Type>(config.PopupTypes);
    }

    public async ValueTask PopupAsync(object id)
    {
        if (!popupTypes.TryGetValue(id, out var type))
        {
            throw new ArgumentException($"Invalid id=[{id}]", nameof(id));
        }

        var view = CreateView(type);

        var popup = OpenView(view);
        try
        {
            var option = optionFactory?.Invoke(type, id);
            await ShowAsync(x => x.ShowPopupAsync(view, option)).ConfigureAwait(true);
        }
        finally
        {
            await CloseViewAsync(popup).ConfigureAwait(true);
        }
    }

    public async ValueTask PopupAsync<TParameter>(object id, TParameter parameter)
    {
        if (!popupTypes.TryGetValue(id, out var type))
        {
            throw new ArgumentException($"Invalid id=[{id}]", nameof(id));
        }

        var view = CreateView(type);

        var popup = OpenView(view);
        try
        {
            if (view.BindingContext is IPopupInitialize<TParameter> initialize)
            {
                initialize.Initialize(parameter);
            }

            if (view.BindingContext is IPopupInitializeAsync<TParameter> initializeAsync)
            {
                await initializeAsync.Initialize(parameter).ConfigureAwait(true);
            }

            var option = optionFactory?.Invoke(type, id);
            await ShowAsync(x => x.ShowPopupAsync(view, option)).ConfigureAwait(true);
        }
        finally
        {
            await CloseViewAsync(popup).ConfigureAwait(true);
        }
    }

    public async ValueTask<TResult> PopupAsync<TResult>(object id)
    {
        if (!popupTypes.TryGetValue(id, out var type))
        {
            throw new ArgumentException($"Invalid id=[{id}]", nameof(id));
        }

        var view = CreateView(type);

        var popup = OpenView(view);
        try
        {
            var option = optionFactory?.Invoke(type, id);
            var result = await ShowAsync(x => x.ShowPopupAsync<TResult>(view, option)).ConfigureAwait(true);
            return ResolveResult(popup, result);
        }
        finally
        {
            await CloseViewAsync(popup).ConfigureAwait(true);
        }
    }

    public async ValueTask<TResult> PopupAsync<TParameter, TResult>(object id, TParameter parameter)
    {
        if (!popupTypes.TryGetValue(id, out var type))
        {
            throw new ArgumentException($"Invalid id=[{id}]", nameof(id));
        }

        var view = CreateView(type);

        var popup = OpenView(view);
        try
        {
            if (view.BindingContext is IPopupInitialize<TParameter> initialize)
            {
                initialize.Initialize(parameter);
            }

            if (view.BindingContext is IPopupInitializeAsync<TParameter> initializeAsync)
            {
                await initializeAsync.Initialize(parameter).ConfigureAwait(true);
            }

            var option = optionFactory?.Invoke(type, id);
            var result = await ShowAsync(x => x.ShowPopupAsync<TResult>(view, option)).ConfigureAwait(true);
            return ResolveResult(popup, result);
        }
        finally
        {
            await CloseViewAsync(popup).ConfigureAwait(true);
        }
    }

    private static TResult ResolveResult<TResult>(PopupEntry popup, IPopupResult<TResult>? result)
    {
        if (popup.Result is TResult value)
        {
            return value;
        }

        return (result is null) || result.WasDismissedByTappingOutsideOfPopup ? default! : result.Result ?? default!;
    }

    private static partial ValueTask<T?> ShowAsync<T>(Func<Page, Task<T>> show)
        where T : class;

    public async ValueTask CloseAsync()
    {
        var popup = BeginClose();
        if (popup is not null)
        {
            try
            {
                await NotifyClosingAsync(popup.View).ConfigureAwait(true);
                if (IsDismissed(popup.View))
                {
                    return;
                }

                await Application.Current!.Windows[0].Page!.ClosePopupAsync().ConfigureAwait(true);
            }
            catch
            {
                popup.IsClosing = false;
                throw;
            }
        }
    }

    public async ValueTask CloseAsync<TResult>(TResult result)
    {
        var popup = BeginClose();
        if (popup is not null)
        {
            try
            {
                await NotifyClosingAsync(popup.View).ConfigureAwait(true);
                if (IsDismissed(popup.View))
                {
                    return;
                }

                popup.Result = result;
                await Application.Current!.Windows[0].Page!.ClosePopupAsync(result).ConfigureAwait(true);
            }
            catch
            {
                popup.Result = null;
                popup.IsClosing = false;
                throw;
            }
        }
    }

    private PopupEntry? BeginClose()
    {
        if ((popups.Count == 0) || popups[^1].IsClosing)
        {
            return null;
        }

        var popup = popups[^1];
        popup.IsClosing = true;
        return popup;
    }

    private static async ValueTask NotifyClosingAsync(ContentView view)
    {
        if (view.BindingContext is IPopupClosing closing)
        {
            closing.OnClosing();
        }

        if (view.BindingContext is IPopupClosingAsync closingAsync)
        {
            await closingAsync.OnClosing().ConfigureAwait(true);
        }
    }

    private static bool IsDismissed(ContentView view)
    {
        var element = view.Parent;
        while (element is not null and not Page)
        {
            element = element.Parent;
        }

        return (element is Page page) && !Application.Current!.Windows[0].Page!.Navigation.ModalStack.Contains(page);
    }

    private ContentView CreateView(Type type)
    {
        var view = popupFactory.Create(type);

        foreach (var plugin in plugins)
        {
            plugin.Extend(view);
        }

        if (view.BindingContext is IPopupNavigatorAware aware)
        {
            aware.SetPopupNavigator(this);
        }

        return view;
    }

    private PopupEntry OpenView(ContentView view)
    {
        var popup = new PopupEntry(view);
        popups.Add(popup);

        foreach (var plugin in plugins)
        {
            plugin.OnOpening(view);
        }

        return popup;
    }

    private async ValueTask CloseViewAsync(PopupEntry popup)
    {
        var view = popup.View;
        if (!popup.IsClosing)
        {
            popup.IsClosing = true;
            await NotifyClosingAsync(view).ConfigureAwait(true);
        }

        popups.Remove(popup);

        foreach (var plugin in plugins)
        {
            plugin.OnClosed(view);
        }

        view.Behaviors.Clear();
        view.Triggers.Clear();

        if (view.Content is not null)
        {
            Cleanup(view.Content);
        }

        if (view is IDisposable disposable)
        {
            disposable.Dispose();
        }

        (view.BindingContext as IDisposable)?.Dispose();
        view.BindingContext = null;
    }

    private static void Cleanup(IVisualTreeElement parent)
    {
        if (parent is VisualElement visualElement)
        {
            visualElement.Behaviors.Clear();
            visualElement.Triggers.Clear();
        }

        foreach (var child in parent.GetVisualChildren())
        {
            Cleanup(child);
        }
    }

    private sealed class PopupEntry(ContentView view)
    {
        public ContentView View { get; } = view;

        public bool IsClosing { get; set; }

        public object? Result { get; set; }
    }
}
