using System.Net;
using System.Net.Sockets;

namespace LTM_TichHop;

public sealed class TcpCalculatorServerForm : Form
{
    private readonly NumericUpDown _portInput = new() { Minimum = 1024, Maximum = 65535, Value = 5000 };
    private readonly Button _startButton = new() { Text = "Khởi động", AutoSize = true };
    private readonly Button _stopButton = new() { Text = "Dừng", AutoSize = true, Enabled = false };
    private readonly RichTextBox _logBox = new() { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White };
    private TcpListener? _listener;
    private CancellationTokenSource? _stopSource;

    public TcpCalculatorServerForm()
    {
        Text = "Calculation Server";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(620, 400);
        FlowLayoutPanel bar = new() { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10) };
        bar.Controls.AddRange([new Label { Text = "Cổng:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, _portInput, _startButton, _stopButton]);
        Controls.Add(_logBox);
        Controls.Add(bar);
        _startButton.Click += (_, _) => StartServer();
        _stopButton.Click += (_, _) => StopServer();
        FormClosing += (_, _) => StopServer();
    }

    private void StartServer()
    {
        if (_listener is not null) return;
        _stopSource = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Any, (int)_portInput.Value);
        _listener.Start();
        AddLog($"Server chạy tại cổng {_portInput.Value}.");
        _startButton.Enabled = false;
        _stopButton.Enabled = true;
        _portInput.Enabled = false;
        _ = AcceptClientsAsync(_stopSource.Token);
    }

    private async Task AcceptClientsAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && _listener is not null)
            {
                TcpClient client = await _listener.AcceptTcpClientAsync(cancellationToken);
                _ = HandleClientAsync(client);
            }
        }
        catch (OperationCanceledException) { }
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        string address = client.Client.RemoteEndPoint?.ToString() ?? "không rõ";
        try
        {
            await using NetworkStream stream = client.GetStream();
            using StreamReader reader = new(stream);
            await using StreamWriter writer = new(stream) { AutoFlush = true };
            string? command;
            while ((command = await reader.ReadLineAsync()) is not null)
            {
                string result = TcpCalculator.ProcessCommand(command);
                await writer.WriteLineAsync(result);
                AddLog($"{address}: {command} = {result}");
            }
        }
        catch (IOException) { }
        finally { client.Close(); }
    }

    private void StopServer()
    {
        _stopSource?.Cancel();
        _listener?.Stop();
        _listener = null;
        _startButton.Enabled = true;
        _stopButton.Enabled = false;
        _portInput.Enabled = true;
        AddLog("Server đã dừng.");
    }

    private void AddLog(string text)
    {
        if (InvokeRequired) { BeginInvoke((Action)(() => AddLog(text))); return; }
        _logBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
    }
}
