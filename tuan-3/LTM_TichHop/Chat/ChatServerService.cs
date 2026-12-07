using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using ChatShared;

namespace ChatServer;

public sealed class ChatServerService
{
    private readonly ConcurrentDictionary<string, Client> _clients = new();
    private TcpListener? _listener;
    private readonly CancellationTokenSource _stop = new();
    public event Action<string>? LogReceived;
    public event Action<IReadOnlyList<string>>? ClientListChanged;
    public void Start(int port) { if (_listener is not null) throw new InvalidOperationException("Server đang chạy."); _listener = new TcpListener(IPAddress.Any, port); _listener.Start(); _ = AcceptAsync(); Log($"Server đang lắng nghe tại cổng {port}."); }
    public async Task StopAsync() { _stop.Cancel(); _listener?.Stop(); foreach (Client client in _clients.Values) client.Socket.Close(); _clients.Clear(); await UpdateUsersAsync(); }
    public async Task SendServerMessageAsync(string? target, string content) { ChatMessage message = new() { Type = MessageTypes.ServerMessage, From = "SERVER", To = target ?? "", Content = content }; if (string.IsNullOrWhiteSpace(target)) { await Task.WhenAll(_clients.Values.Select(client => client.SendAsync(message))); } else if (_clients.TryGetValue(target, out Client? client)) await client.SendAsync(message); }
    private async Task AcceptAsync() { try { while (!_stop.IsCancellationRequested && _listener is not null) _ = HandleAsync(await _listener.AcceptTcpClientAsync(_stop.Token)); } catch (OperationCanceledException) { } }
    private async Task HandleAsync(TcpClient socket)
    {
        Client? client = null;
        try { NetworkStream stream = socket.GetStream(); StreamReader reader = new(stream, new UTF8Encoding(false)); StreamWriter writer = new(stream, new UTF8Encoding(false)); ChatMessage? login = await JsonLineProtocol.ReadAsync(reader, _stop.Token); if (login?.Type != MessageTypes.Login || string.IsNullOrWhiteSpace(login.From)) return; client = new Client(login.From.Trim(), socket, writer); if (!_clients.TryAdd(client.Name, client)) { await client.SendAsync(new ChatMessage { Type = MessageTypes.LoginResult, Content = "Tên người dùng đã tồn tại." }); return; } await client.SendAsync(new ChatMessage { Type = MessageTypes.LoginResult, Content = "OK" }); await UpdateUsersAsync(); while (!_stop.IsCancellationRequested) { ChatMessage? message = await JsonLineProtocol.ReadAsync(reader, _stop.Token); if (message is null) break; message.From = client.Name; if (message.Type == MessageTypes.ServerMessage) { Log($"{client.Name}: {message.Content}"); continue; } if (_clients.TryGetValue(message.To, out Client? target)) await target.SendAsync(message); } } catch (IOException) { } finally { socket.Close(); if (client is not null) { _clients.TryRemove(client.Name, out _); await UpdateUsersAsync(); } }
    }
    private async Task UpdateUsersAsync() { string[] users = _clients.Keys.OrderBy(x => x).ToArray(); ClientListChanged?.Invoke(users); await Task.WhenAll(_clients.Values.Select(client => client.SendAsync(new ChatMessage { Type = MessageTypes.OnlineList, Content = string.Join('|', users) }))); }
    private void Log(string text) => LogReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] {text}");
    private sealed class Client(string name, TcpClient socket, StreamWriter writer) { private readonly SemaphoreSlim _lock = new(1, 1); public string Name { get; } = name; public TcpClient Socket { get; } = socket; public Task SendAsync(ChatMessage message) => JsonLineProtocol.SendAsync(writer, _lock, message); }
}
