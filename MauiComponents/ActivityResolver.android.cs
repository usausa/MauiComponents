namespace MauiComponents;

using Android.App;
using Android.OS;

using Application = Android.App.Application;

public static class ActivityResolver
{
    private static readonly List<Activity> Activities = [];

    private static ActivityLifecycleCallbacks? callbacks;

    internal static event Action<Activity>? Closing;

    public static Activity CurrentActivity => (Activities.FindLast(static x => !x.IsClosing()) ?? Activities.LastOrDefault())!;

    public static void Init(Activity activity)
    {
        Activate(activity);

        if (callbacks is not null)
        {
            return;
        }

        callbacks = new ActivityLifecycleCallbacks();
        activity.Application!.RegisterActivityLifecycleCallbacks(callbacks);
    }

    private static void Activate(Activity activity)
    {
        Activities.RemoveAll(x => x.IsDestroyed || x.Equals(activity));
        Activities.Add(activity);
    }

    internal static bool IsClosing(this Activity activity) => activity.IsFinishing || activity.IsChangingConfigurations || activity.IsDestroyed;

    private sealed class ActivityLifecycleCallbacks : Java.Lang.Object, Application.IActivityLifecycleCallbacks
    {
        public void OnActivityCreated(Activity activity, Bundle? savedInstanceState)
        {
            Activate(activity);
        }

        public void OnActivityDestroyed(Activity activity)
        {
            Closing?.Invoke(activity);

            if (Activities.Count > 1)
            {
                Activities.Remove(activity);
            }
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
            Activate(activity);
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
