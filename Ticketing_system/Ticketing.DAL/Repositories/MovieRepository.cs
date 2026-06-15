using System.Collections.Generic;
using System.Data.SqlClient;
using Ticketing.DAL.Infrastructure;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.DAL.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private const string SelectColumns =
            @"MovieId, Title, Genre, DurationMinutes, Rating, ReleaseDate, Synopsis,
              PosterPath, Status, IsVisible, IsFeatured, CreatedAt";

        public List<Movie> GetAll()
        {
            string sql = "SELECT " + SelectColumns + " FROM Movies ORDER BY CreatedAt DESC";
            return Query(sql, null);
        }

        public List<Movie> GetVisible(string status, string genre)
        {
            string sql = "SELECT " + SelectColumns + @" FROM Movies
                          WHERE IsVisible = 1
                            AND (@Status IS NULL OR Status = @Status)
                            AND (@Genre IS NULL OR Genre = @Genre)
                          ORDER BY IsFeatured DESC, CreatedAt DESC";
            return Query(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Status", DbHelper.ToDb(status));
                cmd.Parameters.AddWithValue("@Genre", DbHelper.ToDb(genre));
            });
        }

        public Movie GetById(int movieId)
        {
            string sql = "SELECT " + SelectColumns + " FROM Movies WHERE MovieId = @Id";
            var list = Query(sql, cmd => cmd.Parameters.AddWithValue("@Id", movieId));
            return list.Count > 0 ? list[0] : null;
        }

        public int Insert(Movie m)
        {
            const string sql = @"INSERT INTO Movies
                (Title, Genre, DurationMinutes, Rating, ReleaseDate, Synopsis, PosterPath, Status, IsVisible, IsFeatured)
                VALUES (@Title,@Genre,@Duration,@Rating,@Release,@Synopsis,@Poster,@Status,@Visible,@Featured);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddMovieParams(cmd, m);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Movie m)
        {
            const string sql = @"UPDATE Movies SET
                Title=@Title, Genre=@Genre, DurationMinutes=@Duration, Rating=@Rating,
                ReleaseDate=@Release, Synopsis=@Synopsis, PosterPath=@Poster,
                Status=@Status, IsVisible=@Visible, IsFeatured=@Featured
                WHERE MovieId=@Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddMovieParams(cmd, m);
                cmd.Parameters.AddWithValue("@Id", m.MovieId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int movieId)
        {
            const string sql = "DELETE FROM Movies WHERE MovieId = @Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", movieId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddMovieParams(SqlCommand cmd, Movie m)
        {
            cmd.Parameters.AddWithValue("@Title", m.Title);
            cmd.Parameters.AddWithValue("@Genre", DbHelper.ToDb(m.Genre));
            cmd.Parameters.AddWithValue("@Duration", DbHelper.ToDb(m.DurationMinutes));
            cmd.Parameters.AddWithValue("@Rating", DbHelper.ToDb(m.Rating));
            cmd.Parameters.AddWithValue("@Release", DbHelper.ToDb(m.ReleaseDate));
            cmd.Parameters.AddWithValue("@Synopsis", DbHelper.ToDb(m.Synopsis));
            cmd.Parameters.AddWithValue("@Poster", DbHelper.ToDb(m.PosterPath));
            cmd.Parameters.AddWithValue("@Status", DbHelper.ToDb(m.Status));
            cmd.Parameters.AddWithValue("@Visible", m.IsVisible);
            cmd.Parameters.AddWithValue("@Featured", m.IsFeatured);
        }

        private static List<Movie> Query(string sql, System.Action<SqlCommand> bind)
        {
            var list = new List<Movie>();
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

        private static Movie Map(SqlDataReader r)
        {
            return new Movie
            {
                MovieId = DbHelper.GetInt(r, "MovieId"),
                Title = DbHelper.GetString(r, "Title"),
                Genre = DbHelper.GetString(r, "Genre"),
                DurationMinutes = DbHelper.GetNullableInt(r, "DurationMinutes"),
                Rating = DbHelper.GetNullableDecimal(r, "Rating"),
                ReleaseDate = DbHelper.GetNullableDateTime(r, "ReleaseDate"),
                Synopsis = DbHelper.GetString(r, "Synopsis"),
                PosterPath = DbHelper.GetString(r, "PosterPath"),
                Status = DbHelper.GetString(r, "Status"),
                IsVisible = DbHelper.GetBool(r, "IsVisible"),
                IsFeatured = DbHelper.GetBool(r, "IsFeatured"),
                CreatedAt = DbHelper.GetDateTime(r, "CreatedAt")
            };
        }
    }
}
