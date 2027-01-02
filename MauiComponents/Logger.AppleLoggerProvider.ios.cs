namespace MauiComponents;

using System.Collections.Concurrent;

using CoreFoundation;

using Foundation;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class AppleLoggerProvider : ILoggerProvider
{
    private readonly ConcurrentBag<OSLog> logs = [];

    private readonly AppleLoggerOptions options;

    private readonly string subsystem;

    public AppleLoggerProvider(IOptions<AppleLoggerOptions> options)
    {
        this.options = options.Value;
        subsystem = this.options.Subsystem ?? NSBundle.MainBundle.BundleIdentifier ?? string.Empty;
    }

    public void Dispose()
    {
        while (logs.TryTake(out var log))
        {
            log.Dispose();
        }
    }

    public ILogger CreateLogger(string categoryName)
    {
        if (options.ShortCategory)
        {
            var index = categoryName.LastIndexOf('.', StringComparison.Ordinal);
            if (index >= 0)
            {
                categoryName = categoryName[(index + 1)..];
            }
        }

        var log = new OSLog(subsystem, categoryName);
        logs.Add(log);
        return new AppleLogger(log, categoryName, options.Threshold, options.Format ?? MessageLogFormat.Instance);
    }
}
