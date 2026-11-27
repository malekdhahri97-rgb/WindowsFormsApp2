using System;
using System.Drawing;
using System.IO;

namespace WindowsFormsApp2.Helpers
{
    /// <summary>Copies uploaded images into an Uploads folder next to the .exe.</summary>
    public static class Files
    {
        public static string UploadsDir
        {
            get
            {
                string d = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads");
                Directory.CreateDirectory(d);
                return d;
            }
        }

        public static bool IsImage(string path)
        {
            string ext = (Path.GetExtension(path) ?? "").ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif" || ext == ".bmp";
        }

        /// <summary>Copies the file into Uploads and returns the relative path to store in the database.</summary>
        public static string SaveImage(string sourceFile)
        {
            string name = Guid.NewGuid().ToString("N") + Path.GetExtension(sourceFile).ToLowerInvariant();
            File.Copy(sourceFile, Path.Combine(UploadsDir, name));
            return Path.Combine("Uploads", name);
        }

        public static string Resolve(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return null;
            if (Path.IsPathRooted(relativePath)) return relativePath;
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
        }

        /// <summary>Loads an image without keeping the file locked. Returns null if missing.</summary>
        public static Image LoadImage(string relativePath)
        {
            try
            {
                string full = Resolve(relativePath);
                if (full == null || !File.Exists(full)) return null;
                using (var ms = new MemoryStream(File.ReadAllBytes(full)))
                using (var img = Image.FromStream(ms))
                {
                    return new Bitmap(img);
                }
            }
            catch { return null; }
        }

        public static void Delete(string relativePath)
        {
            try
            {
                string full = Resolve(relativePath);
                if (full != null && File.Exists(full)) File.Delete(full);
            }
            catch { }
        }
    }
}
