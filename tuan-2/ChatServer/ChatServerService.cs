using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using ChatShared;

namespace ChatServer;

public sealed class ChatServerService
{
    private readonly ConcurrentDictionary<string, ClientConnection> _clients = new();
    private readonly SemaphoreSlim _clientListUpdateLock = new(1, 1);
    private readonly CancellationTokenSource _stopSource = new();
    private TcpListener? _listener;

    public event Action<string>? LogReceived;
    public event Action<IReadOnlyList<string>>? ClientListChanged;

    public void Start(int port)
    {
        if (_listener is not null) throw new InvalidOperationException("Server đang chạy.");
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        WriteLog($"Server đang lắng nghe tại cổng {port}.");
        _ = AcceptClientsAsync(_stopSource.Token);
    }

    public async Task StopAsync()
    {
        _stopSource.Cancel();
        _listener?.Stop();
        foreach (ClientConnection client in _clients.Values) client.TcpClient.Close();
        _clients.Clear();
        await NotifyClientListChangedAsync();
        WriteLog("Server đã dừng.");
    }

    public async Task SendServerMessageAsync(string? target, string content)
    {
        ChatMessage message = new() { Type = MessageTypes.ServerMessage, From = "SERVER", To = target ?? string.Empty, Content = content };
        if (string.IsNullOrWhiteSpace(target)) { await BroadcastAsync(message); WriteLog($"Server gửi tới tất cả: {content}"); return; }
        if (await SendToAsync(target, message)) WriteLog($"Server gửi tới {target}: {content}");
        else WriteLog($"Không tìm thấy client {target}.");
    }

    private async Task AcceptClientsAsync(CancellationToken cancellationToken)
    {
        try { while (!cancellationToken.IsCancellationRequested && _listener is not null) _ = HandleClientAsync(await _listener.AcceptTcpClientAsync(cancellationToken), cancellationToken); }
        catch (OperationCanceledException) { }
        catch (ObjectDisposedException) { }
        catch (Exception ex) { WriteLog($"Lỗi nhận kết nối: {ex.Message}"); }
    }

    private async Task HandleClientAsync(TcpClient tcpClient, CancellationToken cancellationToken)
    {
        ClientConnection? connection = null;
        string remoteAddress = tcpClient.Client.RemoteEndPoint?.ToString() ?? "không rõ";
        try
        {
            NetworkStream stream = tcpClient.GetStream();
            StreamReader reader = new(stream, new UTF8Encoding(false));
            StreamWriter writer = new(stream, new UTF8Encoding(false));
            ChatMessage? login = await JsonLineProtocol.ReadAsync(reader, cancellationToken);
            if (login?.Type != MessageTypes.Login || string.IsNullOrWhiteSpace(login.From)) { tcpClient.Close(); return; }
            string userName = login.From.Trim();
            connection = new ClientConnection(userName, tcpClient, reader, writer);
            if (!_clients.TryAdd(userName, connection)) { await connection.SendAsync(new ChatMessage { Type = MessageTypes.LoginResult, Content = "Tên người dùng đã tồn tại." }, cancellationToken); return; }
            await connection.SendAsync(new ChatMessage { Type = MessageTypes.LoginResult, Content = "OK" }, cancellationToken);
            WriteLog($"{userName} đã kết nối từ {remoteAddress}.");
            await NotifyClientListChangedAsync();
            while (!cancellationToken.IsCancellationRequested)
            {
                ChatMessage? message = await JsonLineProtocol.ReadAsync(reader, cancellationToken);
                if (message is null) break;
                message.From = userName;
                await RouteMessageAsync(message, connection, cancellationToken);
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { WriteLog($"Mất kết nối với {connection?.UserName ?? remoteAddress}."); }
        catch (Exception ex) { WriteLog($"Lỗi client {connection?.UserName ?? remoteAddress}: {ex.Message}"); }
        finally
        {
            tcpClient.Close();
            if (connection is not null && _clients.TryRemove(connection.UserName, out _)) { WriteLog($"{connection.UserName} đã ngắt kết nối."); await NotifyClientListChangedAsync(); }
        }
    }

    private async Task RouteMessageAsync(ChatMessage message, ClientConnection sender, CancellationToken cancellationToken)
    {
        if (message.Type == MessageTypes.ServerMessage) { WriteLog($"{sender.UserName} gửi Server: {message.Content}"); return; }
        bool isRoutedMessage = message.Type is MessageTypes.PrivateMessage or MessageTypes.FileOffer or MessageTypes.FileAccept or MessageTypes.FileReject or MessageTypes.FileData or MessageTypes.FileEnd;
        if (!isRoutedMessage || string.IsNullOrWhiteSpace(message.To)) return;
        if (!await SendToAsync(message.To, message, cancellationToken))
        {
            await sender.SendAsync(new ChatMessage { Type = MessageTypes.Error, Content = $"Client {message.To} không còn online." }, cancellationToken);
            return;
        }
        if (message.Type == MessageTypes.PrivateMessage) WriteLog($"{sender.UserName} gửi tin riêng tới {message.To}.");
    }

    private async Task<bool> SendToAsync(string userName, ChatMessage message, CancellationToken cancellationToken = default)
    {
        if (!_clients.TryGetValue(userName, out ClientConnection? client)) return false;
        await client.SendAsync(message, cancellationToken);
        return true;
    }

    private Task BroadcastAsync(ChatMessage message) => Task.WhenAll(_clients.Values.Select(client => client.SendAsync(message)));

    private async Task NotifyClientListChangedAsync()
    {
        await _clientListUpdateLock.WaitAsync();
        try
        {
            string[] users = _clients.Keys.OrderBy(name => name).ToArray();
            ClientListChanged?.Invoke(users);
            await BroadcastAsync(new ChatMessage { Type = MessageTypes.OnlineList, Content = string.Join('|', users) });
        }
        finally { _clientListUpdateLock.Release(); }
    }

    private void WriteLog(string text) => LogReceived?.Invoke($"[{DateTime.Now:HH:mm:ss}] {text}");

    private sealed class ClientConnection(string userName, TcpClient tcpClient, StreamReader reader, StreamWriter writer)
    {
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        public string UserName { get; } = userName;
        public TcpClient TcpClient { get; } = tcpClient;
        public Task SendAsync(ChatMessage message, CancellationToken cancellationToken = default) => JsonLineProtocol.SendAsync(writer, _sendLock, message, cancellationToken);
    }
}
