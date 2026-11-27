using System.Net.Sockets;
using System.Text;
using ChatApp.Models;

namespace ChatApp.Network;

/// <summary>
/// Sunucuya bağlanan ve mesaj alışverişi yapan asenkron TCP Sohbet İstemcisi.
/// TcpClient ve asenkron akış (async/await) mimarisini uygular.
/// </summary>
public class ChatClient : IChatClient
{
    private TcpClient? _tcpClient;
    private NetworkStream? _stream;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private CancellationTokenSource? _cts;

    private bool _isConnected;
    private string _username = string.Empty;
    private readonly List<string> _onlineUsers = new();

    public bool IsConnected => _isConnected;
    public string Username => _username;
    public IReadOnlyList<string> OnlineUsers => _onlineUsers.AsReadOnly();

    public event Action<ChatMessage>? OnMessageReceived;
    public event Action<IReadOnlyList<string>>? OnUserListUpdated;
    public event Action<bool>? OnConnectionStatusChanged;
    public event Action<string>? OnStatusMessage;

    public async Task ConnectAsync(string host, int port, string username)
    {
        if (_isConnected) return;

        _username = username.Trim();
        _cts = new CancellationTokenSource();

        try
        {
            _tcpClient = new TcpClient();
            await _tcpClient.ConnectAsync(host, port);

            _stream = _tcpClient.GetStream();
            _reader = new StreamReader(_stream, Encoding.UTF8);
            _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };

            // Sunucuya kullanıcı adımızı gönder (Join paketi)
            var joinMsg = new ChatMessage(MessageType.Join, _username, $"{_username} bağlandı.");
            await _writer.WriteLineAsync(joinMsg.ToJson());

            _isConnected = true;
            OnConnectionStatusChanged?.Invoke(true);
            OnStatusMessage?.Invoke($"Sunucuya başarıyla bağlanıldı ({host}:{port}).");

            // Arka planda gelen mesajları dinleme döngüsünü başlat
            _ = ReceiveLoopAsync(_cts.Token);
        }
        catch (Exception ex)
        {
            await CleanupAsync();
            OnStatusMessage?.Invoke($"Bağlantı hatası: {ex.Message}");
            throw;
        }
    }

    public async Task DisconnectAsync()
    {
        if (!_isConnected) return;

        try
        {
            if (_writer != null)
            {
                var leaveMsg = new ChatMessage(MessageType.Leave, _username, $"{_username} ayrılıyor.");
                await _writer.WriteLineAsync(leaveMsg.ToJson());
            }
        }
        catch { }

        await CleanupAsync();
        OnStatusMessage?.Invoke("Sunucu bağlantısı kesildi.");
    }

    public async Task SendMessageAsync(string content)
    {
        if (!_isConnected || _writer == null)
        {
            throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
        }

        var msg = new ChatMessage(MessageType.Chat, _username, content);
        await _writer.WriteLineAsync(msg.ToJson());
    }

    public async Task SendPrivateMessageAsync(string targetUser, string content)
    {
        if (!_isConnected || _writer == null)
        {
            throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
        }

        var msg = new ChatMessage(MessageType.Private, _username, content, targetUser);
        await _writer.WriteLineAsync(msg.ToJson());
    }

    private async Task ReceiveLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested && _isConnected && _reader != null)
            {
                string? line = await _reader.ReadLineAsync(token);
                if (line == null) break; // Sunucu kapandı

                ChatMessage? msg = ChatMessage.FromJson(line);
                if (msg == null) continue;

                if (msg.Type == MessageType.UserList)
                {
                    // Çevrimiçi kullanıcılar listesi güncellendi
                    _onlineUsers.Clear();
                    if (!string.IsNullOrEmpty(msg.Content))
                    {
                        var users = msg.Content.Split(',', StringSplitOptions.RemoveEmptyEntries);
                        _onlineUsers.AddRange(users);
                    }
                    OnUserListUpdated?.Invoke(_onlineUsers.AsReadOnly());
                }
                else
                {
                    // Normal sohbet veya sistem mesajı
                    OnMessageReceived?.Invoke(msg);
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            if (_isConnected)
            {
                OnStatusMessage?.Invoke($"Sunucu ile bağlantı koptu: {ex.Message}");
            }
        }
        finally
        {
            await CleanupAsync();
        }
    }

    private async Task CleanupAsync()
    {
        if (!_isConnected && _tcpClient == null) return;

        _isConnected = false;
        _cts?.Cancel();

        try { _writer?.Dispose(); } catch { }
        try { _reader?.Dispose(); } catch { }
        try { _stream?.Dispose(); } catch { }
        try { _tcpClient?.Close(); } catch { }

        _writer = null;
        _reader = null;
        _stream = null;
        _tcpClient = null;

        _onlineUsers.Clear();
        OnUserListUpdated?.Invoke(_onlineUsers.AsReadOnly());
        OnConnectionStatusChanged?.Invoke(false);
    }
}
