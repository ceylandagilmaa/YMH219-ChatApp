using System.Text.Json;

namespace ChatApp.Models;

/// <summary>
/// Ağ üzerinden (TCP/IP) taşınan mesaj nesnesi.
/// Kapsülleme (Encapsulation) ve Serileştirme (Serialization) ilkelerini uygular.
/// </summary>
public class ChatMessage
{
    public MessageType Type { get; set; } = MessageType.Chat;
    public string Sender { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty; // Boş ise herkese (Broadcast)
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public ChatMessage()
    {
        Timestamp = DateTime.Now;
    }

    public ChatMessage(MessageType type, string sender, string content, string recipient = "")
    {
        Type = type;
        Sender = sender;
        Content = content;
        Recipient = recipient;
        Timestamp = DateTime.Now;
    }

    /// <summary>
    /// Nesneyi ağ hattında tek satır olarak iletmek üzere JSON metnine dönüştürür.
    /// </summary>
    public string ToJson()
    {
        return JsonSerializer.Serialize(this);
    }

    /// <summary>
    /// Ağdan gelen JSON satırını ChatMessage nesnesine dönüştürür.
    /// </summary>
    public static ChatMessage? FromJson(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<ChatMessage>(json);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Arayüzde ve log dosyasında gösterilmek üzere biçimlendirilmiş metin üretir.
    /// </summary>
    public string ToDisplayString()
    {
        string time = Timestamp.ToString("HH:mm:ss");
        return Type switch
        {
            MessageType.Join => $"[{time}] [SİSTEM] » '{Sender}' odaya katıldı.",
            MessageType.Leave => $"[{time}] [SİSTEM] « '{Sender}' odadan ayrıldı.",
            MessageType.Private => $"[{time}] [ÖZEL: {Sender} -> {Recipient}]: {Content}",
            MessageType.System => $"[{time}] [BİLGİ]: {Content}",
            _ => $"[{time}] [{Sender}]: {Content}"
        };
    }
}
