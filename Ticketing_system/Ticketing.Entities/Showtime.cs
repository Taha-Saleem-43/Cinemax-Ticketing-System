using System;

namespace Ticketing.Entities
{
    /// <summary>A scheduled screening of a movie in a hall at a given date/time.</summary>
    public class Showtime
    {
        public int ShowtimeId { get; set; }
        public int MovieId { get; set; }
        public int HallId { get; set; }
        public DateTime ShowDate { get; set; }
        public TimeSpan ShowTime { get; set; }
        public string Format { get; set; }         // "IMAX 4K" | "Dolby Atmos" | "Standard"
        public decimal BasePrice { get; set; }
        public decimal VipPrice { get; set; }

        // Display-only fields populated via JOINs (not stored on the Showtimes table).
        public string MovieTitle { get; set; }
        public string HallName { get; set; }
    }
}
