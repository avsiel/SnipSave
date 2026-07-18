using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SnippingToolAutoSave;

internal sealed class InfoForm : Form
{
    private readonly CheckBox _autostartCheckBox;
    private bool _closingToTray;
    private bool _firstClose = true;

    internal InfoForm()
    {
        Text = "SnippingTool AutoSave";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(520, 380);
        ShowInTaskbar = true;

        var picPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pic.jpg");
        if (File.Exists(picPath))
        {
            BackgroundImage = Image.FromFile(picPath);
            BackgroundImageLayout = ImageLayout.Stretch;
        }

        var overlay = new Panel
        {
            BackColor = Color.FromArgb(190, 0, 0, 0),
            Dock = DockStyle.Fill,
        };

        var titleLabel = new Label
        {
            Text = "SnippingTool AutoSave",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(0, 15, 0, 0),
        };

        var descLabel = new Label
        {
            Text = "Автоматически сохраняет скриншоты из Snipping Tool\r\n" +
                   "в папку «Мои изображения\\Screenshots».\r\n\r\n" +
                   "Работает в фоновом режиме в системном трее.\r\n" +
                   "Дубликаты автоматически пропускаются.",
            Font = new Font("Segoe UI", 12),
            ForeColor = Color.FromArgb(220, 220, 220),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            Padding = new Padding(30, 0, 30, 0),
        };

        var bottomPanel = new Panel
        {
            Height = 90,
            Dock = DockStyle.Bottom,
            BackColor = Color.Transparent,
            Padding = new Padding(20, 0, 20, 15),
        };

        var creditsLabel = new Label
        {
            Text = "by avsiel",
            Font = new Font("Segoe UI", 7, FontStyle.Regular),
            ForeColor = Color.FromArgb(140, 140, 140),
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(bottomPanel.Width - 80, bottomPanel.Height - 25),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
        };

        _autostartCheckBox = new CheckBox
        {
            Text = "Автозапуск при входе в систему",
            Font = new Font("Segoe UI", 11, FontStyle.Regular),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Checked = AutostartManager.IsEnabled(),
            Location = new Point(20, 12),
            AutoSize = true,
        };
        _autostartCheckBox.CheckedChanged += (_, _) =>
        {
            if (_autostartCheckBox.Checked)
                AutostartManager.Enable();
            else
                AutostartManager.Disable();
        };

        var closeButton = new Button
        {
            Text = "Начать работу — свернуть в трей",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 103, 192),
            ForeColor = Color.White,
            Size = new Size(270, 36),
            Location = new Point(20, 44),
            FlatAppearance = { BorderSize = 0 },
            Cursor = Cursors.Hand,
        };
        closeButton.Click += (_, _) =>
        {
            _closingToTray = true;
            Close();
        };

        bottomPanel.Controls.Add(_autostartCheckBox);
        bottomPanel.Controls.Add(closeButton);
        bottomPanel.Controls.Add(creditsLabel);

        overlay.Controls.Add(descLabel);
        overlay.Controls.Add(titleLabel);
        overlay.Controls.Add(bottomPanel);
        Controls.Add(overlay);

        FormClosing += OnFormClosing;
        Shown += OnShown;
    }

    private void OnShown(object? sender, EventArgs e)
    {
        if (_firstClose && IsFirstRun())
        {
            MarkShown();
        }
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_closingToTray)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
        }
    }

    internal void ShowFromTray()
    {
        Show();
        WindowState = FormWindowState.Normal;
        BringToFront();
        Activate();
    }

    private static string SentinelPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SnippingToolAutoSave",
        ".shown");

    internal static bool IsFirstRun()
    {
        return !File.Exists(SentinelPath);
    }

    internal static void MarkShown()
    {
        try
        {
            var dir = Path.GetDirectoryName(SentinelPath);
            if (dir != null && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(SentinelPath, DateTime.Now.ToString("o"));
        }
        catch
        {
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && BackgroundImage != null)
        {
            BackgroundImage.Dispose();
        }
        base.Dispose(disposing);
    }
}
