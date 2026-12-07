using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using ScheduleNow.Helpers;

namespace ScheduleNow.Data
{
    public static class AppointmentRepo
    {
        public static DataTable GetAppointments()
        {
            string query = @"SELECT
                a.appointmentId,
                a.customerId,
                c.customerName,
                a.userId,
                u.userName,
                a.type,
                a.start,
                a.end
                FROM appointment a
                JOIN customer c ON a.customerId = c.customerId
                JOIN user u ON a.userId = u.userId";

            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                {
                    DataTable appointments = new DataTable();
                    adapter.Fill(appointments);

                    return appointments;
                }
            }
        }


        public static bool HasOverlappingAppointment(DateTime startUtc, DateTime endUtc, int? appointmentId = null)
        {
            string query = @"SELECT COUNT(*) FROM appointment WHERE start < @end AND end > @start AND (@appointmentId IS NULL OR appointmentId != @appointmentId)";

            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@start", startUtc);
                    command.Parameters.AddWithValue("@end", endUtc);
                    command.Parameters.AddWithValue("@appointmentId", (object)appointmentId ?? DBNull.Value);

                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        public static void AddAppointment(int customerId, string type, DateTime startUtc, DateTime endUtc)
        {
            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"INSERT INTO appointment(customerId, userId, title, description, location, contact, type, url, start, end, createDate, createdBy, lastUpdate, lastUpdateBy)
                    VALUES (@customerId, @userId, @title, 'N/A', 'N/A', 'N/A', @type, 'N/A', @start, @end, UTC_TIMESTAMP(), @username, UTC_TIMESTAMP(), @username)";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@customerId", customerId);
                    command.Parameters.AddWithValue("@userId", UserSession.UserId);
                    command.Parameters.AddWithValue("@title", type);
                    command.Parameters.AddWithValue("@type", type);
                    command.Parameters.AddWithValue("@start", startUtc);
                    command.Parameters.AddWithValue("@end", endUtc);
                    command.Parameters.AddWithValue("@username", UserSession.Username);

                    command.ExecuteNonQuery();

                }
            }
        }


        public static DataTable GetAppointmentsByDate(DateTime localDate)
        {
            DateTime startUtc = TimeZoneHelper.ToUtc(localDate.Date);
            DateTime endUtc = TimeZoneHelper.ToUtc(localDate.Date.AddDays(1));

            string query = @"SELECT 
                    a.appointmentId,
                    c.customerName,
                    u.userName,
                    a.type,
                    a.start,
                    a.end
                    FROM appointment a
                    JOIN customer c ON a.customerId = c.customerId
                    JOIN user u ON a.userId = u.userId
                    WHERE a.start >= @start
                    AND a.start < @end
                    ORDER BY a.start";

            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@start", startUtc);
                    command.Parameters.AddWithValue("@end", endUtc);

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        DataTable appointments = new DataTable();
                        adapter.Fill(appointments);
                        return appointments;
                    }
                }
            }
        }

        public static DataTable GetUpcomingAppointments(int userId)
        {
            DateTime nowUtc = DateTime.UtcNow;
            DateTime fifteenMinutesLater = nowUtc.AddMinutes(15);

            string query = @"SELECT a.appointmentId, c.customerName, a.type, a.start FROM appointment a JOIN customer c ON a.customerId = c.customerId 
                            WHERE a.userId = @userId AND a.start >= @now AND a.start <= @upcoming ORDER BY a.start";

            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    command.Parameters.AddWithValue("@now", nowUtc);
                    command.Parameters.AddWithValue("@upcoming", fifteenMinutesLater);
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        DataTable appointments = new DataTable();
                        adapter.Fill(appointments);
                        return appointments;
                    }
                }
            }
        }


        public static void UpdateAppointment(int appointmentId, int customerId, string type, DateTime startUtc, DateTime endUtc)
        {
            using (MySqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"UPDATE appointment SET customerId = @customerId, title = @type, type = @type, start = @start, end = @end, lastUpdate = UTC_TIMESTAMP(), lastUpdateBy = @username
                                WHERE appointmentId = @appointmentId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@appointmentId", appointmentId);
                    command.Parameters.AddWithValue("@customerId", customerId);
                    command.Parameters.AddWithValue("@type", type);
                    command.Parameters.AddWithValue("@start", startUtc);
                    command.Parameters.AddWithValue("@end", endUtc);
                    command.Parameters.AddWithValue("@username", UserSession.Username);

                    command.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteAppointment(int appointmentId)
        {
            using (MySqlConnection connection = DatabaseConnection.GetConnection()) {
                connection.Open();

                string query = @"DELETE FROM appointment WHERE appointmentId = @appointmentId";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@appointmentId", appointmentId);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
