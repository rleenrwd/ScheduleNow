using System;
using System.IO;

namespace ScheduleNow.Helpers
{
    public static class LoginHistory
    {
        public static void RecordLogin(string username)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Login_History.txt");
            using(FileStream output = new FileStream(path, FileMode.Append, FileAccess.Write))
            {
                using (StreamWriter fileWriter = new StreamWriter(output))
                {
                    fileWriter.WriteLine($"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC - {username}");
                }
            }
        }
    }
}