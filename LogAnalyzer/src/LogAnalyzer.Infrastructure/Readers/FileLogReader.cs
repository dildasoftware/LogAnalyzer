
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using LogAnalyzer.Application.Common.Interfaces;

namespace LogAnalyzer.Infrastructure.Readers;

public class FileLogReader : ILogReader
{
    public IEnumerable<string> ReadLogs(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Log file not found: {filePath}");
        }

        // Streaming read: Does not load the whole file into memory at once
        // This is crucial for handling large log files (GBs of data)
        foreach (var line in File.ReadLines(filePath))
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                yield return line;
            }
        }
    }

    public async IAsyncEnumerable<string> ReadLogsAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Log file not found: {filePath}");
        }

        using var reader = new StreamReader(filePath);
        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                yield return line;
            }
        }
    }
}
