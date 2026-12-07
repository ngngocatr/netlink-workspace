using System.Net.Sockets;
using System.Text;
using ChatShared;

namespace tuan_2;

public sealed class ChatClientService
{
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private readonly CancellationTokenSource _stopSource = new();
    private TcpClient? _tcpClient;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    public string UserName { get; private set; } = string.Empty;
    public event Action<ChatMessage>? MessageReceived;
    public event Action<IReadOnlyList<string>>? OnlineUsersChanged;
    public event Action<string>? StatusChanged;
    public event Action? Disconnected;

    public async Task ConnectAsync(string host, int port, string userName)
    {
        _tcpClient = new TcpClient();
        await _tcpClient.ConnectAsync(host, port);
        NetworkStream stream = _tcpClient.GetStream();
        _reader = new StreamReader(stream, new UTF8Encoding(false));
        _writer = new StreamWriter(stream, new UTF8Encoding(false));
        UserName = userName.Trim();
        await SendAsync(new ChatMessage { Type = MessageTypes.Login, From = UserName });
        ChatMessage? result = await JsonLineProtocol.ReadAsync(_reader);
        if (result?.Type != MessageTypes.LoginResult || result.Content != "OK") { Disconnect(); throw new InvalidOperationException(result?.Content ?? "Server không phản hồi đăng nhập."); }
        StatusChanged?.Invoke("Đã kết nối Server.");
        _ = ReceiveMessagesAsync(_stopSource.Token);
    }

    public Task SendChatAsync(string target, string content) => SendAsync(new ChatMessage { Type = target == "SERVER" ? MessageTypes.ServerMessage : MessageTypes.PrivateMessage, From = UserName, To = target, Content = content });

    public void Disconnect()
    {
        _stopSource.Cancel();
        _tcpClient?.Close();
    }

    private async Task ReceiveMessagesAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && _reader is not null)
            {
                ChatMessage? message = await JsonLineProtocol.ReadAsync(_reader, cancellationToken);
                if (message is null) break;
                if (message.Type == MessageTypes.OnlineList) OnlineUsersChanged?.Invoke(message.Content.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
                else MessageReceived?.Invoke(message);
            }
        }
        catch (IOException) { StatusChanged?.Invoke("Mất kết nối với Server."); }
        catch (OperationCanceledException) { }
        finally { Disconnect(); Disconnected?.Invoke(); }
    }

    private Task SendAsync(ChatMessage message, CancellationToken cancellationToken = default)
    {
        if (_writer is null) throw new InvalidOperationException("Chưa kết nối Server.");
        return JsonLineProtocol.SendAsync(_writer, _sendLock, message, cancellationToken);
    }
}
