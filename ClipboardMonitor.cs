using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace SnippingToolAutoSave;

internal sealed class ClipboardMonitor : IDisposable
{
    private const int WM_CLIPBOARDUPDATE = 0x031D;
    private const int MaxRetries = 5;
    private const int RetryDelayMs = 50;

    private NativeWindow? _window;
    private bool _disposed;
    private bool _processing;

    internal event Action<Image>? ImageCaptured;

    internal void Start()
    {
        if (_window != null)
            return;

        _window = new ClipboardListenerWindow(this);
        _window.CreateHandle(new CreateParams
        {
            Caption = "SnippingToolAutoSave_ClipboardListener",
            Style = 0,
            ExStyle = 0,
            Parent = IntPtr.Zero,
            Width = 0,
            Height = 0,
        });

        if (!AddClipboardFormatListener(_window.Handle))
        {
            throw new InvalidOperationException(
                "Failed to register clipboard format listener. Error: " + Marshal.GetLastWin32Error());
        }
    }

    private void OnClipboardUpdate()
    {
        if (_disposed || _processing)
            return;

        _processing = true;
        try
        {
            var image = TryGetClipboardImage();
            if (image != null)
            {
                ImageCaptured?.Invoke(image);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "ClipboardMonitor.OnClipboardUpdate failed: ");
        }
        finally
        {
            _processing = false;
        }
    }

    private static Image? TryGetClipboardImage()
    {
        Image? result = null;

        for (int i = 0; i < MaxRetries; i++)
        {
            try
            {
                if (Clipboard.ContainsImage())
                {
                    result = Clipboard.GetImage();
                }

                return result;
            }
            catch (ExternalException)
            {
                if (i < MaxRetries - 1)
                {
                    Thread.Sleep(RetryDelayMs);
                }
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        return result;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        if (_window?.Handle != IntPtr.Zero)
        {
            try
            {
                RemoveClipboardFormatListener(_window.Handle);
            }
            catch
            {
            }

            try
            {
                _window.DestroyHandle();
            }
            catch
            {
            }
        }

        _window = null;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool AddClipboardFormatListener(IntPtr hwnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

    private sealed class ClipboardListenerWindow : NativeWindow
    {
        private readonly ClipboardMonitor _owner;

        internal ClipboardListenerWindow(ClipboardMonitor owner)
        {
            _owner = owner;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_CLIPBOARDUPDATE)
            {
                _owner.OnClipboardUpdate();
            }

            base.WndProc(ref m);
        }
    }
}
