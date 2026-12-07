using System.Diagnostics;

namespace RdpClient;

public sealed class RdpForm : Form
{
    private readonly TextBox _serverTextBox = new() { PlaceholderText = "Ví dụ: 192.168.1.10" };
    private readonly TextBox _userNameTextBox = new() { PlaceholderText = "Tên đăng nhập Windows" };
    private readonly TextBox _passwordTextBox = new() { PlaceholderText = "Mật khẩu", UseSystemPasswordChar = true };
    private readonly Label _statusLabel = new() { AutoSize = true, Text = "Chưa kết nối." };
    private readonly Button _connectButton = new() { Text = "Kết nối RDP", AutoSize = true };
    private readonly Button _disconnectButton = new() { Text = "Ngắt kết nối", AutoSize = true, Enabled = false };
    private Process? _rdpProcess;

    public RdpForm()
    {
        Text = "Điều khiển Desktop từ xa"; StartPosition = FormStartPosition.CenterScreen; ClientSize = new Size(640, 390); MinimumSize = new Size(560, 350);
        TableLayoutPanel fields = new() { Dock = DockStyle.Top, ColumnCount = 2, RowCount = 3, AutoSize = true };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fields.Controls.Add(new Label { Text = "Máy chủ:", AutoSize = true }, 0, 0); fields.Controls.Add(_serverTextBox, 1, 0);
        fields.Controls.Add(new Label { Text = "Tài khoản:", AutoSize = true }, 0, 1); fields.Controls.Add(_userNameTextBox, 1, 1);
        fields.Controls.Add(new Label { Text = "Mật khẩu:", AutoSize = true }, 0, 2); fields.Controls.Add(_passwordTextBox, 1, 2);
        foreach (Control input in new[] { _serverTextBox, _userNameTextBox, _passwordTextBox }) { input.Dock = DockStyle.Fill; input.Margin = new Padding(0, 0, 0, 10); }
        FlowLayoutPanel buttons = new() { AutoSize = true, Margin = new Padding(0, 14, 0, 12) }; buttons.Controls.Add(_connectButton); buttons.Controls.Add(_disconnectButton);
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, Padding = new Padding(42, 36, 42, 28), ColumnCount = 1, RowCount = 4 }; layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.Controls.Add(fields, 0, 0); layout.Controls.Add(buttons, 0, 1); layout.Controls.Add(_statusLabel, 0, 2); layout.Controls.Add(new Label { Text = "Chỉ kết nối máy được phép. Mật khẩu không được lưu.", AutoSize = true, ForeColor = SystemColors.GrayText }, 0, 3); Controls.Add(layout);
        _connectButton.Click += (_, _) => Connect(); _disconnectButton.Click += (_, _) => Disconnect(); FormClosing += (_, _) => Disconnect();
    }

    private void Connect()
    {
        string server = _serverTextBox.Text.Trim(); string userName = _userNameTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(server) || string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(_passwordTextBox.Text)) { MessageBox.Show("Nhập Server, User name và Password."); return; }
        if (MessageBox.Show($"Kết nối RDP tới {server} bằng tài khoản {userName}?\n\nChỉ tiếp tục khi bạn được phép truy cập máy này.", "Xác nhận kết nối", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { Disconnect(); _rdpProcess = Process.Start(new ProcessStartInfo { FileName = "mstsc.exe", Arguments = $"/v:{server}", UseShellExecute = true }); _statusLabel.Text = "Đã mở Remote Desktop Connection."; _connectButton.Enabled = false; _disconnectButton.Enabled = true; _passwordTextBox.Clear(); }
        catch (Exception ex) { _statusLabel.Text = $"Không thể mở RDP: {ex.Message}"; }
    }

    private void Disconnect()
    {
        if (_rdpProcess is { HasExited: false }) _rdpProcess.CloseMainWindow();
        _rdpProcess?.Dispose(); _rdpProcess = null; _connectButton.Enabled = true; _disconnectButton.Enabled = false; _statusLabel.Text = "Đã ngắt kết nối.";
    }
}
