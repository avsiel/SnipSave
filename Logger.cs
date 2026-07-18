using System;
using System.IO;

namespace SnippingToolAutoSave;

internal static class Logger
{
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SnippingToolAutoSave",
        "log.txt");

    private static readonly object LockObj = new();

    internal static void LogError(Exception ex, string context = "")
    {
        lock (LockObj)
        {
            try
            {
                var dir = Path.GetDirectoryName(LogPath);
                if (dir != null && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var message = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {context}{ex}";
                File.AppendAllText(LogPath, message + Environment.NewLine);
            }
            catch
            {
            }
        }
    }
}
