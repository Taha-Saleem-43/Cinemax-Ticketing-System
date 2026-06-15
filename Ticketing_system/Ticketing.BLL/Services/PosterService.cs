using System;
using System.IO;
using Ticketing.BLL.Interfaces;

namespace Ticketing.BLL.Services
{
    public class PosterService : IPosterService
    {
        private const long MaxBytes = 5 * 1024 * 1024; // 5 MB
        private const string PosterFolderName = "Posters";

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

        public string SavePoster(string sourceFilePath)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath))
                throw new BusinessException("Please choose a poster image file.");
            if (!File.Exists(sourceFilePath))
                throw new BusinessException("The selected poster file could not be found.");

            string ext = (Path.GetExtension(sourceFilePath) ?? string.Empty).ToLowerInvariant();
            if (Array.IndexOf(AllowedExtensions, ext) < 0)
                throw new BusinessException("Poster must be a JPG or PNG image.");

            var info = new FileInfo(sourceFilePath);
            if (info.Length > MaxBytes)
                throw new BusinessException("Poster file is too large. Maximum size is 5 MB.");

            string folder = GetPosterFolder();
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString("N") + ext;
            string destination = Path.Combine(folder, fileName);
            File.Copy(sourceFilePath, destination, false);

            // Store as a relative, forward-slash path so it round-trips across machines.
            return PosterFolderName + "/" + fileName;
        }

        public string ResolveAbsolutePath(string posterPath)
        {
            if (string.IsNullOrWhiteSpace(posterPath)) return null;

            string normalized = posterPath.Replace('/', Path.DirectorySeparatorChar);
            string candidate = Path.IsPathRooted(normalized)
                ? normalized
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, normalized);

            return File.Exists(candidate) ? candidate : null;
        }

        private static string GetPosterFolder()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PosterFolderName);
        }
    }
}
