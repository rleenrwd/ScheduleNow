using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScheduleNow.Services;

namespace ScheduleNow
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnTypesByMonth_Click(object sender, EventArgs e)
        {
            try { 
                lblReportTitle.Text = "Appointment Types by Month";
                dgvReports.DataSource = ReportService.GetAppointmentTypesByMonth();
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to generate report: " + ex.Message);
            }
        }

        private void btnConsultantSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                lblReportTitle.Text = "Consultant Schedule";
                dgvReports.DataSource = ReportService.GetConsultantSchedule();
            } catch(Exception ex)
            {
                MessageBox.Show("Unable to generate report: " + ex.Message);
            }
        }

        private void btnAppointmentsByCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                lblReportTitle.Text = "Appointments by Customer";
                dgvReports.DataSource = ReportService.GetAppointmentsByCustomer();
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to generate report: " + ex.Message);
            }
        }
    }
}
