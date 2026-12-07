namespace ChatServer;

public sealed class ServerForm : Form
{
    private readonly NumericUpDown _port = new() { Minimum = 1024, Maximum = 65535, Value = 1308 };
    private readonly Button _start = new() { Text = "Khởi động", AutoSize = true };
    private readonly Button _stop = new() { Text = "Dừng", AutoSize = true, Enabled = false };
    private readonly RichTextBox _log = new() { Dock = DockStyle.Fill, ReadOnly = true };
    private ChatServerService? _server;
    public ServerForm() { Text = "Chat Server"; ClientSize = new Size(700, 450); FlowLayoutPanel bar = new() { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10) }; bar.Controls.AddRange([new Label { Text = "Cổng:", AutoSize = true }, _port, _start, _stop]); Controls.Add(_log); Controls.Add(bar); _start.Click += (_, _) => Start(); _stop.Click += async (_, _) => await StopAsync(); FormClosing += async (_, _) => await StopAsync(); }
    private void Start() { _server = new ChatServerService(); _server.LogReceived += text => { if (InvokeRequired) BeginInvoke(() => _log.AppendText(text + Environment.NewLine)); else _log.AppendText(text + Environment.NewLine); }; _server.Start((int)_port.Value); _start.Enabled = false; _stop.Enabled = true; }
    private async Task StopAsync() { if (_server is not null) await _server.StopAsync(); _server = null; _start.Enabled = true; _stop.Enabled = false; }
}
