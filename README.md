
# 🚀 Kurumsal Log Analiz Aracı (Enterprise Log Analyzer)

Yüksek performanslı, modüler ve tamamen profesyonel mimari ile geliştirilmiş bir **Komut Satırı (CLI)** aracıdır. Büyük sunucu log dosyalarını saniyeler içinde analiz eder, filtreler ve HTML formatında raporlar üretir.

Bu proje **.NET 9**, **Clean Architecture (Temiz Mimari)** ve **SOLID Prensipleri** kullanılarak tasarlanmıştır.

![Log Analyzer Banner](https://img.shields.io/badge/Durum-Kararl%C4%B1-green) ![Lisans](https://img.shields.io/badge/Lisans-MIT-blue) ![.NET](https://img.shields.io/badge/.NET-9.0-purple)

## 🌟 Temel Özellikler

- **⚡ Yüksek Performans:** GB'larca büyüklükteki log dosyalarını RAM'i yormadan (Streaming Yöntemi ile) satır satır işler.
- **📊 Kurumsal Raporlama:** Analiz sonuçlarını otomatik olarak görsel grafikler içeren profesyonel bir **HTML Raporu** haline getirir.
- **🔍 Gelişmiş Filtreleme:** Hataları, uyarıları veya özel kelimeleri anında bulur.
- **📈 İstatistik Analizi:** En çok hatanın olduğu saati ("Peak Error Hour") otomatik tespit eder.
- **🏗️ Temiz Mimari:** Kod yapısı katmanlara ayrılmıştır (Domain, Application, Infrastructure, CLI), böylece geliştirmesi ve bakımı kolaydır.
- **🖥️ Modern Arayüz:** Terminalde renkli ve etkileşimli menüler (Spectre.Console) sunar.

## 🏗️ Mimari Yapısı

Proje, **Soğan Mimarisi (Onion Architecture)** prensiplerine sadık kalınarak geliştirilmiştir:

1.  **Domain Katmanı:** Temel varlıklar (`LogEntry`, `LogLevel`) - Hiçbir yere bağımlılığı yoktur.
2.  **Application Katmanı:** İş mantığı ve soyutlamalar (`ILogParser`, `IReportExporter`).
3.  **Infrastructure Katmanı:** Uygulama detayları (Dosya okuma, HTML oluşturma).
4.  **CLI Katmanı:** Kullanıcı ile etkileşime geçen sunum katmanı.

## 🚀 Nasıl Kullanılır?

### Gereksinimler
- Bilgisayarınızda .NET 8.0 veya .NET 9.0 SDK yüklü olmalıdır.

### Programı Çalıştırma
```bash
cd LogAnalyzer
dotnet run
```

### Canlı Test (Simülasyon)
Programı canlı verilerle test etmek için geliştirdiğimiz **LogGenerator (Simülatör)** aracını kullanabilirsiniz. Bu araç, sanki çalışan bir sunucu varmış gibi sürekli log üretir.

```bash
cd LogGenerator
dotnet run
```
Bu komut `live_test.log` adlı bir dosya oluşturur ve anlık log yazar. Log Analyzer ile bu dosyayı okuyarak canlı takip yapabilirsiniz.

## 🛠️ Kullanılan Teknolojiler

- **C# .NET 9**
- **Spectre.Console** (Terminal Arayüzü İçin)
- **Dependency Injection (DI)** (Bağımlılık Yönetimi)
- **Bootstrap 5** (HTML Rapor Tasarımı İçin)

---
*Bu proje, kurumsal seviyede log analizi ihtiyaçlarını karşılamak üzere geliştirilmiştir.*
