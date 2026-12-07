using System.Net.Sockets;

namespace LTM_TichHop;

public sealed class TcpCalculatorClientForm : Form
{
    private readonly TextBox _hostInput = new() { Text = "127.0.0.1", Width = 150 };
    private readonly NumericUpDown _portInput = new() { Minimum = 1024, Maximum = 65535, Value = 5000, Width = 90 };
    private readonly TextBox _firstNumber = new() { Text = "7", Width = 80 };
    private readonly ComboBox _operator = new() { Width = 50, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _secondNumber = new() { Text = "5", Width = 80 };
    private readonly TextBox _checkNumber = new() { Text = "7", Width = 80 };
    private readonly Label _result = new() { AutoSize = true, Text = "Kết quả sẽ hiện ở đây." };

    public TcpCalculatorClientForm()
    {
        Text = "Calculation Client";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(580, 300);
        _operator.Items.AddRange(["+", "-", "*", "/"]);
        _operator.SelectedIndex = 0;
        Button calculateButton = new() { Text = "Tính", AutoSize = true };
        Button checkButton = new() { Text = "Kiểm tra số", AutoSize = true };
        calculateButton.Click += async (_, _) => await SendCommandAsync($"CALC {_firstNumber.Text.Trim()} {_operator.Text} {_secondNumber.Text.Trim()}");
        checkButton.Click += async (_, _) => await SendCommandAsync($"CHECK {_checkNumber.Text.Trim()}");
        TableLayoutPanel panel = new() { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 5, RowCount = 5 };
        panel.Controls.Add(new Label { Text = "Server:", AutoSize = true }, 0, 0);
        panel.Controls.Add(_hostInput, 1, 0);
        panel.Controls.Add(new Label { Text = "Cổng:", AutoSize = true }, 2, 0);
        panel.Controls.Add(_portInput, 3, 0);
        panel.Controls.Add(new Label { Text = "Tính toán:", AutoSize = true }, 0, 1);
        panel.Controls.Add(_firstNumber, 1, 1);
        panel.Controls.Add(_operator, 2, 1);
        panel.Controls.Add(_secondNumber, 3, 1);
        panel.Controls.Add(calculateButton, 4, 1);
        panel.Controls.Add(new Label { Text = "Kiểm tra:", AutoSize = true }, 0, 2);
        panel.Controls.Add(_checkNumber, 1, 2);
        panel.Controls.Add(checkButton, 2, 2);
        panel.Controls.Add(_result, 0, 4);
        panel.SetColumnSpan(_result, 5);
        Controls.Add(panel);
    }

    private async Task SendCommandAsync(string command)
    {
        try
        {
            using TcpClient client = new();
            await client.ConnectAsync(_hostInput.Text.Trim(), (int)_portInput.Value);
            await using NetworkStream stream = client.GetStream();
            using StreamReader reader = new(stream);
            await using StreamWriter writer = new(stream) { AutoFlush = true };
            await writer.WriteLineAsync(command);
            _result.Text = $"Kết quả: {await reader.ReadLineAsync()}";
        }
        catch (Exception ex) { _result.Text = $"Lỗi kết nối: {ex.Message}"; }
    }
}
