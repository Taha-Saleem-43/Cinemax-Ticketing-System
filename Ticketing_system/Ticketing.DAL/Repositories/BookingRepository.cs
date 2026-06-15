using System.Collections.Generic;
using System.Data.SqlClient;
using Ticketing.DAL.Infrastructure;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.DAL.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        public int CreateBooking(Booking booking, List<int> seatIds, Payment payment)
        {
            using (var con = DbHelper.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        // 1) Booking header
                        int bookingId;
                        const string bSql = @"INSERT INTO Bookings
                            (BookingReference, UserId, ShowtimeId, Status, TotalAmount)
                            VALUES (@Ref,@UserId,@ShowtimeId,@Status,@Total);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        using (var cmd = new SqlCommand(bSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@Ref", booking.BookingReference);
                            cmd.Parameters.AddWithValue("@UserId", booking.UserId);
                            cmd.Parameters.AddWithValue("@ShowtimeId", booking.ShowtimeId);
                            cmd.Parameters.AddWithValue("@Status", booking.Status);
                            cmd.Parameters.AddWithValue("@Total", booking.TotalAmount);
                            bookingId = (int)cmd.ExecuteScalar();
                        }

                        // 2) Seats — UNIQUE(ShowtimeId, SeatId) prevents double-booking
                        const string sSql = @"INSERT INTO BookingSeats (BookingId, SeatId, ShowtimeId)
                                              VALUES (@B,@S,@Show)";
                        foreach (var seatId in seatIds)
                            using (var cmd = new SqlCommand(sSql, con, tx))
                            {
                                cmd.Parameters.AddWithValue("@B", bookingId);
                                cmd.Parameters.AddWithValue("@S", seatId);
                                cmd.Parameters.AddWithValue("@Show", booking.ShowtimeId);
                                cmd.ExecuteNonQuery();
                            }

                        // 3) Payment
                        const string pSql = @"INSERT INTO Payments
                            (BookingId, CardholderName, CardLast4, Subtotal, BookingFee, Vat, Total, PaymentStatus)
                            VALUES (@B,@Name,@Last4,@Sub,@Fee,@Vat,@Tot,@PStatus)";
                        using (var cmd = new SqlCommand(pSql, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@B", bookingId);
                            cmd.Parameters.AddWithValue("@Name", payment.CardholderName);
                            cmd.Parameters.AddWithValue("@Last4", payment.CardLast4);
                            cmd.Parameters.AddWithValue("@Sub", payment.Subtotal);
                            cmd.Parameters.AddWithValue("@Fee", payment.BookingFee);
                            cmd.Parameters.AddWithValue("@Vat", payment.Vat);
                            cmd.Parameters.AddWithValue("@Tot", payment.Total);
                            cmd.Parameters.AddWithValue("@PStatus", payment.PaymentStatus ?? "Paid");
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return bookingId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;   // BLL translates unique-violation into a friendly message
                    }
                }
            }
        }

        public List<Booking> GetByUser(int userId)
        {
            const string sql = @"SELECT b.BookingId, b.BookingReference, b.UserId, b.ShowtimeId,
                                        b.BookingDate, b.Status, b.TotalAmount,
                                        m.Title AS MovieTitle, st.ShowDate, st.ShowTime, st.Format,
                                        h.Name AS HallName
                                 FROM Bookings b
                                 JOIN Showtimes st ON st.ShowtimeId = b.ShowtimeId
                                 JOIN Movies m ON m.MovieId = st.MovieId
                                 JOIN CinemaHalls h ON h.HallId = st.HallId
                                 WHERE b.UserId = @UserId
                                 ORDER BY b.BookingDate DESC";
            var list = new List<Booking>();
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Booking
                        {
                            BookingId = DbHelper.GetInt(r, "BookingId"),
                            BookingReference = DbHelper.GetString(r, "BookingReference"),
                            UserId = DbHelper.GetInt(r, "UserId"),
                            ShowtimeId = DbHelper.GetInt(r, "ShowtimeId"),
                            BookingDate = DbHelper.GetDateTime(r, "BookingDate"),
                            Status = DbHelper.GetString(r, "Status"),
                            TotalAmount = DbHelper.GetDecimal(r, "TotalAmount"),
                            MovieTitle = DbHelper.GetString(r, "MovieTitle"),
                            ShowDate = DbHelper.GetDateTime(r, "ShowDate"),
                            ShowTime = DbHelper.GetTimeSpan(r, "ShowTime"),
                            Format = DbHelper.GetString(r, "Format"),
                            HallName = DbHelper.GetString(r, "HallName")
                        });
                    }
                }
            }

            // Populate seat labels for each booking (second pass; reader is closed).
            foreach (var b in list)
                b.SeatLabels = GetSeatLabels(b.BookingId);

            return list;
        }

        private List<string> GetSeatLabels(int bookingId)
        {
            const string sql = @"SELECT s.RowLabel, s.SeatNumber
                                 FROM BookingSeats bs
                                 JOIN Seats s ON s.SeatId = bs.SeatId
                                 WHERE bs.BookingId = @B
                                 ORDER BY s.RowLabel, s.SeatNumber";
            var labels = new List<string>();
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@B", bookingId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        labels.Add(DbHelper.GetString(r, "RowLabel") + DbHelper.GetInt(r, "SeatNumber"));
            }
            return labels;
        }

        public Booking GetById(int bookingId)
        {
            const string sql = @"SELECT b.BookingId, b.BookingReference, b.UserId, b.ShowtimeId,
                                        b.BookingDate, b.Status, b.TotalAmount,
                                        st.ShowDate, st.ShowTime
                                 FROM Bookings b
                                 JOIN Showtimes st ON st.ShowtimeId = b.ShowtimeId
                                 WHERE b.BookingId = @Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", bookingId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new Booking
                    {
                        BookingId = DbHelper.GetInt(r, "BookingId"),
                        BookingReference = DbHelper.GetString(r, "BookingReference"),
                        UserId = DbHelper.GetInt(r, "UserId"),
                        ShowtimeId = DbHelper.GetInt(r, "ShowtimeId"),
                        BookingDate = DbHelper.GetDateTime(r, "BookingDate"),
                        Status = DbHelper.GetString(r, "Status"),
                        TotalAmount = DbHelper.GetDecimal(r, "TotalAmount"),
                        ShowDate = DbHelper.GetDateTime(r, "ShowDate"),
                        ShowTime = DbHelper.GetTimeSpan(r, "ShowTime")
                    };
                }
            }
        }

        public List<int> GetBookedSeatIds(int showtimeId)
        {
            const string sql = "SELECT SeatId FROM BookingSeats WHERE ShowtimeId = @Show";
            var ids = new List<int>();
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Show", showtimeId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ids.Add(r.GetInt32(0));
            }
            return ids;
        }

        public void UpdateStatus(int bookingId, string status)
        {
            const string sql = "UPDATE Bookings SET Status=@Status WHERE BookingId=@Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Id", bookingId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Cancel(int bookingId)
        {
            // Release the seats AND flag the booking in a single transaction so the
            // freed seats become bookable again (the UNIQUE(ShowtimeId, SeatId) guard
            // would otherwise keep them permanently reserved).
            using (var con = DbHelper.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        using (var c1 = new SqlCommand("DELETE FROM BookingSeats WHERE BookingId=@Id", con, tx))
                        {
                            c1.Parameters.AddWithValue("@Id", bookingId);
                            c1.ExecuteNonQuery();
                        }
                        using (var c2 = new SqlCommand("UPDATE Bookings SET Status='Cancelled' WHERE BookingId=@Id", con, tx))
                        {
                            c2.Parameters.AddWithValue("@Id", bookingId);
                            c2.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }
    }
}
