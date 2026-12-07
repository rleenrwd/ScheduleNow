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
    public partial class AppointmentForm : Form
    {
        private int? appointmentId;
        public AppointmentForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        public AppointmentForm(int appointmentId, int customerId, string type, DateTime startLocal, DateTime endLocal) : this()
        {
            this.appointmentId = appointmentId;

            lblTitle.Text = "Update Appointment";
            cmbCustomer.SelectedValue = customerId;
            txtType.Text = type;
            dtpStart.Value = startLocal;
            dtpEnd.Value = endLocal;
        }

        private void LoadCustomers()
        {
            try
            {
                cmbCustomer.DataSource = CustomerRepo.GetCustomers();
                cmbCustomer.DisplayMember = "customerName";
                cmbCustomer.ValueMember = "customerId";
                cmbCustomer.SelectedIndex = -1;
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to load customers: " + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            txtType.Text = txtType.Text.Trim();

            if (cmbCustomer.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a customer.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtType.Text))
            {
                MessageBox.Show("Please enter an appointment type.");
                return false;
            }

            DateTime startUtc = TimeZoneHelper.ToUtc(dtpStart.Value);
            DateTime endUtc = TimeZoneHelper.ToUtc(dtpEnd.Value);

            if (endUtc <= startUtc)
            {
                MessageBox.Show("End time must come after the start time.");
                return false;
            }

            DateTime startEastern = TimeZoneHelper.ToEastern(startUtc);
            DateTime endEastern = TimeZoneHelper.ToEastern(endUtc);

            if (startEastern.DayOfWeek == DayOfWeek.Saturday ||
                startEastern.DayOfWeek == DayOfWeek.Sunday ||
                startEastern.Date != endEastern.Date ||
                startEastern.TimeOfDay < TimeSpan.FromHours(9) ||
                endEastern.TimeOfDay > TimeSpan.FromHours(17)
                )
            {
                MessageBox.Show("Appointments must be within business hours: " + "Monday-Friday, 9am - 5pm Eastern Standard Time.");
                return false;
            }

            if(AppointmentRepo.HasOverlappingAppointment(startUtc, endUtc, appointmentId))
            {
                MessageBox.Show("This appointment overlaps an existing appointment.");
                return false;
            }
            return true;

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if(!ValidateInput())
                {
                    return;
                }

                int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
                DateTime startUtc = TimeZoneHelper.ToUtc(dtpStart.Value);
                DateTime endUtc = TimeZoneHelper.ToUtc(dtpEnd.Value);

                if (appointmentId == null)
                {
                    AppointmentRepo.AddAppointment(customerId, txtType.Text, startUtc, endUtc);

                    MessageBox.Show("Appointment added successfully.");
                } else
                {
                    AppointmentRepo.UpdateAppointment(appointmentId.Value, customerId, txtType.Text, startUtc, endUtc);
                    MessageBox.Show("Appointment updated successfully.");
                }

                DialogResult = DialogResult.OK; 
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to save appointment: " + ex.Message);
            }
        }
    }
}
