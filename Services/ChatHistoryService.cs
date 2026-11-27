using System.Text;
using ChatApp.Models;

namespace ChatApp.Services;

/// <summary>
/// Sohbet geçmişini .txt dosyasına kaydeden servis sınıfı (Föydeki isteğe bağlı geliştirme).
/// </summary>
public class ChatHistoryService
{
    public void ExportHistory(string filePath, IEnumerable<ChatMessage> messages, string currentUsername)
    {
        using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
        using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
        {
            writer.WriteLine("================================================================================");
            writer.WriteLine("                     YMH219 - CHAT UYGULAMASI SOHBET GEÇMİŞİ                    ");
            writer.WriteLine("================================================================================");
            writer.WriteLine($"Dışa Aktaran Kullanıcı: {currentUsername}");
            writer.WriteLine($"Kayıt Tarihi          : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine($"Toplam Mesaj Sayısı   : {messages.Count()}");
            writer.WriteLine("================================================================================");
            writer.WriteLine();

            foreach (var msg in messages)
            {
                writer.WriteLine(msg.ToDisplayString());
            }

            writer.WriteLine();
            writer.WriteLine("================================================================================");
            writer.WriteLine("                           SOHBET GEÇMİŞİ SONU                                  ");
            writer.WriteLine("================================================================================");
        }
    }
}
