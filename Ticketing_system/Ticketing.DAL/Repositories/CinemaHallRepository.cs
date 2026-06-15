using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Ticketing.DAL.Infrastructure;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.DAL.Repositories
{
    public class CinemaHallRepository : ICinemaHallRepository
    {
        public List<CinemaHall> GetAll()
        {
            const string sql = @"SELECT HallId, Name, NumberOfRows, SeatsPerRow, VipRowsDefinition,
                                        Capacity, Features, CreatedAt
                                 FROM CinemaHalls ORDER BY Name";
            var list = new List<CinemaHall>();
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(MapHall(r));
            }
            return list;
        }

        public CinemaHall GetById(int hallId)
        {
            const string sql = @"SELECT HallId, Name, NumberOfRows, SeatsPerRow, VipRowsDefinition,
                                        Capacity, Features, CreatedAt
                                 FROM CinemaHalls WHERE HallId = @Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", hallId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? MapHall(r) : null;
            }
        }

        public int Insert(CinemaHall h)
        {
            const string sql = @"INSERT INTO CinemaHalls (Name, NumberOfRows, SeatsPerRow, VipRowsDefinition, Features)
                                 VALUES (@Name,@Rows,@SeatsPerRow,@Vip,@Features);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Name", h.Name);
                cmd.Parameters.AddWithValue("@Rows", h.NumberOfRows);
                cmd.Parameters.AddWithValue("@SeatsPerRow", h.SeatsPerRow);
                cmd.Parameters.AddWithValue("@Vip", DbHelper.ToDb(h.VipRowsDefinition));
                cmd.Parameters.AddWithValue("@Features", DbHelper.ToDb(h.Features));
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(CinemaHall h)
        {
            const string sql = @"UPDATE CinemaHalls
                                 SET Name=@Name, NumberOfRows=@Rows, SeatsPerRow=@SeatsPerRow,
                                     VipRowsDefinition=@Vip, Features=@Features
                                 WHERE HallId=@Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Name", h.Name);
                cmd.Parameters.AddWithValue("@Rows", h.NumberOfRows);
                cmd.Parameters.AddWithValue("@SeatsPerRow", h.SeatsPerRow);
                cmd.Parameters.AddWithValue("@Vip", DbHelper.ToDb(h.VipRowsDefinition));
                cmd.Parameters.AddWithValue("@Features", DbHelper.ToDb(h.Features));
                cmd.Parameters.AddWithValue("@Id", h.HallId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteSeats(int hallId)
        {
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Seats WHERE HallId=@Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", hallId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public int CountShowtimes(int hallId)
        {
            const string sql = "SELECT COUNT(*) FROM Showtimes WHERE HallId=@Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", hallId);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void InsertSeats(List<Seat> seats)
        {
            if (seats == null || seats.Count == 0) return;
            const string sql = @"INSERT INTO Seats (HallId, RowLabel, SeatNumber, SeatType)
                                 VALUES (@HallId,@Row,@Num,@Type)";
            using (var con = DbHelper.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        foreach (var s in seats)
                            using (var cmd = new SqlCommand(sql, con, tx))
                            {
                                cmd.Parameters.AddWithValue("@HallId", s.HallId);
                                cmd.Parameters.AddWithValue("@Row", s.RowLabel);
                                cmd.Parameters.AddWithValue("@Num", s.SeatNumber);
                                cmd.Parameters.AddWithValue("@Type", s.SeatType);
                                cmd.ExecuteNonQuery();
                            }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public List<Seat> GetSeatsByHall(int hallId)
        {
            const string sql = @"SELECT SeatId, HallId, RowLabel, SeatNumber, SeatType
                                 FROM Seats WHERE HallId = @Id ORDER BY RowLabel, SeatNumber";
            var list = new List<Seat>();
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", hallId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(MapSeat(r));
            }
            return list;
        }

        public List<Seat> GetSeatsByIds(List<int> seatIds)
        {
            var list = new List<Seat>();
            if (seatIds == null || seatIds.Count == 0) return list;

            // Build a parameterized IN clause: (@p0,@p1,...)
            var paramNames = seatIds.Select((id, i) => "@p" + i).ToArray();
            string sql = @"SELECT SeatId, HallId, RowLabel, SeatNumber, SeatType
                           FROM Seats WHERE SeatId IN (" + string.Join(",", paramNames) + ")";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                for (int i = 0; i < seatIds.Count; i++)
                    cmd.Parameters.AddWithValue(paramNames[i], seatIds[i]);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(MapSeat(r));
            }
            return list;
        }

        public void Delete(int hallId)
        {
            using (var con = DbHelper.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        using (var c1 = new SqlCommand("DELETE FROM Seats WHERE HallId=@Id", con, tx))
                        { c1.Parameters.AddWithValue("@Id", hallId); c1.ExecuteNonQuery(); }
                        using (var c2 = new SqlCommand("DELETE FROM CinemaHalls WHERE HallId=@Id", con, tx))
                        { c2.Parameters.AddWithValue("@Id", hallId); c2.ExecuteNonQuery(); }
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        private static CinemaHall MapHall(SqlDataReader r)
        {
            return new CinemaHall
            {
                HallId = DbHelper.GetInt(r, "HallId"),
                Name = DbHelper.GetString(r, "Name"),
                NumberOfRows = DbHelper.GetInt(r, "NumberOfRows"),
                SeatsPerRow = DbHelper.GetInt(r, "SeatsPerRow"),
                VipRowsDefinition = DbHelper.GetString(r, "VipRowsDefinition"),
                Capacity = DbHelper.GetInt(r, "Capacity"),
                Features = DbHelper.GetString(r, "Features"),
                CreatedAt = DbHelper.GetDateTime(r, "CreatedAt")
            };
        }

        private static Seat MapSeat(SqlDataReader r)
        {
            return new Seat
            {
                SeatId = DbHelper.GetInt(r, "SeatId"),
                HallId = DbHelper.GetInt(r, "HallId"),
                RowLabel = DbHelper.GetString(r, "RowLabel"),
                SeatNumber = DbHelper.GetInt(r, "SeatNumber"),
                SeatType = DbHelper.GetString(r, "SeatType")
            };
        }
    }
}
