using ChatApp.Models;

namespace ChatApp.Network;

/// <summary>
/// TCP Sohbet Sunucusu için soyut arayüz (Abstraction).
/// </summary>
public interface IChatServer
{
    bool IsRunning { get; }
    int Port { get; }
    IReadOnlyList<ConnectedClient> ConnectedClients { get; }

    Task StartAsync(int port);
    Task StopAsync();
    Task BroadcastMessageAsync(ChatMessage message, string? excludeUsername = null);
    Task SendPrivateMessageAsync(string targetUsername, ChatMessage message);

    event Action<string>? OnServerLog;
    event Action<ConnectedClient>? OnClientConnected;
    event Action<string>? OnClientDisconnected;
}
