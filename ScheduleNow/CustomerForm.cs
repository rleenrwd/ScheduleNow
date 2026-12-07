using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using ScheduleNow.Data;

namespace ScheduleNow
{
    public partial class CustomerForm : Form
    {
        private int? customerId;
        public CustomerForm()
        {
            InitializeComponent();
        }

        public CustomerForm(
            int customerId,
            string customerName,
            string address,
            string address2,
            string city,
            string country,
            string postalCode,
            string  phone) : this()
        {
            this.customerId = customerId;
            lblTitle.Text = "Update Customer";
            txtName.Text = customerName;
            txtAddress.Text = address;
            txtAddress2.Text = address2;
            txtCity.Text = city;
            txtCountry.Text = country;
            txtPostalCode.Text = postalCode;
            txtPhone.Text = phone;
        }

        private bool ValidateInput()
        {
            txtName.Text = txtName.Text.Trim();
            txtAddress.Text = txtAddress.Text.Trim();
            txtAddress2.Text = txtAddress2.Text.Trim();
            txtCity.Text = txtCity.Text.Trim();
            txtCountry.Text = txtCountry.Text.Trim();
            txtPostalCode.Text = txtPostalCode.Text.Trim();
            txtPhone.Text = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtCity.Text) ||
                string.IsNullOrWhiteSpace(txtCountry.Text) ||
                string.IsNullOrWhiteSpace(txtPostalCode.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please complete all required fields.");
                return false;
            }

            if(!Regex.IsMatch(txtPhone.Text, @"^[0-9-]+$"))
            {
                MessageBox.Show("Phone number must contain only digits and dashes.");
                return false;
            }

            return true;
        }

     

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!ValidateInput())
            {
                return;
            }
            

            try
            {
                if (customerId == null)
                {
                    CustomerRepo.AddCustomer(txtName.Text, txtAddress.Text, txtAddress2.Text, txtCity.Text, txtCountry.Text, txtPostalCode.Text, txtPhone.Text);
                    MessageBox.Show("Customer added successfully.");
                } else
                {
                    CustomerRepo.UpdateCustomer(customerId.Value, txtName.Text, txtAddress.Text, txtAddress2.Text, txtCity.Text, txtCountry.Text, txtPostalCode.Text, txtPhone.Text);
                    MessageBox.Show("Customer updated successfully.");
                }
                DialogResult = DialogResult.OK;

            } catch (Exception ex)
            {
                MessageBox.Show("Unable to save customer: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
