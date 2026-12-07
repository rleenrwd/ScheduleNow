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
using MySql.Data.MySqlClient;
using System.Globalization;
using ScheduleNow.Helpers;


namespace ScheduleNow
{
    public partial class LoginForm : Form
    {
        private readonly bool isDutch = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "nl";
        public LoginForm()
        {
            InitializeComponent();
            LocalizeForm();
            DisplayLocation();

           
        }
        private void LocalizeForm()
        {
            if (isDutch) 
            {
                Text = "ScheduleNow - Inloggen";
                lblUsername.Text = "Gebruikersnaam";
                lblPassword.Text = "Wachtwoord";
                btnLogin.Text = "Inloggen";
                btnExit.Text = "Uitgang";
            }
        }

        private void CheckUpcomingAppointments()
        {
            try
            {
                DataTable appointments = AppointmentRepo.GetUpcomingAppointments(UserSession.UserId);

                foreach(DataRow row in appointments.Rows)
                {
                    DateTime startLocal = TimeZoneHelper.ToLocal(Convert.ToDateTime(row["start"]));
                    
                    MessageBox.Show($"You have an appointment within 15 minutes.\n\n" + $"Customer: {row["customerName"]}\n" + $"Type: {row["type"]}\n" +
                        $"Start: {startLocal:MM/dd/yyyy hh:mm tt}", "Upcoming Appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to check upcoming appointments: " + ex.Message);
            }
        }
        private void DisplayLocation()
        {
            TimeZoneInfo localTimezone = TimeZoneInfo.Local;
            string locationLabel = isDutch ? "Locatie: " : "Location: ";
            lblLocation.Text =  locationLabel + localTimezone.DisplayName;
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT userId FROM user WHERE userName = @username AND password = @password AND active = 1";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", txtUsername.Text);
                        command.Parameters.AddWithValue("password", txtPassword.Text);

                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            UserSession.Initialize(Convert.ToInt32(result), txtUsername.Text);
                            LoginHistory.RecordLogin(txtUsername.Text);
                            CheckUpcomingAppointments();

                            Hide();

                            using (MainForm mainForm = new MainForm())
                            {
                                mainForm.ShowDialog();
                            }

                            Close();
                        } else
                        {
                            MessageBox.Show(isDutch ? "Ongeldige gebruikersnaam of wachtwoord." : "Invalid username or password.");
                        }
                    }
                }

            } catch (MySqlException)
            {
                MessageBox.Show(isDutch ? "Databasefout." : "Database error.");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
