namespace MauiComponents;

using Android.App;
using Android.OS;

using Application = Android.App.Application;

public static class ActivityResolver
{
    private static ActivityLifecycleCallbacks? callbacks;

    internal static event Action<Activity>? Closing;

    public static Activity CurrentActivity { get; private set; } = default!;

    public static void Init(Activity activity)
    {
        CurrentActivity = activity;

        if (callbacks is not null)
        {
            return;
        }

        callbacks = new ActivityLifecycleCallbacks();
        activity.Application!.RegisterActivityLifecycleCallbacks(callbacks);
    }

    internal static bool IsClosing(this Activity activity) => activity.IsFinishing || activity.IsChangingConfigurations || activity.IsDestroyed;

    private sealed class ActivityLifecycleCallbacks : Java.Lang.Object, Application.IActivityLifecycleCallbacks
    {
        public void OnActivityCreated(Activity activity, Bundle? savedInstanceState)
        {
            CurrentActivity = activity;
        }

        public void OnActivityDestroyed(Activity activity)
        {
            Closing?.Invoke(activity);
        }

        public void OnActivityPaused(Activity activity)
        {
            if (activity.IsClosing())
            {
                Closing?.Invoke(activity);
            }
        }

        public void OnActivityResumed(Activity activity)
        {
            CurrentActivity = activity;
        }

        public void OnActivitySaveInstanceState(Activity activity, Bundle outState)
        {
        }

        public void OnActivityStarted(Activity activity)
        {
        }

        public void OnActivityStopped(Activity activity)
        {
        }
    }
}
