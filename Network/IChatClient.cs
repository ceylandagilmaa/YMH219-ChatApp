using ChatApp.Models;

namespace ChatApp.Network;

/// <summary>
/// TCP Sohbet İstemcisi için soyut arayüz (Abstraction).
/// </summary>
public interface IChatClient
{
    bool IsConnected { get; }
    string Username { get; }
    IReadOnlyList<string> OnlineUsers { get; }

    Task ConnectAsync(string host, int port, string username);
    Task DisconnectAsync();
    Task SendMessageAsync(string content);
    Task SendPrivateMessageAsync(string targetUser, string content);

    event Action<ChatMessage>? OnMessageReceived;
    event Action<IReadOnlyList<string>>? OnUserListUpdated;
    event Action<bool>? OnConnectionStatusChanged;
    event Action<string>? OnStatusMessage;
}
