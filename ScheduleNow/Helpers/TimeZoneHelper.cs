using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ScheduleNow.Helpers
{
    public static class TimeZoneHelper
    {
        private static readonly TimeZoneInfo EasternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

        public static DateTime ToUtc(DateTime localTime)
        {
            return localTime.ToUniversalTime();
        }

        public static DateTime ToLocal(DateTime utcTime)
        {
            return DateTime.SpecifyKind(utcTime, DateTimeKind.Utc).ToLocalTime();
        }

        public static DateTime ToEastern(DateTime utcTime)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(utcTime, EasternZone);
        }
    }
}
