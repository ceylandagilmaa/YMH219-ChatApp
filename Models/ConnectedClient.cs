using System.Net.Sockets;

namespace ChatApp.Models;

/// <summary>
/// Sunucuya bağlı olan tek bir istemciyi temsil eden model sınıfı.
/// </summary>
public class ConnectedClient
{
    public string Username { get; set; } = string.Empty;
    public TcpClient Client { get; set; }
    public StreamWriter Writer { get; set; }
    public StreamReader Reader { get; set; }
    public string RemoteEndPoint { get; set; }
    public DateTime ConnectedAt { get; set; }

    public ConnectedClient(TcpClient client, StreamWriter writer, StreamReader reader, string username = "")
    {
        Client = client;
        Writer = writer;
        Reader = reader;
        Username = username;
        RemoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Bilinmiyor";
        ConnectedAt = DateTime.Now;
    }
}
