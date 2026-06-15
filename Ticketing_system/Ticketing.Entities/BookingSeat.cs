namespace Ticketing.Entities
{
    /// <summary>Join row linking a booking to a specific seat for a specific showtime.</summary>
    public class BookingSeat
    {
        public int BookingSeatId { get; set; }
        public int BookingId { get; set; }
        public int SeatId { get; set; }
        public int ShowtimeId { get; set; }
    }
}
