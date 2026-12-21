namespace MauiComponents.Tests;

using Microsoft.Extensions.Logging;

internal static partial class Log
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Started {id}")]
    public static partial void InfoStarted(this ILogger logger, int id);

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed {id}")]
    public static partial void ErrorFailed(this ILogger logger, Exception exception, int id);
}
