namespace Ticketing.BLL.Interfaces
{
    /// <summary>
    /// Handles copying a user-selected poster image into the application's
    /// managed poster store and returning the relative path persisted on
    /// <see cref="Ticketing.Entities.Movie.PosterPath"/>.
    /// </summary>
    public interface IPosterService
    {
        /// <summary>Returns the relative path (under the app folder) to use as PosterPath.</summary>
        string SavePoster(string sourceFilePath);

        /// <summary>Resolves a stored PosterPath to an absolute path on disk, or null if missing.</summary>
        string ResolveAbsolutePath(string posterPath);
    }
}
