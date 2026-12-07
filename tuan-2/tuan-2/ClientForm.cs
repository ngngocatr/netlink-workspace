using ChatShared;

namespace tuan_2;

public sealed class ClientForm : Form
{
    private readonly TextBox _hostInput = new() { Text = "127.0.0.1", Width = 120 };
    private readonly NumericUpDown _portInput = new() { Minimum = 1024, Maximum = 65535, Value = 1308, Width = 90 };
    private readonly TextBox _nameInput = new() { PlaceholderText = "Tên của bạn", Width = 130 };
    private readonly Button _connectButton = new() { Text = "Kết nối", AutoSize = true };
    private readonly ListBox _usersList = new() { Dock = DockStyle.Fill };
    private readonly RichTextBox _chatBox = new() { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White };
    private readonly TextBox _messageInput = new() { Dock = DockStyle.Fill, PlaceholderText = "Nhập tin nhắn...", Enabled = false };
    private readonly Button _sendButton = new() { Text = "Gửi", AutoSize = true, Enabled = false };
    private ChatClientService? _client;

    public ClientForm()
    {
        Text = "Chat Client"; MinimumSize = new Size(900, 600); StartPosition = FormStartPosition.CenterScreen;
        FlowLayoutPanel bar = new() { Dock = DockStyle.Top, Height = 54, Padding = new Padding(10) };
        bar.Controls.AddRange([new Label { Text = "Server:", AutoSize = true }, _hostInput, new Label { Text = "Cổng:", AutoSize = true }, _portInput, new Label { Text = "Tên:", AutoSize = true }, _nameInput, _connectButton]);
        SplitContainer body = new() { Dock = DockStyle.Fill, SplitterDistance = 230 };
        body.Panel1.Controls.Add(_usersList); body.Panel2.Controls.Add(_chatBox);
        TableLayoutPanel send = new() { Dock = DockStyle.Bottom, Height = 55, Padding = new Padding(10), ColumnCount = 2 };
        send.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); send.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); send.Controls.Add(_messageInput, 0, 0); send.Controls.Add(_sendButton, 1, 0);
        Controls.Add(body); Controls.Add(send); Controls.Add(bar);
        _connectButton.Click += ConnectAsync; _sendButton.Click += SendAsync; FormClosing += (_, _) => _client?.Disconnect();
    }

    private async void ConnectAsync(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_nameInput.Text)) { MessageBox.Show("Hãy nhập tên người dùng."); return; }
        try
        {
            _client = new ChatClientService();
            _client.MessageReceived += message => Ui(() => _chatBox.AppendText($"[{message.From}] {message.Content}{Environment.NewLine}"));
            _client.OnlineUsersChanged += users => Ui(() => { _usersList.Items.Clear(); _usersList.Items.Add("SERVER"); foreach (string user in users.Where(user => user != _client.UserName)) _usersList.Items.Add(user); _usersList.SelectedIndex = 0; });
            _client.Disconnected += () => Ui(() => { _messageInput.Enabled = false; _sendButton.Enabled = false; _connectButton.Enabled = true; });
            await _client.ConnectAsync(_hostInput.Text.Trim(), (int)_portInput.Value, _nameInput.Text.Trim());
            _messageInput.Enabled = true; _sendButton.Enabled = true; _connectButton.Enabled = false;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Kết nối thất bại"); }
    }

    private async void SendAsync(object? sender, EventArgs e)
    {
        if (_client is null || _usersList.SelectedItem is not string target || string.IsNullOrWhiteSpace(_messageInput.Text)) return;
        await _client.SendChatAsync(target, _messageInput.Text.Trim());
        _chatBox.AppendText($"[Bạn] {_messageInput.Text.Trim()}{Environment.NewLine}"); _messageInput.Clear();
    }

    private void Ui(Action action) { if (InvokeRequired) BeginInvoke(action); else action(); }
}
