using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace SnippingToolAutoSave;

internal static class HashHelper
{
    internal static string ComputeHash(Bitmap bitmap)
    {
        var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
        var data = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

        try
        {
            var stride = Math.Abs(data.Stride);
            var bytes = new byte[stride * data.Height];
            Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);

            var hashBytes = SHA256.HashData(bytes);
            return Convert.ToHexString(hashBytes);
        }
        finally
        {
            bitmap.UnlockBits(data);
        }
    }
}
