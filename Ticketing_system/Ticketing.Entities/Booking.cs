using System;
using System.Collections.Generic;

namespace Ticketing.Entities
{
    /// <summary>A confirmed booking made by a user for a showtime.</summary>
    public class Booking
    {
        public int BookingId { get; set; }
        public string BookingReference { get; set; }   // e.g. "CPX-7729-12A"
        public int UserId { get; set; }
        public int ShowtimeId { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; }             // "Upcoming" | "Watched" | "Cancelled"
        public decimal TotalAmount { get; set; }

        // Display-only fields populated via JOINs for the booking-history screen.
        public string MovieTitle { get; set; }
        public DateTime ShowDate { get; set; }
        public TimeSpan ShowTime { get; set; }
        public string HallName { get; set; }
        public string Format { get; set; }
        public List<string> SeatLabels { get; set; } = new List<string>();

        public string SeatLabelsText { get { return string.Join(", ", SeatLabels); } }
    }
}
