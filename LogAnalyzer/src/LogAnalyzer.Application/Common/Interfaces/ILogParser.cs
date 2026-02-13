
using LogAnalyzer.Domain.Entities;

namespace LogAnalyzer.Application.Common.Interfaces;

public interface ILogParser
{
    /// <summary>
    /// Parses a raw log line into a LogEntry object. Throws an exception if parsing fails.
    /// </summary>
    LogEntry Parse(string input);

    /// <summary>
    /// Attempts to parse a raw log line. Returns true if successful, false otherwise.
    /// </summary>
    bool TryParse(string input, out LogEntry? entry);
}
