
using System;
using System.IO;
using System.Threading;

namespace LogGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Log dosyası Log Analyzer ana klasöründe olsun
            // Path: C:\Users\hp\Log Analyzer\live_test.log
            string logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "live_test.log");
            
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== 🏭 LOG GENERATOR SIMÜLASYONU BAŞLADI 🏭 ===");
            Console.WriteLine($"Hedef Dosya: {Path.GetFullPath(logFilePath)}");
            Console.WriteLine("Her saniye sahte log üretiliyor...");
            Console.WriteLine("Durdurmak için: CTRL+C veya pencereyi kapatın.");
            Console.WriteLine("---------------------------------------------");

            // Simule edilecek modüller ve hata seviyeleri
            string[] modules = { "AuthService", "PaymentAPI", "Database", "NotificationSystem", "UserModule" };
            // Bizim LogParser [Tarih] [Seviye] Mesaj bekliyor.
            // Seviyeler: INFO, WARNING, ERROR, CRITICAL, DEBUG
            string[] levels = { "INFO", "WARNING", "ERROR", "CRITICAL", "DEBUG" };
            string[] messages = { 
                "Kullanıcı giriş yaptı.", 
                "Veritabanı bağlantısı koptu (Timeout).", 
                "Ödeme başarısız: Bakiye yetersiz.", 
                "Önbellek temizlendi.", 
                "E-posta kuyruğa eklendi.", 
                "NullReferenceException yakalandı!", 
                "API isteği çok uzun sürdü (2500ms).", 
                "Sistem bakım moduna girdi."
            };

            var rand = new Random();

            while (true)
            {
                string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string level = levels[rand.Next(levels.Length)]; // Rastgele seviye seç
                string module = modules[rand.Next(modules.Length)]; // Rastgele modül seç
                string message = messages[rand.Next(messages.Length)]; // Rastgele mesaj seç

                // Format: [Tarih] [LEVEL] Mesaj
                // Örnek: [2026-02-13 14:00:00] [ERROR] [Database] Veritabanı bağlantısı koptu.
                string logLine = $"[{time}] [{level}] [{module}] {message}";

                try
                {
                    // Dosyaya ekleme yap (Paylaşımlı modda açarak çakışmayı önle)
                    using (FileStream fs = new FileStream(logFilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
                    using (StreamWriter sw = new StreamWriter(fs))
                    {
                        sw.WriteLine(logLine);
                    }
                    
                    // Ekranda da görelim (Renkli)
                    Console.ForegroundColor = level == "ERROR" || level == "CRITICAL" ? ConsoleColor.Red : 
                                              level == "WARNING" ? ConsoleColor.Yellow : ConsoleColor.Green;
                    Console.WriteLine("Yazıldı: " + logLine);
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"HATA: Dosyaya yazılamadı! {ex.Message}");
                }

                // Rastgele bekle (0.5 saniye ile 1.5 saniye arası)
                int delay = rand.Next(500, 1500);
                Thread.Sleep(delay);
            }
        }
    }
}
