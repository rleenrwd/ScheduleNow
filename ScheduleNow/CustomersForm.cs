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

namespace ScheduleNow
{
    public partial class CustomersForm : Form
    {
        public CustomersForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                dgvCustomers.DataSource = CustomerRepo.GetCustomers();
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to load customers: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (CustomerForm form = new CustomerForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCustomers();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            DataGridViewRow row = dgvCustomers.SelectedRows[0];

            using (CustomerForm form = new CustomerForm(
                Convert.ToInt32(row.Cells["customerId"].Value),
                Convert.ToString(row.Cells["customerName"].Value),
                Convert.ToString(row.Cells["address"].Value),
                Convert.ToString(row.Cells["address2"].Value),
                Convert.ToString(row.Cells["city"].Value),
                Convert.ToString(row.Cells["country"].Value),
                Convert.ToString(row.Cells["postalCode"].Value),
                Convert.ToString(row.Cells["phone"].Value)))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCustomers();
                }
            }


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int customerId = Convert.ToInt32(dgvCustomers.SelectedRows[0].Cells["customerId"].Value);
                CustomerRepo.DeleteCustomer(customerId);
                MessageBox.Show("Customer deleted successfully.");
                LoadCustomers();
            } catch (Exception ex)
            {
                MessageBox.Show("Unable to delete the customer: " + ex.Message);
            }
        }
    }
}
