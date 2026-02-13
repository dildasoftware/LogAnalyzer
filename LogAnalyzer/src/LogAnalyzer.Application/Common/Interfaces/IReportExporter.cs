
using System.Collections.Generic;
using LogAnalyzer.Domain.Entities;

namespace LogAnalyzer.Application.Common.Interfaces;

public interface IReportExporter
{
    // Logları alır ve belirtilen dosya yoluna rapor olarak kaydeder
    void Export(IEnumerable<LogEntry> logs, string destinationPath);
}
