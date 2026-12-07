namespace ScheduleNow
{
    partial class ReportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnTypesByMonth = new System.Windows.Forms.Button();
            this.btnConsultantSchedule = new System.Windows.Forms.Button();
            this.btnAppointmentsByCustomer = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.dgvReports = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.SuspendLayout();
            // 
            // btnTypesByMonth
            // 
            this.btnTypesByMonth.Location = new System.Drawing.Point(60, 157);
            this.btnTypesByMonth.Name = "btnTypesByMonth";
            this.btnTypesByMonth.Size = new System.Drawing.Size(183, 23);
            this.btnTypesByMonth.TabIndex = 0;
            this.btnTypesByMonth.Text = "Appointment Types By Month";
            this.btnTypesByMonth.UseVisualStyleBackColor = true;
            this.btnTypesByMonth.Click += new System.EventHandler(this.btnTypesByMonth_Click);
            // 
            // btnConsultantSchedule
            // 
            this.btnConsultantSchedule.Location = new System.Drawing.Point(60, 232);
            this.btnConsultantSchedule.Name = "btnConsultantSchedule";
            this.btnConsultantSchedule.Size = new System.Drawing.Size(183, 23);
            this.btnConsultantSchedule.TabIndex = 1;
            this.btnConsultantSchedule.Text = "Consultant Schedule";
            this.btnConsultantSchedule.UseVisualStyleBackColor = true;
            this.btnConsultantSchedule.Click += new System.EventHandler(this.btnConsultantSchedule_Click);
            // 
            // btnAppointmentsByCustomer
            // 
            this.btnAppointmentsByCustomer.Location = new System.Drawing.Point(60, 296);
            this.btnAppointmentsByCustomer.Name = "btnAppointmentsByCustomer";
            this.btnAppointmentsByCustomer.Size = new System.Drawing.Size(179, 23);
            this.btnAppointmentsByCustomer.TabIndex = 2;
            this.btnAppointmentsByCustomer.Text = "Appointments by Customer";
            this.btnAppointmentsByCustomer.UseVisualStyleBackColor = true;
            this.btnAppointmentsByCustomer.Click += new System.EventHandler(this.btnAppointmentsByCustomer_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(508, 85);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(83, 25);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Reports";
            // 
            // lblReportTitle
            // 
            this.lblReportTitle.AutoSize = true;
            this.lblReportTitle.Location = new System.Drawing.Point(293, 129);
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.Size = new System.Drawing.Size(81, 13);
            this.lblReportTitle.TabIndex = 4;
            this.lblReportTitle.Text = "Select a Report";
            // 
            // dgvReports
            // 
            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.AllowUserToDeleteRows = false;
            this.dgvReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReports.Location = new System.Drawing.Point(296, 157);
            this.dgvReports.MultiSelect = false;
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.ReadOnly = true;
            this.dgvReports.RowHeadersVisible = false;
            this.dgvReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReports.Size = new System.Drawing.Size(592, 251);
            this.dgvReports.TabIndex = 5;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(296, 433);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 561);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dgvReports);
            this.Controls.Add(this.lblReportTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnAppointmentsByCustomer);
            this.Controls.Add(this.btnConsultantSchedule);
            this.Controls.Add(this.btnTypesByMonth);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ScheduleNow - Reports";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTypesByMonth;
        private System.Windows.Forms.Button btnConsultantSchedule;
        private System.Windows.Forms.Button btnAppointmentsByCustomer;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.DataGridView dgvReports;
        private System.Windows.Forms.Button btnBack;
    }
}