using System;

namespace Ticketing.Entities
{
    /// <summary>A cinema hall / auditorium. Capacity is computed by the database.</summary>
    public class CinemaHall
    {
        public int HallId { get; set; }
        public string Name { get; set; }
        public int NumberOfRows { get; set; }
        public int SeatsPerRow { get; set; }
        public string VipRowsDefinition { get; set; }
        public int Capacity { get; set; }          // read-only (computed column)
        public string Features { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
