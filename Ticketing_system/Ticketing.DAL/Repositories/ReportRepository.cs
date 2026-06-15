using System.Collections.Generic;
using System.Data.SqlClient;
using Ticketing.DAL.Infrastructure;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.DAL.Repositories
{
    public class ReportRepository : IReportRepository
    {
        public List<RecentBooking> GetRecentBookings(int top)
        {
            var list = new List<RecentBooking>();
            string sql = @"SELECT TOP (@top) u.FullName, m.Title, b.BookingDate,
                                  b.TotalAmount, b.Status
                           FROM Bookings b
                           JOIN Users u     ON u.UserId = b.UserId
                           JOIN Showtimes s ON s.ShowtimeId = b.ShowtimeId
                           JOIN Movies m    ON m.MovieId = s.MovieId
                           ORDER BY b.BookingDate DESC";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@top", top);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new RecentBooking
                        {
                            CustomerName = DbHelper.GetString(r, "FullName"),
                            MovieTitle = DbHelper.GetString(r, "Title"),
                            BookingDate = DbHelper.GetDateTime(r, "BookingDate"),
                            TotalAmount = DbHelper.GetDecimal(r, "TotalAmount"),
                            Status = DbHelper.GetString(r, "Status")
                        });
            }
            return list;
        }

        public DashboardReport GetDashboard()
        {
            var report = new DashboardReport();
            using (var con = DbHelper.CreateConnection())
            {
                con.Open();

                report.TotalRevenue = Scalar(con,
                    "SELECT ISNULL(SUM(TotalAmount),0) FROM Bookings WHERE Status <> 'Cancelled'");

                report.TicketsSold = (int)Scalar(con,
                    @"SELECT COUNT(*) FROM BookingSeats bs
                      JOIN Bookings b ON b.BookingId = bs.BookingId
                      WHERE b.Status <> 'Cancelled'");

                report.Cancellations = (int)Scalar(con,
                    "SELECT COUNT(*) FROM Bookings WHERE Status = 'Cancelled'");

                decimal capacityOffered = Scalar(con,
                    @"SELECT ISNULL(SUM(h.Capacity),0) FROM Showtimes st
                      JOIN CinemaHalls h ON h.HallId = st.HallId");
                report.AvgOccupancy = capacityOffered > 0
                    ? System.Math.Round(report.TicketsSold * 100m / capacityOffered, 1)
                    : 0m;

                // Top performing movies
                const string topSql = @"SELECT TOP 3 m.Title,
                                            COUNT(bs.BookingSeatId) AS Tickets,
                                            ISNULL(SUM(st.BasePrice),0) AS Revenue
                                        FROM Movies m
                                        JOIN Showtimes st ON st.MovieId = m.MovieId
                                        JOIN Bookings b ON b.ShowtimeId = st.ShowtimeId AND b.Status <> 'Cancelled'
                                        JOIN BookingSeats bs ON bs.BookingId = b.BookingId
                                        GROUP BY m.Title
                                        ORDER BY Tickets DESC";
                using (var cmd = new SqlCommand(topSql, con))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        report.TopMovies.Add(new TopMovie
                        {
                            Title = DbHelper.GetString(r, "Title"),
                            TicketsSold = DbHelper.GetInt(r, "Tickets"),
                            Revenue = DbHelper.GetDecimal(r, "Revenue")
                        });

                // Weekly revenue by weekday
                const string weekSql = @"SELECT DATENAME(weekday, BookingDate) AS Day,
                                                SUM(TotalAmount) AS Revenue
                                         FROM Bookings WHERE Status <> 'Cancelled'
                                         GROUP BY DATENAME(weekday, BookingDate), DATEPART(weekday, BookingDate)
                                         ORDER BY DATEPART(weekday, BookingDate)";
                using (var cmd = new SqlCommand(weekSql, con))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        report.WeeklyRevenue.Add(new DayRevenue
                        {
                            Day = DbHelper.GetString(r, "Day"),
                            Revenue = DbHelper.GetDecimal(r, "Revenue")
                        });
            }
            return report;
        }

        private static decimal Scalar(SqlConnection con, string sql)
        {
            using (var cmd = new SqlCommand(sql, con))
            {
                object o = cmd.ExecuteScalar();
                return o == null || o == System.DBNull.Value ? 0m : System.Convert.ToDecimal(o);
            }
        }
    }
}
