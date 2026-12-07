using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using ScheduleNow.Data;
using ScheduleNow.Helpers;

namespace ScheduleNow.Services
{

    public static class ReportService
    {
        private static DataTable GetLocalAppointments()
        {
            DataTable appointments = AppointmentRepo.GetAppointments();

            foreach(DataRow row in appointments.Rows)
            {
                row["start"] = TimeZoneHelper.ToLocal(Convert.ToDateTime(row["start"]));
                row["end"] = TimeZoneHelper.ToLocal(Convert.ToDateTime(row["end"]));
             }
            return appointments;
        }


        public static object GetAppointmentTypesByMonth()
        {
            DataTable appointments = GetLocalAppointments();

            return appointments.AsEnumerable().GroupBy(row => new
            {
                Year = row.Field<DateTime>("start").Year,
                Month = row.Field<DateTime>("start").Month,
                Type = row.Field<string>("type")
            }).Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                group.Key.Type,
                Count = group.Count()
            }).OrderBy(row => row.Year).ThenBy(row => row.Month).ThenBy(row => row.Type).ToList();
        }


        public static object GetConsultantSchedule()
        {
            DataTable appointments = GetLocalAppointments();

            return appointments.AsEnumerable().Select(row => new
            {
                Consultant = row.Field<string>("userName"),
                Customer = row.Field<string>("customerName"),
                Type = row.Field<string>("type"),
                Start = row.Field<DateTime>("start"),
                End = row.Field<DateTime>("end")
            }).OrderBy(row => row.Consultant).ThenBy(row => row.Start).ToList();
        }


        public static object GetAppointmentsByCustomer()
        {
            DataTable appointments = GetLocalAppointments();

            return appointments.AsEnumerable().GroupBy(row => new
            {
                CustomerId = row.Field<int>("customerId"),
                Customer = row.Field<string>("customerName")
            }).Select(group => new
            {
                group.Key.Customer,
                Count = group.Count()
            }).OrderByDescending(row => row.Count).ThenBy(row => row.Customer).ToList();
        }
    }
}
