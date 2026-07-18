using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace SnippingToolAutoSave;

internal sealed class ImageSaver : IDisposable
{
    private static readonly string ScreenshotsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
        "Screenshots");

    private const int MaxHashes = 1000;

    private readonly ConcurrentDictionary<string, byte> _recentHashes = new(StringComparer.OrdinalIgnoreCase);
    private bool _disposed;

    internal string ScreenshotsFolderPath => ScreenshotsPath;

    internal bool TrySaveScreenshot(Image image)
    {
        if (_disposed) return false;

        using var bitmap = new Bitmap(image);

        string hash;
        try
        {
            hash = HashHelper.ComputeHash(bitmap);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "HashHelper.ComputeHash failed: ");
            return false;
        }

        if (_recentHashes.ContainsKey(hash))
            return false;

        try
        {
            if (!Directory.Exists(ScreenshotsPath))
                Directory.CreateDirectory(ScreenshotsPath);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to create screenshots directory: ");
            return false;
        }

        var fileName = $"{DateTime.Now:yyyy-MM-dd HH-mm-ss}.png";
        var filePath = Path.Combine(ScreenshotsPath, fileName);

        try
        {
            using var outputStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            bitmap.Save(outputStream, ImageFormat.Png);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, $"Failed to save screenshot to {filePath}: ");
            return false;
        }

        _recentHashes[hash] = 0;

        if (_recentHashes.Count > MaxHashes)
        {
            TrimOldHashes();
        }

        return true;
    }

    private void TrimOldHashes()
    {
        var keys = _recentHashes.Keys;
        var toRemove = keys.Count - MaxHashes;
        if (toRemove <= 0) return;

        var count = 0;
        foreach (var key in keys)
        {
            if (count >= toRemove) break;
            _recentHashes.TryRemove(key, out _);
            count++;
        }
    }

    public void Dispose()
    {
        _disposed = true;
    }
}
