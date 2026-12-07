using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleNow.Helpers
{
    public static class UserSession
    {
        public static int UserId { get; private set; }
        public static string Username { get; private set; }
        public static void Initialize(int userId, string username)
        {
            UserId = userId;
            Username = username;
        }
    }
}
