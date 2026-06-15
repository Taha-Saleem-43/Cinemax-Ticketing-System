using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.BLL.Interfaces
{
    public interface IBookingService
    {
        Showtime GetShowtime(int showtimeId);
        List<Showtime> GetShowtimes(int movieId);
        List<Seat> GetSeatsForShowtime(int showtimeId);
        List<int> GetTakenSeatIds(int showtimeId);
        Payment Quote(int showtimeId, List<int> seatIds);
        Booking CreateBooking(int userId, int showtimeId, List<int> seatIds, CardInfo card);
        List<Booking> GetUserBookings(int userId);
        void CancelBooking(int bookingId);
    }
}
