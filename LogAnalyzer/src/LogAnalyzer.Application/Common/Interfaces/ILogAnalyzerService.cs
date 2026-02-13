
using System;
using System.Collections.Generic;
using LogAnalyzer.Domain.Entities;

namespace LogAnalyzer.Application.Common.Interfaces;

public interface ILogAnalyzerService
{
    // Belirli bir kritere göre logları filtreler
    IEnumerable<LogEntry> FilterLogs(IEnumerable<LogEntry> logs, Func<LogEntry, bool> predicate);

    // Anahtar kelimeye göre arama yapar
    IEnumerable<LogEntry> SearchLogs(IEnumerable<LogEntry> logs, string keyword);

    // Logların özet istatistiğini çıkarır (Level count gibi)
    Dictionary<LogLevel, int> CountByLevel(IEnumerable<LogEntry> logs);

    // En yoğun hata alınan saati bulur
    DateTime? GetPeakErrorHour(IEnumerable<LogEntry> logs);
}
