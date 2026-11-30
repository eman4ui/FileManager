namespace FileManager.Models;

public enum LogLevel
{
	Info,
	Success,
	Warning,
	Error
}

public class LogEntry
{
	public DateTime Time { get; set; }
	public LogLevel Level { get; set; }
	public string Message { get; set; } = "";

	public LogEntry(DateTime time, LogLevel level, string message)
	{
		Time = time;
		Level = level;
		Message = message;
	}
}