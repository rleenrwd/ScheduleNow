using System.Configuration;
using MySql.Data.MySqlClient;

namespace ScheduleNow.Data
{
    public static class DatabaseConnection
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["ScheduleNowDb"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}