using System;
using System.Collections.Generic;

namespace Ticketing.Entities
{
    /// <summary>Aggregated KPIs for the admin Reports &amp; Analytics screen.</summary>
    public class DashboardReport
    {
        public decimal TotalRevenue { get; set; }
        public int TicketsSold { get; set; }
        public decimal AvgOccupancy { get; set; }   // percentage 0-100
        public int Cancellations { get; set; }
        public List<TopMovie> TopMovies { get; set; } = new List<TopMovie>();
        public List<DayRevenue> WeeklyRevenue { get; set; } = new List<DayRevenue>();
    }

    public class TopMovie
    {
        public string Title { get; set; }
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class DayRevenue
    {
        public string Day { get; set; }
        public decimal Revenue { get; set; }
    }

    /// <summary>A flattened booking row for the admin dashboard's transactions list.</summary>
    public class RecentBooking
    {
        public string CustomerName { get; set; }
        public string MovieTitle { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}
