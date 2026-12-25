namespace MauiComponents;

public sealed partial class PopupNavigator
{
    private static async partial ValueTask<T?> ShowAsync<T>(Func<Page, Task<T>> show)
        where T : class =>
        await show(Application.Current!.Windows[0].Page!).ConfigureAwait(true);
}
