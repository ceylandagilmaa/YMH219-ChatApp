using System.Net;
using System.Net.Sockets;
using System.Text;
using ChatApp.Models;

namespace ChatApp.Network;

/// <summary>
/// Çoklu istemci (Multi-Client) destekli asenkron TCP Sohbet Sunucusu.
/// TcpListener, async/await ve NetworkStream mimarisini uygular.
/// </summary>
public class ChatServer : IChatServer
{
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private readonly List<ConnectedClient> _clients = new();
    private readonly object _lock = new();

    private bool _isRunning;
    private int _port;

    public bool IsRunning => _isRunning;
    public int Port => _port;
    public IReadOnlyList<ConnectedClient> ConnectedClients
    {
        get
        {
            lock (_lock) return _clients.ToList();
        }
    }

    public event Action<string>? OnServerLog;
    public event Action<ConnectedClient>? OnClientConnected;
    public event Action<string>? OnClientDisconnected;

    public async Task StartAsync(int port)
    {
        if (_isRunning) return;

        _port = port;
        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        _isRunning = true;

        Log($"[BAŞLADI] Sunucu başlatıldı. Port: {port}. İstemciler bekleniyor...");

        // Arka planda istemci kabul döngüsünü başlat (UI donmaz)
        _ = AcceptClientsAsync(_cts.Token);
    }

    public async Task StopAsync()
    {
        if (!_isRunning) return;

        _isRunning = false;
        _cts?.Cancel();

        // Tüm istemcilere sunucunun kapandığını bildir ve bağlantıları kapat
        var shutdownMsg = new ChatMessage(MessageType.System, "SUNUCU", "Sunucu kapatılıyor.");
        await BroadcastMessageAsync(shutdownMsg);

        lock (_lock)
        {
            foreach (var client in _clients)
            {
                try
                {
                    client.Writer.Dispose();
                    client.Reader.Dispose();
                    client.Client.Close();
                }
                catch { }
            }
            _clients.Clear();
        }

        try
        {
            _listener?.Stop();
        }
        catch { }

        Log("[DURDURULDU] Sunucu durduruldu.");
    }

    private async Task AcceptClientsAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested && _isRunning)
        {
            try
            {
                TcpClient tcpClient = await _listener!.AcceptTcpClientAsync(token);
                _ = HandleClientConnectionAsync(tcpClient, token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                if (_isRunning)
                {
                    Log($"[HATA] İstemci kabul hatası: {ex.Message}");
                }
                break;
            }
        }
    }

    private async Task HandleClientConnectionAsync(TcpClient tcpClient, CancellationToken token)
    {
        NetworkStream stream = tcpClient.GetStream();
        StreamReader reader = new StreamReader(stream, Encoding.UTF8);
        StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        ConnectedClient? connectedClient = null;

        try
        {
            // 1. İstemciden ilk olarak "Join" paketini bekle (Kullanıcı adı)
            string? firstLine = await reader.ReadLineAsync(token);
            if (string.IsNullOrWhiteSpace(firstLine)) return;

            ChatMessage? joinMsg = ChatMessage.FromJson(firstLine);
            if (joinMsg == null || string.IsNullOrWhiteSpace(joinMsg.Sender)) return;

            string username = joinMsg.Sender.Trim();

            // Aynı kullanıcı adı zaten var mı kontrol et
            lock (_lock)
            {
                if (_clients.Any(c => c.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                {
                    var errorMsg = new ChatMessage(MessageType.System, "SUNUCU", $"'{username}' kullanıcı adı zaten kullanımda.");
                    writer.WriteLine(errorMsg.ToJson());
                    tcpClient.Close();
                    return;
                }

                connectedClient = new ConnectedClient(tcpClient, writer, reader, username);
                _clients.Add(connectedClient);
            }

            Log($"[BAĞLANTI] '{username}' bağlandı ({connectedClient.RemoteEndPoint}). Aktif İstemci: {_clients.Count}");
            OnClientConnected?.Invoke(connectedClient);

            // Odaya katılım mesajını herkese duyur
            await BroadcastMessageAsync(new ChatMessage(MessageType.Join, username, $"{username} odaya katıldı."));

            // Güncel kullanıcı listesini tüm istemcilere gönder
            await BroadcastUserListAsync();

            // 2. Mesaj Dinleme Döngüsü
            while (!token.IsCancellationRequested && _isRunning)
            {
                string? line = await reader.ReadLineAsync(token);
                if (line == null) break; // İstemci bağlantıyı kesti

                ChatMessage? msg = ChatMessage.FromJson(line);
                if (msg == null) continue;

                if (msg.Type == MessageType.Private)
                {
                    // Özel mesaj
                    await SendPrivateMessageAsync(msg.Recipient, msg);
                }
                else
                {
                    // Genel sohbet mesajı (Broadcast)
                    await BroadcastMessageAsync(msg);
                }
            }
        }
        catch (Exception ex)
        {
            if (connectedClient != null && _isRunning)
            {
                Log($"[UYARI] '{connectedClient.Username}' bağlantısı koptu: {ex.Message}");
            }
        }
        finally
        {
            if (connectedClient != null)
            {
                lock (_lock)
                {
                    _clients.Remove(connectedClient);
                }

                Log($"[AYRILDI] '{connectedClient.Username}' ayrıldı. Kalan: {_clients.Count}");
                OnClientDisconnected?.Invoke(connectedClient.Username);

                // Ayrılma mesajını ve güncel listeyi diğerlerine duyur
                await BroadcastMessageAsync(new ChatMessage(MessageType.Leave, connectedClient.Username, $"{connectedClient.Username} odadan ayrıldı."));
                await BroadcastUserListAsync();

                try
                {
                    connectedClient.Writer.Dispose();
                    connectedClient.Reader.Dispose();
                    connectedClient.Client.Close();
                }
                catch { }
            }
        }
    }

    public async Task BroadcastMessageAsync(ChatMessage message, string? excludeUsername = null)
    {
        string json = message.ToJson();
        List<ConnectedClient> recipients;

        lock (_lock)
        {
            recipients = _clients.Where(c => excludeUsername == null || !c.Username.Equals(excludeUsername, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        foreach (var client in recipients)
        {
            try
            {
                await client.Writer.WriteLineAsync(json);
            }
            catch
            {
                // Gönderim hatası alan istemci dinleme döngüsünde temizlenecektir
            }
        }
    }

    public async Task SendPrivateMessageAsync(string targetUsername, ChatMessage message)
    {
        string json = message.ToJson();
        ConnectedClient? targetClient;
        ConnectedClient? senderClient;

        lock (_lock)
        {
            targetClient = _clients.FirstOrDefault(c => c.Username.Equals(targetUsername, StringComparison.OrdinalIgnoreCase));
            senderClient = _clients.FirstOrDefault(c => c.Username.Equals(message.Sender, StringComparison.OrdinalIgnoreCase));
        }

        if (targetClient != null)
        {
            try
            {
                // Hedefe gönder
                await targetClient.Writer.WriteLineAsync(json);
                // Gönderenin ekranına da teyit olarak gönder
                if (senderClient != null && senderClient != targetClient)
                {
                    await senderClient.Writer.WriteLineAsync(json);
                }
                Log($"[ÖZEL MESAJ] {message.Sender} -> {targetUsername}");
            }
            catch { }
        }
        else if (senderClient != null)
        {
            // Hedef bulunamadı uyarısı
            var notFound = new ChatMessage(MessageType.System, "SUNUCU", $"Kullanıcı '{targetUsername}' bulunamadı veya çevrimdışı.");
            await senderClient.Writer.WriteLineAsync(notFound.ToJson());
        }
    }

    private async Task BroadcastUserListAsync()
    {
        List<string> users;
        lock (_lock)
        {
            users = _clients.Select(c => c.Username).ToList();
        }

        var listMsg = new ChatMessage
        {
            Type = MessageType.UserList,
            Sender = "SUNUCU",
            Content = string.Join(",", users)
        };

        await BroadcastMessageAsync(listMsg);
    }

    private void Log(string message)
    {
        OnServerLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
    }
}
