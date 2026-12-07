using System.Net.Sockets;
using System.Text;
using ChatShared;

namespace tuan_2;

public sealed class ChatClientService
{
    private readonly SemaphoreSlim _lock = new(1, 1); private readonly CancellationTokenSource _stop = new(); private TcpClient? _socket; private StreamReader? _reader; private StreamWriter? _writer;
    public string UserName { get; private set; } = ""; public event Action<ChatMessage>? MessageReceived; public event Action<IReadOnlyList<string>>? OnlineUsersChanged;
    public async Task ConnectAsync(string host, int port, string name) { _socket = new TcpClient(); await _socket.ConnectAsync(host, port); NetworkStream stream = _socket.GetStream(); _reader = new StreamReader(stream, new UTF8Encoding(false)); _writer = new StreamWriter(stream, new UTF8Encoding(false)); UserName = name; await SendAsync(new ChatMessage { Type = MessageTypes.Login, From = name }); ChatMessage? result = await JsonLineProtocol.ReadAsync(_reader); if (result?.Content != "OK") throw new InvalidOperationException(result?.Content ?? "Không thể đăng nhập."); _ = ReceiveAsync(); }
    public Task SendChatAsync(string to, string content) => SendAsync(new ChatMessage { Type = to == "SERVER" ? MessageTypes.ServerMessage : MessageTypes.PrivateMessage, To = to, Content = content });
    private async Task ReceiveAsync() { try { while (!_stop.IsCancellationRequested && _reader is not null) { ChatMessage? message = await JsonLineProtocol.ReadAsync(_reader, _stop.Token); if (message is null) break; if (message.Type == MessageTypes.OnlineList) OnlineUsersChanged?.Invoke(message.Content.Split('|', StringSplitOptions.RemoveEmptyEntries)); else MessageReceived?.Invoke(message); } } catch (OperationCanceledException) { } }
    private Task SendAsync(ChatMessage message) { if (_writer is null) throw new InvalidOperationException("Chưa kết nối."); return JsonLineProtocol.SendAsync(_writer, _lock, message); }
    public void Disconnect() { _stop.Cancel(); _socket?.Close(); }
}
