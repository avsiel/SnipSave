using System;
using Microsoft.Win32;

namespace SnippingToolAutoSave;

internal static class AutostartManager
{
    private const string AppName = "SnippingToolAutoSave";

    internal static bool IsEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run",
                writable: false);

            if (key == null) return false;

            var value = key.GetValue(AppName) as string;
            if (string.IsNullOrEmpty(value)) return false;

            return value.Equals(GetExecutablePath(), StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    internal static void Enable()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run",
                writable: true);

            key?.SetValue(AppName, GetExecutablePath());
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to enable autostart: ");
        }
    }

    internal static void Disable()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run",
                writable: true);

            key?.DeleteValue(AppName, throwOnMissingValue: false);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to disable autostart: ");
        }
    }

    private static string GetExecutablePath()
    {
        return Environment.ProcessPath ?? AppDomain.CurrentDomain.BaseDirectory;
    }
}
