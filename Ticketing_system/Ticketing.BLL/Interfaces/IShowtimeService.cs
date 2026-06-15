using System;
using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.BLL.Interfaces
{
    public interface IShowtimeService
    {
        List<Showtime> GetByMovie(int movieId);
        List<CinemaHall> GetHallsForMovie(int movieId);
        List<Showtime> GetByMovieAndHall(int movieId, int hallId);
        Showtime GetById(int showtimeId);
        int AddShowtime(int movieId, int hallId, DateTime showDate, TimeSpan showTime,
                        string format, decimal basePrice, decimal vipPrice);
        void Delete(int showtimeId);
    }
}
