using System;
using System.Collections.Generic;
using System.IO;

namespace Unity.XR.XREAL.DrawingViewer
{
    /// <summary>
    /// Data model representing a multi-page engineering drawing document.
    /// </summary>
    [Serializable]
    public class DrawingDocument
    {
        /// <summary>Display name of the document (derived from file/folder name).</summary>
        public string Name;

        /// <summary>Full path to the document directory or single file.</summary>
        public string FolderPath;

        /// <summary>Relative path within StreamingAssets or persistent data.</summary>
        public string RelativePath;

        /// <summary>List of page file names (e.g., "page-01.png").</summary>
        public List<string> PageFileNames;

        /// <summary>Total number of pages.</summary>
        public int PageCount => PageFileNames?.Count ?? 0;

        /// <summary>When the document was imported/last modified.</summary>
        public DateTime ImportDate;

        /// <summary>The storage source type.</summary>
        public StorageSource Source;

        /// <summary>Gets the full path for a specific page.</summary>
        public string GetPagePath(int pageIndex)
        {
            if (PageFileNames == null || pageIndex < 0 || pageIndex >= PageFileNames.Count)
                return null;

            if (Source == StorageSource.StreamingAssets)
            {
                // StreamingAssets on Android require the jar:file:// URI scheme
                // For single files: file:///android_asset/path
                // For multi-page subfolders: file:///android_asset/path/page.png
                string relativePath = string.IsNullOrEmpty(RelativePath)
                    ? PageFileNames[pageIndex]
                    : System.IO.Path.Combine(RelativePath, PageFileNames[pageIndex]);

                // Normalize path separators for URI
                relativePath = relativePath.Replace('\\', '/');
                return relativePath;
            }
            else
            {
                // Persistent data uses standard file paths
                return System.IO.Path.Combine(FolderPath, PageFileNames[pageIndex]);
            }
        }

        /// <summary>
        /// Creates a single-page document from a single image file.
        /// </summary>
        public static DrawingDocument FromSingleFile(string name, string relativePath, StorageSource source, string folderPath = null)
        {
            string normalizedPath = NormalizePath(relativePath);
            string directory = NormalizePath(Path.GetDirectoryName(normalizedPath));
            string fileName = Path.GetFileName(normalizedPath);

            return new DrawingDocument
            {
                Name = name,
                FolderPath = folderPath,
                RelativePath = directory,
                PageFileNames = new List<string> { fileName },
                ImportDate = DateTime.Now,
                Source = source
            };
        }

        /// <summary>
        /// Creates a multi-page document from a folder of image files.
        /// </summary>
        public static DrawingDocument FromFolder(string name, string relativePath, List<string> pageFiles, StorageSource source, string folderPath = null)
        {
            return new DrawingDocument
            {
                Name = name,
                FolderPath = folderPath,
                RelativePath = NormalizePath(relativePath),
                PageFileNames = pageFiles,
                ImportDate = DateTime.Now,
                Source = source
            };
        }

        private static string NormalizePath(string path)
        {
            return string.IsNullOrEmpty(path) ? string.Empty : path.Replace('\\', '/');
        }

        /// <summary>
        /// The storage location type for this document.
        /// </summary>
        public enum StorageSource
        {
            /// <summary>Bundled in StreamingAssets (inside APK).</summary>
            StreamingAssets,
            /// <summary>User-imported files in persistent data.</summary>
            PersistentData,
            /// <summary>External storage (SD card, USB).</summary>
            ExternalStorage
        }

        public override string ToString()
        {
            return $"{Name} ({PageCount} pages) [{Source}]";
        }
    }
}
