using FileManager.Models;

namespace FileManager.Services;

public class LogService
{
    private readonly object _lock = new object();
    private readonly List<LogEntry> _entries = new List<LogEntry>();

    public event Action<LogEntry>? MessageLogged;
    public event Action? Cleared;

    public void Log(string message, LogLevel level = LogLevel.Info)
    {
        LogEntry entry = new LogEntry(DateTime.Now, level, message);

        lock (_lock)
        {
            _entries.Add(entry);
        }

        if (MessageLogged != null)
        {
            MessageLogged(entry);
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _entries.Clear();
        }

        if (Cleared != null)
        {
            Cleared();
        }
    }
}