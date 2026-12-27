namespace MauiComponents;

using System.Globalization;
using System.Runtime.CompilerServices;

using Microsoft.Extensions.Logging;

public sealed class SimpleLogFormat : LogFormat
{
    public static SimpleLogFormat Instance { get; } = new();

    public override string Format<TState>(
        LogLevel logLevel,
        DateTime timestamp,
        string categoryName,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        var message = String.Create(CultureInfo.InvariantCulture, $"{timestamp:yyyy/MM/dd HH:mm:ss.fff} [{LogLevelFormat(logLevel)}] ({categoryName}) - {formatter(state, exception)}");
        return exception is null ? message : message + Environment.NewLine + exception;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string LogLevelFormat(LogLevel level)
    {
        // ReSharper disable StringLiteralTypo
        return level switch
        {
            LogLevel.Trace => "TRAC",
            LogLevel.Debug => "DBUG",
            LogLevel.Information => "INFO",
            LogLevel.Warning => "WARN",
            LogLevel.Error => "EROR",
            LogLevel.Critical => "CRIT",
            _ => "NONE"
        };
        // ReSharper restore StringLiteralTypo
    }
}
