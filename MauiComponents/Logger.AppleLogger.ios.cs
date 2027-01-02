namespace MauiComponents;

using CoreFoundation;

using Microsoft.Extensions.Logging;

internal sealed class AppleLogger : ILogger
{
    private readonly OSLog log;

    private readonly string categoryName;

    private readonly LogLevel threshold;

    private readonly LogFormat format;

    public AppleLogger(OSLog log, string categoryName, LogLevel threshold, LogFormat format)
    {
        this.log = log;
        this.categoryName = categoryName;
        this.threshold = threshold;
        this.format = format;
    }

    public bool IsEnabled(LogLevel logLevel) => (logLevel >= threshold) && (logLevel != LogLevel.None);

    public IDisposable BeginScope<TState>(TState state)
        where TState : notnull
        => NullScope.Instance;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        var message = format.Format(logLevel, DateTime.Now, categoryName, state, exception, formatter);
        if ((exception is not null) && (format is MessageLogFormat))
        {
            message += Environment.NewLine + exception;
        }

        log.Log(ToOsLogLevel(logLevel), message);
    }

    private static OSLogLevel ToOsLogLevel(LogLevel logLevel) => logLevel switch
    {
        LogLevel.Trace or LogLevel.Debug => OSLogLevel.Debug,
        LogLevel.Information => OSLogLevel.Info,
        LogLevel.Error => OSLogLevel.Error,
        LogLevel.Critical => OSLogLevel.Fault,
        _ => OSLogLevel.Default
    };
}
