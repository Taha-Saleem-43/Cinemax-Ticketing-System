using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.DAL.Interfaces
{
    public interface IMovieRepository
    {
        List<Movie> GetAll();
        List<Movie> GetVisible(string status, string genre);
        Movie GetById(int movieId);
        int Insert(Movie movie);
        void Update(Movie movie);
        void Delete(int movieId);
    }
}
