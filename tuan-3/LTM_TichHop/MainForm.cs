using ChatServer;
using RdpClient;
using tuan_2;

namespace LTM_TichHop;

public sealed class MainForm : Form
{
    public MainForm()
    {
        Text = "NetLink Workspace";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(820, 520);
        MinimumSize = new Size(720, 460);

        Controls.Add(CreateContentPanel(
            ("Calculation Server", () => new TcpCalculatorServerForm().Show()),
            ("Calculation Client", () => new TcpCalculatorClientForm().Show()),
            ("Chat Server", () => new ServerForm().Show()),
            ("Chat Client", () => new ClientForm().Show()),
            ("Điều khiển Desktop từ xa", () => new RdpForm().Show())));
    }

    private static Control CreateContentPanel(params (string Text, Action Action)[] actions)
    {
        TableLayoutPanel buttons = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = (int)Math.Ceiling(actions.Length / 2d)
        };
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (int index = 0; index < actions.Length; index++)
        {
            (string text, Action action) = actions[index];
            Button button = new()
            {
                Text = text,
                Dock = DockStyle.Fill,
                Height = 62,
                Margin = new Padding(index % 2 == 0 ? 0 : 10, 0, index % 2 == 0 ? 10 : 0, 14)
            };
            button.Click += (_, _) => action();
            buttons.Controls.Add(button, index % 2, index / 2);
        }
        Panel panel = new() { Dock = DockStyle.Fill, Padding = new Padding(42, 42, 42, 30) };
        panel.Controls.Add(buttons);
        return panel;
    }
}
