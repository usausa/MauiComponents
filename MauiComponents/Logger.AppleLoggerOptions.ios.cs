namespace MauiComponents;

using Microsoft.Extensions.Logging;

public sealed class AppleLoggerOptions
{
    public string? Subsystem { get; set; }

    public bool ShortCategory { get; set; }

    public LogLevel Threshold { get; set; } = LogLevel.Trace;

    public LogFormat? Format { get; set; }
}
