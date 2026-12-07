namespace ChatServer;

public sealed class ServerForm : Form
{
    private readonly NumericUpDown _portInput = new() { Minimum = 1024, Maximum = 65535, Value = 1308, Width = 100 };
    private readonly Button _startButton = new() { Text = "Khởi động", AutoSize = true };
    private readonly Button _stopButton = new() { Text = "Dừng", AutoSize = true, Enabled = false };
    private readonly ListBox _clientsList = new() { Dock = DockStyle.Fill };
    private readonly RichTextBox _logBox = new() { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White };
    private readonly TextBox _messageInput = new() { Dock = DockStyle.Fill, PlaceholderText = "Nhập thông báo từ Server..." };
    private readonly Button _sendButton = new() { Text = "Gửi", AutoSize = true, Enabled = false };
    private ChatServerService? _server;

    public ServerForm()
    {
        Text = "Chat Server";
        MinimumSize = new Size(850, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BuildInterface();
        _startButton.Click += StartButton_Click;
        _stopButton.Click += StopButton_Click;
        _sendButton.Click += SendButton_Click;
        FormClosing += ServerForm_FormClosing;
    }

    private void BuildInterface()
    {
        FlowLayoutPanel topBar = new() { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10), WrapContents = false };
        topBar.Controls.Add(new Label { Text = "Cổng:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
        topBar.Controls.Add(_portInput); topBar.Controls.Add(_startButton); topBar.Controls.Add(_stopButton);
        SplitContainer body = new() { Dock = DockStyle.Fill, SplitterDistance = 210 };
        GroupBox clientsGroup = new() { Text = "Client đang online", Dock = DockStyle.Fill, Padding = new Padding(8) };
        clientsGroup.Controls.Add(_clientsList);
        GroupBox logGroup = new() { Text = "Nhật ký Server", Dock = DockStyle.Fill, Padding = new Padding(8) };
        logGroup.Controls.Add(_logBox); body.Panel1.Controls.Add(clientsGroup); body.Panel2.Controls.Add(logGroup);
        TableLayoutPanel sendBar = new() { Dock = DockStyle.Bottom, Height = 55, Padding = new Padding(10), ColumnCount = 2 };
        sendBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); sendBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        sendBar.Controls.Add(_messageInput, 0, 0); sendBar.Controls.Add(_sendButton, 1, 0);
        Controls.Add(body); Controls.Add(sendBar); Controls.Add(topBar);
    }

    private void StartButton_Click(object? sender, EventArgs e)
    {
        try
        {
            _server = new ChatServerService(); _server.LogReceived += AddLog; _server.ClientListChanged += UpdateClientList; _server.Start((int)_portInput.Value);
            _startButton.Enabled = false; _stopButton.Enabled = true; _sendButton.Enabled = true; _portInput.Enabled = false;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Không thể khởi động Server", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private async void StopButton_Click(object? sender, EventArgs e) => await StopServerAsync();

    private async void SendButton_Click(object? sender, EventArgs e)
    {
        string content = _messageInput.Text.Trim();
        if (_server is null || content.Length == 0) return;
        await _server.SendServerMessageAsync(_clientsList.SelectedItem?.ToString(), content);
        _messageInput.Clear();
    }

    private async void ServerForm_FormClosing(object? sender, FormClosingEventArgs e) => await StopServerAsync();

    private async Task StopServerAsync()
    {
        if (_server is not null) { await _server.StopAsync(); _server = null; }
        _startButton.Enabled = true; _stopButton.Enabled = false; _sendButton.Enabled = false; _portInput.Enabled = true;
    }

    private void AddLog(string text)
    {
        if (InvokeRequired) { BeginInvoke((Action)(() => AddLog(text))); return; }
        _logBox.AppendText(text + Environment.NewLine); _logBox.ScrollToCaret();
    }

    private void UpdateClientList(IReadOnlyList<string> users)
    {
        if (InvokeRequired) { BeginInvoke((Action)(() => UpdateClientList(users))); return; }
        _clientsList.Items.Clear(); _clientsList.Items.AddRange(users.Cast<object>().ToArray());
    }
}
