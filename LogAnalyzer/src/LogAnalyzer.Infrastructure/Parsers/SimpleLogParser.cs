
using System;
using System.Globalization;
using LogAnalyzer.Application.Common.Interfaces;
using LogAnalyzer.Domain.Entities;

namespace LogAnalyzer.Infrastructure.Parsers;

public class SimpleLogParser : ILogParser
{
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    public LogEntry Parse(string input)
    {
        if (TryParse(input, out var entry))
        {
            return entry!;
        }
        
        throw new FormatException($"Invalid log format: {input}");
    }

    public bool TryParse(string input, out LogEntry? entry)
    {
        entry = null;
        if (string.IsNullOrWhiteSpace(input) || input.Length < 20) return false;

        try
        {
            // Expected Format: [2023-10-27 12:00:00] [INFO] Message ...
            
            // 1. Extract Date
            int dateStart = input.IndexOf('[');
            int dateEnd = input.IndexOf(']');

            if (dateStart == -1 || dateEnd == -1 || dateEnd < dateStart) return false;

            string dateStr = input.Substring(dateStart + 1, dateEnd - dateStart - 1);
            if (!DateTime.TryParseExact(dateStr, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var timestamp))
            {
                // Can't parse date, maybe different format? Fail for now.
                return false; 
            }

            // 2. Extract Level
            int levelStart = input.IndexOf('[', dateEnd + 1);
            int levelEnd = input.IndexOf(']', levelStart + 1);

            if (levelStart == -1 || levelEnd == -1) return false;

            string levelStr = input.Substring(levelStart + 1, levelEnd - levelStart - 1);
            
            // Default to Unknown if parse fails
            if (!Enum.TryParse<LogLevel>(levelStr, true, out var level))
            {
                level = LogLevel.Unknown;
            }

            // 3. Extract Message
            string message = input.Substring(levelEnd + 1).Trim();

            // 4. Create Entry
            entry = new LogEntry(timestamp, level, message, input);
            return true;
        }
        catch
        {
            // Any rigorous exception means parsing failed
            return false;
        }
    }
}
