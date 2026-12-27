namespace MauiComponents.Tests;

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public sealed class LoggerTests
{
    private static readonly DateTime Timestamp = new(2026, 12, 21, 10, 20, 30, 123, DateTimeKind.Local);

    private static readonly Func<string, Exception?, string> Formatter = static (state, _) => state;

    [Fact]
    public void SimpleLogFormatWritesExceptionTypeMessageAndStackTrace()
    {
        var exception = CreateThrownException();

        var text = SimpleLogFormat.Instance.Format(LogLevel.Error, Timestamp, "Category", "Failed", exception, Formatter);

        Assert.Contains(typeof(InvalidOperationException).FullName!, text, StringComparison.Ordinal);
        Assert.Contains("Broken state", text, StringComparison.Ordinal);
        Assert.Contains(nameof(ThrowInvalidOperation), text, StringComparison.Ordinal);
        Assert.Contains(exception.StackTrace!, text, StringComparison.Ordinal);
    }

    [Fact]
    public void SimpleLogFormatWritesExceptionOnLinesAfterMessage()
    {
        var exception = CreateThrownException();

        var text = SimpleLogFormat.Instance.Format(LogLevel.Error, Timestamp, "Category", "Failed", exception, Formatter);

        Assert.Equal(HeadFormat(Timestamp, "EROR", "Category", "Failed") + Environment.NewLine + exception, text);
    }

    [Fact]
    public void SimpleLogFormatWithoutExceptionIsUnchanged()
    {
        var text = SimpleLogFormat.Instance.Format(LogLevel.Information, Timestamp, "Category", "Message", null, Formatter);

        Assert.Equal(HeadFormat(Timestamp, "INFO", "Category", "Message"), text);
    }

    [Theory]
    [InlineData("ar-SA")]
    [InlineData("th-TH")]
    [InlineData("fi-FI")]
    public void SimpleLogFormatTimestampDoesNotDependOnCulture(string culture)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);

            var text = SimpleLogFormat.Instance.Format(LogLevel.Information, Timestamp, "Category", "Message", null, Formatter);

            Assert.Equal("2026/12/21 10:20:30.123 [INFO] (Category) - Message", text);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void MessageLogFormatWithExceptionReturnsFormatterOutputOnly()
    {
        var exception = CreateThrownException();

        var text = MessageLogFormat.Instance.Format(LogLevel.Error, Timestamp, "Category", "Failed", exception, Formatter);

        Assert.Equal("Failed", text);
    }

    [Fact]
    public void FileLoggerWritesExceptionToFile()
    {
        var directory = CreateWorkDirectory();
        var exception = CreateThrownException();

        using var provider = new FileLoggerProvider(Options.Create(new FileLoggerOptions { Directory = directory, Prefix = "test" }));
        var logger = provider.CreateLogger("Category");
        logger.ErrorFailed(exception, 42);
        provider.Flush();

        var text = ReadSingleLogFile(directory);

        Assert.Contains("[EROR] (Category) - Failed 42", text, StringComparison.Ordinal);
        Assert.Contains(typeof(InvalidOperationException).FullName!, text, StringComparison.Ordinal);
        Assert.Contains("Broken state", text, StringComparison.Ordinal);
        Assert.Contains(exception.StackTrace!, text, StringComparison.Ordinal);
    }

    [Fact]
    public void FileLoggerWritesOneLineWithoutException()
    {
        var directory = CreateWorkDirectory();

        using var provider = new FileLoggerProvider(Options.Create(new FileLoggerOptions { Directory = directory, Prefix = "test" }));
        var logger = provider.CreateLogger("Category");
        logger.InfoStarted(42);
        provider.Flush();

        var lines = ReadSingleLogFile(directory).Split(Environment.NewLine);

        Assert.Equal(2, lines.Length);
        Assert.EndsWith("[INFO] (Category) - Started 42", lines[0], StringComparison.Ordinal);
        Assert.Equal(string.Empty, lines[1]);
    }

    private static string HeadFormat(DateTime timestamp, string level, string categoryName, string message) =>
        String.Create(CultureInfo.InvariantCulture, $"{timestamp:yyyy/MM/dd HH:mm:ss.fff} [{level}] ({categoryName}) - {message}");

    private static InvalidOperationException CreateThrownException()
    {
        try
        {
            ThrowInvalidOperation();
        }
        catch (InvalidOperationException e)
        {
            return e;
        }

        throw new UnreachableException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowInvalidOperation() => throw new InvalidOperationException("Broken state");

    private static string CreateWorkDirectory() => Path.Combine(AppContext.BaseDirectory, "work", Guid.NewGuid().ToString("N"));

    private static string ReadSingleLogFile(string directory)
    {
        var file = Assert.Single(Directory.GetFiles(directory, "*.log"));
        using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
