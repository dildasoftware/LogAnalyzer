
using System;

namespace LogAnalyzer.Domain.Entities;

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public LogLevel Level { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Source { get; set; } // Optional: Which module/class?
    public string RawLine { get; set; } = string.Empty; // Full original log line

    // Default constructor for serialization/ORMs
    public LogEntry() { }

    public LogEntry(DateTime timestamp, LogLevel level, string message, string rawLine, string? source = null)
    {
        Timestamp = timestamp;
        Level = level;
        Message = message;
        RawLine = rawLine;
        Source = source;
    }

    public override string ToString()
    {
        return $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level}] {Message}";
    }
}
