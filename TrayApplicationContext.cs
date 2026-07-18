using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace SnippingToolAutoSave;

internal sealed class TrayApplicationContext : ApplicationContext
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ClipboardMonitor _clipboardMonitor;
    private readonly ImageSaver _imageSaver;
    private readonly Bitmap _iconBitmap;
    private readonly Icon _trayIcon;
    private readonly InfoForm _infoForm;

    internal TrayApplicationContext()
    {
        _iconBitmap = CreateIconBitmap();
        _trayIcon = Icon.FromHandle(_iconBitmap.GetHicon());
        _imageSaver = new ImageSaver();
        _clipboardMonitor = new ClipboardMonitor();

        _notifyIcon = new NotifyIcon
        {
            Icon = _trayIcon,
            Text = "SnippingTool AutoSave",
            Visible = true,
            ContextMenuStrip = CreateContextMenu(),
        };

        _notifyIcon.MouseClick += OnTrayIconMouseClick;

        _infoForm = new InfoForm();
        _infoForm.FormClosed += (_, _) =>
        {
            _infoForm.Dispose();
            Application.Exit();
        };

        _clipboardMonitor.ImageCaptured += OnImageCaptured;

        try
        {
            _clipboardMonitor.Start();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to start clipboard monitor: ");
            _notifyIcon.ShowBalloonTip(
                5000,
                "SnippingTool AutoSave",
                "Failed to start clipboard monitoring.",
                ToolTipIcon.Error);
        }

        Application.ApplicationExit += OnApplicationExit;

        if (InfoForm.IsFirstRun())
        {
            _infoForm.Show();
        }
    }

    private void OnTrayIconMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            if (_infoForm.Visible)
            {
                _infoForm.Hide();
            }
            else
            {
                _infoForm.ShowFromTray();
            }
        }
    }

    private ContextMenuStrip CreateContextMenu()
    {
        var menu = new ContextMenuStrip();

        var showItem = new ToolStripMenuItem("Show Window", null, OnShowClick);
        menu.Items.Add(showItem);
        menu.Items.Add(new ToolStripSeparator());

        var openFolderItem = new ToolStripMenuItem("Open Screenshots Folder", null, OnOpenFolderClick);
        menu.Items.Add(openFolderItem);
        menu.Items.Add(new ToolStripSeparator());

        var autostartItem = new ToolStripMenuItem("Autostart")
        {
            CheckOnClick = true,
            Checked = AutostartManager.IsEnabled(),
        };
        autostartItem.CheckedChanged += OnAutostartToggled;
        menu.Items.Add(autostartItem);
        menu.Items.Add(new ToolStripSeparator());

        var exitItem = new ToolStripMenuItem("Exit", null, OnExitClick);
        menu.Items.Add(exitItem);

        return menu;
    }

    private void OnShowClick(object? sender, EventArgs e)
    {
        _infoForm.ShowFromTray();
    }

    private void OnOpenFolderClick(object? sender, EventArgs e)
    {
        try
        {
            var path = _imageSaver.ScreenshotsFolderPath;

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = path,
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to open screenshots folder: ");
        }
    }

    private void OnAutostartToggled(object? sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem item)
        {
            if (item.Checked)
                AutostartManager.Enable();
            else
                AutostartManager.Disable();
        }
    }

    private void OnImageCaptured(Image image)
    {
        try
        {
            _imageSaver.TrySaveScreenshot(image);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "OnImageCaptured failed: ");
        }
        finally
        {
            image.Dispose();
        }
    }

    private void OnExitClick(object? sender, EventArgs e)
    {
        Application.Exit();
    }

    private void OnApplicationExit(object? sender, EventArgs e)
    {
        _clipboardMonitor.ImageCaptured -= OnImageCaptured;
        _clipboardMonitor.Dispose();
        _imageSaver.Dispose();

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();

        _trayIcon.Dispose();
        _iconBitmap.Dispose();
    }

    private static Bitmap CreateIconBitmap()
    {
        var bmp = new Bitmap(32, 32);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        var blue = Color.FromArgb(0, 103, 192);

        using var pen = new Pen(blue, 2f);
        using var thinPen = new Pen(blue, 1.5f);
        using var brush = new SolidBrush(blue);

        // Camera body
        g.DrawRectangle(pen, 3, 11, 26, 17);

        // Lens outer
        g.DrawEllipse(pen, 9, 14, 14, 11);

        // Lens inner
        g.DrawEllipse(thinPen, 12, 17, 8, 5);

        // Viewfinder bump
        g.DrawLine(pen, 9, 9, 12, 6);
        g.DrawLine(pen, 12, 6, 20, 6);
        g.DrawLine(pen, 20, 6, 23, 9);

        // Flash
        g.FillRectangle(brush, 22, 10, 4, 3);

        return bmp;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _trayIcon?.Dispose();
            _iconBitmap?.Dispose();
            _notifyIcon?.Dispose();
            _clipboardMonitor?.Dispose();
            _imageSaver?.Dispose();
            _infoForm?.Dispose();
        }

        base.Dispose(disposing);
    }
}
