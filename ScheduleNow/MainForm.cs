using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScheduleNow
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            using (CustomersForm customersForm = new CustomersForm())
            {
                customersForm.ShowDialog();
            }
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            using (AppointmentsForm form = new AppointmentsForm())
            {
                form.ShowDialog();
            }
        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            using (CalendarForm form = new CalendarForm())
            {
                form.ShowDialog();
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (ReportsForm form = new ReportsForm())
            {
                form.ShowDialog();
            }
        }
    }
}
