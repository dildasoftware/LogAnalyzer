
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using LogAnalyzer.Application.Common.Interfaces;
using LogAnalyzer.Infrastructure.Readers;
using LogAnalyzer.Infrastructure.Parsers;
using LogAnalyzer.Domain.Entities;
using System.Collections.Generic;
using System.Linq;

namespace LogAnalyzer.CLI;

class Program
{
    static async Task Main(string[] args)
    {
        // 1. Dependency Injection Kurulumu
        var services = new ServiceCollection();
        ConfigureServices(services);
        var provider = services.BuildServiceProvider();

        // 2. Servisleri Çekme
        var reader = provider.GetRequiredService<ILogReader>();
        var parser = provider.GetRequiredService<ILogParser>();
        var analyzer = provider.GetRequiredService<ILogAnalyzerService>();
        var exporter = provider.GetRequiredService<IReportExporter>(); // Yeni servisimiz!

        // 3. Dosya Seçimi
        AnsiConsole.Write(new FigletText("Log Analyzer").Color(Color.Cyan1));
        AnsiConsole.MarkupLine("[bold yellow]Enterprise Log Analysis Tool v2.0[/]");
        AnsiConsole.WriteLine();

        var filePath = AnsiConsole.Prompt(
            new TextPrompt<string>("Analiz edilecek log dosyasının [green]yolunu[/] girin:")
                .DefaultValue("sample.log")
                .Validate(path => 
                    File.Exists(path) 
                        ? ValidationResult.Success() 
                        : ValidationResult.Error("[red]Dosya bulunamadı![/]")));

        // 4. Logları Belleğe Yükleme (Küçük dosyalar için) veya Stream (Büyük dosyalar için)
        // Şimdilik demo için tüm logları okuyup listeye atıyoruz.
        // İLERİ SEVİYE NOT: Gerçekten devasa dosyalarda bunu parça parça stream yaparız.
        var allLogs = new List<LogEntry>();

        await AnsiConsole.Status().StartAsync("Loglar yükleniyor...", async ctx =>
        {
            // Simule edilmiş bir bekleme (Task.Run ile CPU işini arka plana atalım)
            await Task.Run(() => 
            {
                foreach (var line in reader.ReadLogs(filePath))
                {
                    if (parser.TryParse(line, out var entry))
                    {
                        allLogs.Add(entry!);
                    }
                }
            });
        });

        AnsiConsole.MarkupLine($"[green]Başarıyla {allLogs.Count} log satırı yüklendi![/]");

        // 5. ANA MENÜ DÖNGÜSÜ
        while (true)
        {
            AnsiConsole.WriteLine();
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Ne yapmak istersiniz?")
                    .PageSize(10)
                    .AddChoices(new[] {
                        "1) Tüm Logları Listele",
                        "2) Sadece Hataları (ERROR) Listele",
                        "3) Kelime İle Ara (Google Search)",
                        "4) İstatistik Raporu",
                        "5) HTML Rapor Al (Export)",
                        "6) Çıkış"
                    }));

            if (choice == "6) Çıkış") break;

            switch (choice)
            {
                case "1) Tüm Logları Listele":
                    ShowLogsTable(allLogs, "TÜM LOGLAR");
                    break;
                
                case "2) Sadece Hataları (ERROR) Listele":
                    var errors = analyzer.FilterLogs(allLogs, x => x.Level >= LogLevel.Error);
                    ShowLogsTable(errors, "KRİTİK HATALAR");
                    break;

                case "3) Kelime İle Ara (Google Search)":
                    var keyword = AnsiConsole.Ask<string>("Aranacak kelimeyi girin:");
                    var results = analyzer.SearchLogs(allLogs, keyword);
                    ShowLogsTable(results, $"ARAMA SONUÇLARI: '{keyword}'");
                    break;

                case "4) İstatistik Raporu":
                    ShowStatistics(analyzer, allLogs);
                    break;

                case "5) HTML Rapor Al (Export)":
                    var reportPath = "LogReport.html";
                    await AnsiConsole.Status().StartAsync("Rapor hazırlanıyor...", async ctx => 
                    {
                        await Task.Run(() => exporter.Export(allLogs, reportPath));
                        await Task.Delay(500); // Görsel şov
                    });
                    AnsiConsole.MarkupLine($"[green]✅ Rapor başarıyla oluşturuldu:[/] [link]{Path.GetFullPath(reportPath)}[/]");
                    
                    // Windows'ta dosyayı otomatik açmak için (Process.Start)
                    try 
                    { 
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = reportPath, UseShellExecute = true }); 
                    } 
                    catch { /* Linux/Mac'te hata verirse yoksay */ }
                    break;
            }
        }
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<ILogReader, FileLogReader>();
        services.AddSingleton<ILogParser, SimpleLogParser>();
        
        // Yeni servisimizin kaydı (LogAnalyzer.Application.Services namespace'i gerekiyor)
        services.AddSingleton<ILogAnalyzerService, LogAnalyzer.Application.Services.LogAnalyzerService>();
        
        // Exporter kaydı
        services.AddSingleton<IReportExporter, LogAnalyzer.Infrastructure.Exporters.HtmlReportExporter>();
    }

    // Tablo Gösterme Metodu (DRY Prensibi - Don't Repeat Yourself)
    private static void ShowLogsTable(IEnumerable<LogEntry> logs, string title)
    {
        var table = new Table();
        table.Title($"[bold yellow]{title}[/]");
        table.Border(TableBorder.Rounded);
        table.AddColumn("Zaman");
        table.AddColumn("Seviye");
        table.AddColumn("Mesaj");

        int count = 0;
        foreach (var entry in logs.Take(20)) // Sadece ilk 20 logu göster (ekran dolmasın)
        {
            string color = entry.Level switch
            {
                LogLevel.Error => "red",
                LogLevel.Critical => "bold red",
                LogLevel.Warning => "yellow",
                _ => "green"
            };

            table.AddRow(
                entry.Timestamp.ToString("HH:mm:ss"),
                $"[{color}]{entry.Level}[/]",
                entry.Message);
            count++;
        }

        AnsiConsole.Write(table);
        if (logs.Count() > 20)
        {
            AnsiConsole.MarkupLine($"[grey]...ve {logs.Count() - 20} satır daha var.[/]");
        }
    }

    // İstatistik Gösterme Metodu
    private static void ShowStatistics(ILogAnalyzerService analyzer, IEnumerable<LogEntry> logs)
    {
        var stats = analyzer.CountByLevel(logs);
        var peakHour = analyzer.GetPeakErrorHour(logs);

        // Bar Chart (Grafik)
        var chart = new BarChart()
            .Width(60)
            .Label("[green bold]Log Dağılımı[/]")
            .CenterLabel();

        foreach (var stat in stats)
        {
            // Renkleri manuel seçiyoruz (Color.Parse yerine)
            var barColor = stat.Key >= LogLevel.Error ? Color.Red : Color.Blue;
            chart.AddItem(stat.Key.ToString(), stat.Value, barColor);
        }

        AnsiConsole.WriteLine();
        AnsiConsole.Write(chart);
        AnsiConsole.WriteLine();

        if (peakHour.HasValue)
        {
            AnsiConsole.MarkupLine($"[bold red]⚠️ En Yoğun Hata Saati:[/] {peakHour.Value:yyyy-MM-dd HH:00}");
        }
        else
        {
            AnsiConsole.MarkupLine("[green]✅ Hiç kritik hata bulunamadı.[/]");
        }
    }
}
