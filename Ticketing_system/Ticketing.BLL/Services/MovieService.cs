using System.Collections.Generic;
using Ticketing.BLL.Interfaces;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.BLL.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movies;

        public MovieService(IMovieRepository movies)
        {
            _movies = movies;
        }

        public List<Movie> GetAll()
        {
            return _movies.GetAll();
        }

        public Movie GetById(int movieId)
        {
            return _movies.GetById(movieId);
        }

        public List<Movie> GetVisible(string status, string genre)
        {
            // Empty strings are treated as "no filter".
            if (string.IsNullOrWhiteSpace(status)) status = null;
            if (string.IsNullOrWhiteSpace(genre)) genre = null;
            return _movies.GetVisible(status, genre);
        }

        public int Save(Movie movie)
        {
            if (movie == null)
                throw new BusinessException("No movie data was supplied.");
            if (string.IsNullOrWhiteSpace(movie.Title))
                throw new BusinessException("Movie title is required.");
            if (movie.DurationMinutes.HasValue && movie.DurationMinutes.Value <= 0)
                throw new BusinessException("Duration must be greater than zero.");
            if (movie.Rating.HasValue && (movie.Rating.Value < 0 || movie.Rating.Value > 10))
                throw new BusinessException("Rating must be between 0 and 10.");

            if (string.IsNullOrWhiteSpace(movie.Status))
                movie.Status = "NowPlaying";
            movie.Title = movie.Title.Trim();

            if (movie.MovieId == 0)
            {
                movie.MovieId = _movies.Insert(movie);
            }
            else
            {
                _movies.Update(movie);
            }
            return movie.MovieId;
        }

        public void Delete(int movieId)
        {
            if (movieId <= 0)
                throw new BusinessException("Invalid movie selected.");
            _movies.Delete(movieId);
        }
    }
}
