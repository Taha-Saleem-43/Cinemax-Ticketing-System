using System.Collections.Generic;
using Ticketing.Entities;

namespace Ticketing.DAL.Interfaces
{
    public interface IBookingRepository
    {
        /// <summary>Inserts the booking, its seats and the payment in a single transaction.</summary>
        int CreateBooking(Booking booking, List<int> seatIds, Payment payment);
        List<Booking> GetByUser(int userId);
        /// <summary>Single booking with its showtime date/time (for cancellation rules). Null if not found.</summary>
        Booking GetById(int bookingId);
        List<int> GetBookedSeatIds(int showtimeId);
        void UpdateStatus(int bookingId, string status);
        /// <summary>Cancels a booking and releases its seats (deletes BookingSeats) in one transaction.</summary>
        void Cancel(int bookingId);
    }
}
