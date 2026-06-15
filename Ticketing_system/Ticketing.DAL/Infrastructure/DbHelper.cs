using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Ticketing.DAL.Infrastructure
{
    /// <summary>
    /// Central connection factory + small ADO.NET reader helpers.
    /// The connection string lives in the startup project's App.config under name "CinePlexDb".
    /// </summary>
    public static class DbHelper
    {
        public static SqlConnection CreateConnection()
        {
            var setting = ConfigurationManager.ConnectionStrings["CinePlexDb"];
            if (setting == null)
                throw new ConfigurationErrorsException(
                    "Connection string 'CinePlexDb' was not found in the application configuration.");
            return new SqlConnection(setting.ConnectionString);
        }

        /// <summary>Converts a CLR value (incl. null / nullable types) to a DB-safe parameter value.</summary>
        public static object ToDb(object value)
        {
            return value ?? (object)DBNull.Value;
        }

        public static string GetString(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? null : r.GetValue(i).ToString();
        }

        public static int GetInt(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0 : Convert.ToInt32(r.GetValue(i));
        }

        public static int? GetNullableInt(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? (int?)null : Convert.ToInt32(r.GetValue(i));
        }

        public static decimal GetDecimal(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? 0m : Convert.ToDecimal(r.GetValue(i));
        }

        public static decimal? GetNullableDecimal(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? (decimal?)null : Convert.ToDecimal(r.GetValue(i));
        }

        public static bool GetBool(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return !r.IsDBNull(i) && Convert.ToBoolean(r.GetValue(i));
        }

        public static DateTime GetDateTime(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? DateTime.MinValue : Convert.ToDateTime(r.GetValue(i));
        }

        public static DateTime? GetNullableDateTime(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? (DateTime?)null : Convert.ToDateTime(r.GetValue(i));
        }

        public static TimeSpan GetTimeSpan(System.Data.IDataRecord r, string col)
        {
            int i = r.GetOrdinal(col);
            return r.IsDBNull(i) ? TimeSpan.Zero : (TimeSpan)r.GetValue(i);
        }
    }
}
