using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Ticketing.DAL.Infrastructure;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.DAL.Repositories
{
    public class ShowtimeRepository : IShowtimeRepository
    {
        private const string SelectJoin =
            @"SELECT st.ShowtimeId, st.MovieId, st.HallId, st.ShowDate, st.ShowTime, st.Format,
                     st.BasePrice, st.VipPrice, m.Title AS MovieTitle, h.Name AS HallName
              FROM Showtimes st
              JOIN Movies m ON m.MovieId = st.MovieId
              JOIN CinemaHalls h ON h.HallId = st.HallId ";

        public List<Showtime> GetByMovie(int movieId)
        {
            string sql = SelectJoin + "WHERE st.MovieId=@Movie ORDER BY st.ShowDate, st.ShowTime";
            return Query(sql, cmd => cmd.Parameters.AddWithValue("@Movie", movieId));
        }

        public List<Showtime> GetByMovieAndDate(int movieId, DateTime date)
        {
            string sql = SelectJoin +
                "WHERE st.MovieId=@Movie AND st.ShowDate=@Date ORDER BY st.ShowTime";
            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Movie", movieId);
                cmd.Parameters.AddWithValue("@Date", date.Date);
            });
        }

        public Showtime GetById(int showtimeId)
        {
            string sql = SelectJoin + "WHERE st.ShowtimeId=@Id";
            var list = Query(sql, cmd => cmd.Parameters.AddWithValue("@Id", showtimeId));
            return list.Count > 0 ? list[0] : null;
        }

        public int Insert(Showtime s)
        {
            const string sql = @"INSERT INTO Showtimes (MovieId, HallId, ShowDate, ShowTime, Format, BasePrice, VipPrice)
                                 VALUES (@Movie,@Hall,@Date,@Time,@Format,@Base,@Vip);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Movie", s.MovieId);
                cmd.Parameters.AddWithValue("@Hall", s.HallId);
                cmd.Parameters.AddWithValue("@Date", s.ShowDate.Date);
                cmd.Parameters.AddWithValue("@Time", s.ShowTime);
                cmd.Parameters.AddWithValue("@Format", DbHelper.ToDb(s.Format));
                cmd.Parameters.AddWithValue("@Base", s.BasePrice);
                cmd.Parameters.AddWithValue("@Vip", s.VipPrice);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Delete(int showtimeId)
        {
            const string sql = "DELETE FROM Showtimes WHERE ShowtimeId=@Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", showtimeId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<int> GetDistinctHallIdsForMovie(int movieId)
        {
            const string sql = @"SELECT DISTINCT HallId FROM Showtimes
                                 WHERE MovieId=@Movie ORDER BY HallId";
            var list = new List<int>();
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Movie", movieId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Convert.ToInt32(r["HallId"]));
            }
            return list;
        }

        public bool HasBookings(int showtimeId)
        {
            const string sql = @"SELECT COUNT(1) FROM Bookings WHERE ShowtimeId=@Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", showtimeId);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static List<Showtime> Query(string sql, Action<SqlCommand> bind)
        {
            var list = new List<Showtime>();
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (bind != null) bind(cmd);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        private static Showtime Map(SqlDataReader r)
        {
            return new Showtime
            {
                ShowtimeId = DbHelper.GetInt(r, "ShowtimeId"),
                MovieId = DbHelper.GetInt(r, "MovieId"),
                HallId = DbHelper.GetInt(r, "HallId"),
                ShowDate = DbHelper.GetDateTime(r, "ShowDate"),
                ShowTime = DbHelper.GetTimeSpan(r, "ShowTime"),
                Format = DbHelper.GetString(r, "Format"),
                BasePrice = DbHelper.GetDecimal(r, "BasePrice"),
                VipPrice = DbHelper.GetDecimal(r, "VipPrice"),
                MovieTitle = DbHelper.GetString(r, "MovieTitle"),
                HallName = DbHelper.GetString(r, "HallName")
            };
        }
    }
}
