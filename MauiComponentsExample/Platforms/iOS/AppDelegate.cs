// ReSharper disable CheckNamespace
#pragma warning disable IDE0130
namespace MauiComponentsExample;

using Foundation;

[Register("AppDelegate")]
public sealed class AppDelegate : MauiUIApplicationDelegate
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
