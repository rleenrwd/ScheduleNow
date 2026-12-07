using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScheduleNow.Data;
using ScheduleNow.Helpers;

namespace ScheduleNow
{
    public partial class CalendarForm : Form
    {
        public CalendarForm()
        {
            InitializeComponent();
            LoadAppointments(calAppointments.SelectionStart);
        }

        private void LoadAppointments(DateTime selectedDate)
        {
            try
            {
                lblSelectedDate.Text = $"Selected Date: {selectedDate:MM/dd/yyyy}";

                DataTable appointments = AppointmentRepo.GetAppointmentsByDate(selectedDate);

                foreach (DataRow row in appointments.Rows)
                {
                    row["start"] = TimeZoneHelper.ToLocal(Convert.ToDateTime(row["start"]));

                    row["end"] = TimeZoneHelper.ToLocal(Convert.ToDateTime(row["end"]));
                }

                dgvAppointments.DataSource = appointments;
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to load appointments: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void calAppointments_DateChanged(object sender, DateRangeEventArgs e)
        {
            LoadAppointments(e.Start);
        }
    }
}
