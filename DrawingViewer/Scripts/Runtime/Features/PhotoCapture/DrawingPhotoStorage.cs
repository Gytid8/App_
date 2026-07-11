using System;
using System.IO;
using UnityEngine;

namespace Unity.XR.XREAL.DrawingViewer
{
    /// <summary>
    /// Saves captured photos into persistent Drawings folder so FileScanner can pick them up.
    /// </summary>
    public static class DrawingPhotoStorage
    {
        public const string FilePrefix = "Capture_";

        public static string GetCapturesFolder()
        {
            // Flat under Drawings/ so existing FileScanner finds them without changes.
            return FileImportHelper.GetDrawingsFolder();
        }

        public static string SaveJpeg(byte[] jpegBytes, string preferredFileName = null)
        {
            if (jpegBytes == null || jpegBytes.Length == 0)
                throw new ArgumentException("Empty jpeg payload.", nameof(jpegBytes));

            string folder = GetCapturesFolder();
            string fileName = preferredFileName;
            if (string.IsNullOrEmpty(fileName))
                fileName = $"{FilePrefix}{DateTime.Now:yyyyMMdd_HHmmss}.jpg";

            if (!fileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
                !fileName.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                fileName += ".jpg";

            string path = GetUniqueFilePath(folder, fileName);
            File.WriteAllBytes(path, jpegBytes);
            Debug.Log($"[DrawingPhotoStorage] Saved capture: {path}");
            return path;
        }

        private static string GetUniqueFilePath(string directory, string fileName)
        {
            string targetPath = Path.Combine(directory, fileName);
            if (!File.Exists(targetPath))
                return targetPath;

            string name = Path.GetFileNameWithoutExtension(fileName);
            string ext = Path.GetExtension(fileName);
            int index = 1;
            while (true)
            {
                string candidate = Path.Combine(directory, $"{name}_{index}{ext}");
                if (!File.Exists(candidate))
                    return candidate;
                index++;
            }
        }
    }
}
