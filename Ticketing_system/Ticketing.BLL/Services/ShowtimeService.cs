using System;
using System.Collections.Generic;
using Ticketing.BLL.Interfaces;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.BLL.Services
{
    public class ShowtimeService : IShowtimeService
    {
        private readonly IShowtimeRepository _showtimes;
        private readonly ICinemaHallRepository _halls;

        public ShowtimeService(IShowtimeRepository showtimes, ICinemaHallRepository halls)
        {
            _showtimes = showtimes;
            _halls = halls;
        }

        public List<Showtime> GetByMovie(int movieId)
        {
            if (movieId <= 0) throw new BusinessException("Invalid movie selected.");
            return _showtimes.GetByMovie(movieId);
        }

        public List<CinemaHall> GetHallsForMovie(int movieId)
        {
            if (movieId <= 0) throw new BusinessException("Invalid movie selected.");
            var hallIds = _showtimes.GetDistinctHallIdsForMovie(movieId);
            var halls = new List<CinemaHall>();
            foreach (int id in hallIds)
            {
                var h = _halls.GetById(id);
                if (h != null) halls.Add(h);
            }
            return halls;
        }

        public List<Showtime> GetByMovieAndHall(int movieId, int hallId)
        {
            if (movieId <= 0) throw new BusinessException("Invalid movie selected.");
            if (hallId <= 0) throw new BusinessException("Invalid hall selected.");
            var all = _showtimes.GetByMovie(movieId);
            var filtered = new List<Showtime>();
            foreach (var st in all)
                if (st.HallId == hallId) filtered.Add(st);
            return filtered;
        }

        public Showtime GetById(int showtimeId)
        {
            return _showtimes.GetById(showtimeId);
        }

        public int AddShowtime(int movieId, int hallId, DateTime showDate, TimeSpan showTime,
                               string format, decimal basePrice, decimal vipPrice)
        {
            if (movieId <= 0) throw new BusinessException("Please select a valid movie.");
            if (hallId <= 0) throw new BusinessException("Please select a hall.");
            if (basePrice < 0 || vipPrice < 0)
                throw new BusinessException("Prices must be zero or greater.");
            if (vipPrice < basePrice)
                throw new BusinessException("VIP price cannot be less than the base price.");
            if (showDate.Date < DateTime.Today)
                throw new BusinessException("Showtime date cannot be in the past.");
            if (showTime < TimeSpan.Zero || showTime >= TimeSpan.FromHours(24))
                throw new BusinessException("Showtime is not a valid time of day.");

            if (_halls.GetById(hallId) == null)
                throw new BusinessException("The selected hall no longer exists.");

            // Prevent assigning the same hall the same date+time slot twice for any movie.
            var sameHallSameDay = _showtimes.GetByMovieAndDate(movieId, showDate.Date);
            foreach (var existing in sameHallSameDay)
            {
                if (existing.HallId == hallId && existing.ShowTime == showTime)
                    throw new BusinessException(
                        "This hall is already scheduled at the same date and time for this movie.");
            }

            var st = new Showtime
            {
                MovieId = movieId,
                HallId = hallId,
                ShowDate = showDate.Date,
                ShowTime = showTime,
                Format = string.IsNullOrWhiteSpace(format) ? null : format.Trim(),
                BasePrice = basePrice,
                VipPrice = vipPrice
            };
            return _showtimes.Insert(st);
        }

        public void Delete(int showtimeId)
        {
            if (showtimeId <= 0) throw new BusinessException("Invalid showtime selected.");
            if (_showtimes.HasBookings(showtimeId))
                throw new BusinessException(
                    "This showtime has existing bookings and cannot be removed.");
            _showtimes.Delete(showtimeId);
        }
    }
}
