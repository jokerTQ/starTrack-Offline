using System.Text;
using Microsoft.Extensions.Logging;

namespace StarTrack.Offline;

/// <summary>
/// Minimal file (plus logcat via Console) logger for the on-device host. There is no ILogger
/// provider in the shared framework that writes to a file, and the device has no console.
/// </summary>
public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly StreamWriter _writer;
    private readonly object _gate = new();

    public FileLoggerProvider(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        _writer = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite), Encoding.UTF8)
        {
            AutoFlush = true,
        };
    }

    public ILogger CreateLogger(string categoryName) => new FileLogger(this, categoryName);

    public void Dispose()
    {
        lock (_gate) _writer.Dispose();
    }

    private sealed class FileLogger(FileLoggerProvider owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;
            var shortCategory = category.StartsWith("StarTrack", StringComparison.Ordinal) ? category["StarTrack".Length..] : category;
            var line = $"{DateTime.Now:HH:mm:ss.fff} [{Tag(logLevel)}]{shortCategory}: {formatter(state, exception)}";
            if (exception is not null) line += "\n" + exception;
            lock (owner._gate) owner._writer.WriteLine(line);
            Console.WriteLine("STARTrack " + line);
        }

        private static string Tag(LogLevel level) => level switch
        {
            LogLevel.Trace => "TRC",
            LogLevel.Debug => "DBG",
            LogLevel.Information => "INF",
            LogLevel.Warning => "WRN",
            LogLevel.Error => "ERR",
            LogLevel.Critical => "CRT",
            _ => "???",
        };
    }
}