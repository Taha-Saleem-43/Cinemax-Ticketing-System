using System;
using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.DAL.Interfaces
{
    public interface IShowtimeRepository
    {
        List<Showtime> GetByMovie(int movieId);
        List<Showtime> GetByMovieAndDate(int movieId, DateTime date);
        Showtime GetById(int showtimeId);
        int Insert(Showtime showtime);
        void Delete(int showtimeId);
        List<int> GetDistinctHallIdsForMovie(int movieId);
        bool HasBookings(int showtimeId);
    }
}
