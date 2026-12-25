namespace MauiComponents;

using Activity = Android.App.Activity;

public sealed partial class PopupNavigator
{
    private static async partial ValueTask<T?> ShowAsync<T>(Func<Page, Task<T>> show)
        where T : class
    {
        var window = Application.Current!.Windows.FirstOrDefault(static x => (x.Handler?.PlatformView is not Activity activity) || !activity.IsClosing());
        if (window is null)
        {
            return null;
        }

        var activity = window.Handler?.PlatformView as Activity;
        var closing = new TaskCompletionSource();
        ActivityResolver.Closing += OnClosing;
        try
        {
            var task = show(window.Page!);
            var completed = await Task.WhenAny(task, closing.Task).ConfigureAwait(true);
            return completed == task ? await task.ConfigureAwait(true) : null;
        }
        finally
        {
            ActivityResolver.Closing -= OnClosing;
        }

        void OnClosing(Activity closingActivity)
        {
            if (closingActivity.Equals(activity))
            {
                closing.TrySetResult();
            }
        }
    }
}
