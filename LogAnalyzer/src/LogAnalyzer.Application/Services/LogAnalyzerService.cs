
using System;
using System.Collections.Generic;
using System.Linq;
using LogAnalyzer.Application.Common.Interfaces;
using LogAnalyzer.Domain.Entities;

namespace LogAnalyzer.Application.Services;

public class LogAnalyzerService : ILogAnalyzerService
{
    // Dinamik filtre: Kullanıcı ne isterse onu süzer
    public IEnumerable<LogEntry> FilterLogs(IEnumerable<LogEntry> logs, Func<LogEntry, bool> predicate)
    {
        return logs.Where(predicate);
    }

    // Keyword arama: Hız için StringComparison kullanıyoruz
    public IEnumerable<LogEntry> SearchLogs(IEnumerable<LogEntry> logs, string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return logs;
        
        return logs.Where(x => 
            x.Message.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            x.Source?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true);
    }

    // İstatistik: Hataları kategorilere göre sayma
    public Dictionary<LogLevel, int> CountByLevel(IEnumerable<LogEntry> logs)
    {
        return logs
            .GroupBy(x => x.Level)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    // Zirve analizi: Hataların en yoğun olduğu saati bulma
    public DateTime? GetPeakErrorHour(IEnumerable<LogEntry> logs)
    {
        var errorLogs = logs.Where(x => x.Level >= LogLevel.Error).ToList();
        
        if (!errorLogs.Any()) return null;

        var peakHour = errorLogs
            .GroupBy(x => new DateTime(x.Timestamp.Year, x.Timestamp.Month, x.Timestamp.Day, x.Timestamp.Hour, 0, 0))
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        return peakHour?.Key;
    }
}
