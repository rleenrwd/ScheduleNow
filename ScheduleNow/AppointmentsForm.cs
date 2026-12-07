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
    public partial class AppointmentsForm : Form
    {
        public AppointmentsForm()
        {
            InitializeComponent();
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            try
            {
                DataTable appointments = AppointmentRepo.GetAppointments();

                foreach(DataRow row in appointments.Rows)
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (AppointmentForm form = new AppointmentForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadAppointments();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment.");
                return;
            }

            DataGridViewRow row = dgvAppointments.SelectedRows[0];

            using (AppointmentForm form = new AppointmentForm(
                Convert.ToInt32(row.Cells["appointmentId"].Value),
                Convert.ToInt32(row.Cells["customerId"].Value),
                Convert.ToString(row.Cells["type"].Value),
                Convert.ToDateTime(row.Cells["start"].Value),
                Convert.ToDateTime(row.Cells["end"].Value)))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadAppointments();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this appointment?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            } try
            {
                int appointmentId = Convert.ToInt32(dgvAppointments.SelectedRows[0].Cells["appointmentId"].Value);

                AppointmentRepo.DeleteAppointment(appointmentId);

                MessageBox.Show("Appointment deleted successfully.");

                LoadAppointments();
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to delete appointment: " + ex.Message);
            }
        }
    }
}
