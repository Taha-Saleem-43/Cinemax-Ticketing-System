namespace Ticketing.Entities
{
    /// <summary>A physical seat belonging to a cinema hall.</summary>
    public class Seat
    {
        public int SeatId { get; set; }
        public int HallId { get; set; }
        public string RowLabel { get; set; }       // "A", "B", ...
        public int SeatNumber { get; set; }
        public string SeatType { get; set; }       // "Standard" | "VIP"

        /// <summary>Convenience label such as "A5" — not persisted.</summary>
        public string Label { get { return RowLabel + SeatNumber; } }
    }
}
