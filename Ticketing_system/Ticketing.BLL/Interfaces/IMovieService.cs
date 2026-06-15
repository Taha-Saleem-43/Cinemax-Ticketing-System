using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.BLL.Interfaces
{
    public interface IMovieService
    {
        List<Movie> GetAll();
        Movie GetById(int movieId);
        List<Movie> GetVisible(string status, string genre);
        int Save(Movie movie);          // insert when MovieId == 0, else update
        void Delete(int movieId);
    }
}
