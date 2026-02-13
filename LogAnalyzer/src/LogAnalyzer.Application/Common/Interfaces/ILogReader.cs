
using System.Collections.Generic;

namespace LogAnalyzer.Application.Common.Interfaces;

public interface ILogReader
{
    IEnumerable<string> ReadLogs(string filePath);
    IAsyncEnumerable<string> ReadLogsAsync(string filePath);
}
