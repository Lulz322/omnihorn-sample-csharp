using Clock = System.Diagnostics.Stopwatch;

namespace StopwatchDemo;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.Run(CreateWindow());
    }

    static Form CreateWindow()
    {
        var version = typeof(Program).Assembly.GetName().Version!;
        var color = version.Major switch { 1 => "#2563eb", 2 => "#16a34a", 3 => "#9333ea", _ => "#ea580c" };

        var form = new Form
        {
            Text = $"Stopwatch {version.ToString(3)}",
            Font = new Font("Segoe UI", 11),
            AutoScaleMode = AutoScaleMode.Font,
            ClientSize = new Size(500, 560),
            StartPosition = FormStartPosition.CenterScreen,
        };

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = new Label
        {
            Text = $"Stopwatch\nVersion {version.ToString(3)}",
            BackColor = ColorTranslator.FromHtml(color),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(12),
        };
        var time = new Label
        {
            Text = "00:00.00",
            Font = new Font("Consolas", 36),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(12),
        };
        var buttons = new FlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.None };
        var laps = new ListBox { Dock = DockStyle.Fill, Visible = version.Major >= 2 };

        var clock = new Clock();
        var timer = new System.Windows.Forms.Timer { Interval = 50 };
        timer.Tick += (_, _) => time.Text = Format(clock.Elapsed);
        timer.Start();

        Button AddButton(string text)
        {
            var button = new Button { Text = text, AutoSize = true, Padding = new Padding(6) };
            buttons.Controls.Add(button);
            return button;
        }

        var start = AddButton("Start");
        start.Click += (_, _) =>
        {
            if (clock.IsRunning) clock.Stop(); else clock.Start();
            start.Text = clock.IsRunning ? "Stop" : "Start";
        };
        AddButton("Reset").Click += (_, _) =>
        {
            clock.Reset();
            start.Text = "Start";
            laps.Items.Clear();
        };
        if (version.Major >= 2) // new in 2.0: laps
            AddButton("Lap").Click += (_, _) => laps.Items.Add($"Lap {laps.Items.Count + 1}:  {Format(clock.Elapsed)}");

        layout.Controls.Add(header);
        layout.Controls.Add(time);
        layout.Controls.Add(buttons);
        layout.Controls.Add(laps);
        form.Controls.Add(layout);
        return form;
    }

    static string Format(TimeSpan t) => $"{(int)t.TotalMinutes:00}:{t.Seconds:00}.{t.Milliseconds / 10:00}";
}
