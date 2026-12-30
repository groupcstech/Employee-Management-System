namespace UniversityEmployeeSalaryManagment.Forms
{
    partial class SalaryForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEmployeeId = new System.Windows.Forms.Label();
            this.txtEmployeeId = new System.Windows.Forms.TextBox();
            this.lblMonth = new System.Windows.Forms.Label();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.lblGross = new System.Windows.Forms.Label();
            this.txtGrossSalary = new System.Windows.Forms.TextBox();
            this.lblAllowance = new System.Windows.Forms.Label();
            this.txtAllowance = new System.Windows.Forms.TextBox();
            this.lblDeduction = new System.Windows.Forms.Label();
            this.txtDeduction = new System.Windows.Forms.TextBox();
            this.lblNet = new System.Windows.Forms.Label();
            this.txtNetSalary = new System.Windows.Forms.TextBox();
            this.lblPaymentStatus = new System.Windows.Forms.Label();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.dgvSalaries = new System.Windows.Forms.DataGridView();
            this.Calculate = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalaries)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(86)))), ((int)(((byte)(112)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Salary management";
            // 
            // lblEmployeeId
            // 
            this.lblEmployeeId.AutoSize = true;
            this.lblEmployeeId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblEmployeeId.Location = new System.Drawing.Point(35, 85);
            this.lblEmployeeId.Name = "lblEmployeeId";
            this.lblEmployeeId.Size = new System.Drawing.Size(73, 15);
            this.lblEmployeeId.TabIndex = 1;
            this.lblEmployeeId.Text = "Employee ID";
            // 
            // txtEmployeeId
            // 
            this.txtEmployeeId.BackColor = System.Drawing.Color.White;
            this.txtEmployeeId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmployeeId.Location = new System.Drawing.Point(155, 80);
            this.txtEmployeeId.Name = "txtEmployeeId";
            this.txtEmployeeId.Size = new System.Drawing.Size(190, 23);
            this.txtEmployeeId.TabIndex = 2;
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblMonth.Location = new System.Drawing.Point(380, 85);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(43, 15);
            this.lblMonth.TabIndex = 3;
            this.lblMonth.Text = "Month";
            // 
            // cmbMonth
            // 
            this.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMonth.Items.AddRange(new object[] {
            "January",
            "February",
            "March",
            "April",
            "May",
            "June",
            "July",
            "August",
            "September",
            "October",
            "November",
            "December"});
            this.cmbMonth.Location = new System.Drawing.Point(475, 80);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(220, 23);
            this.cmbMonth.TabIndex = 4;
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblYear.Location = new System.Drawing.Point(35, 130);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(29, 15);
            this.lblYear.TabIndex = 5;
            this.lblYear.Text = "Year";
            // 
            // txtYear
            // 
            this.txtYear.BackColor = System.Drawing.Color.White;
            this.txtYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYear.Location = new System.Drawing.Point(155, 125);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(190, 23);
            this.txtYear.TabIndex = 6;
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblGross.Location = new System.Drawing.Point(380, 130);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(69, 15);
            this.lblGross.TabIndex = 7;
            this.lblGross.Text = "Gross salary";
            // 
            // txtGrossSalary
            // 
            this.txtGrossSalary.BackColor = System.Drawing.Color.White;
            this.txtGrossSalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossSalary.Location = new System.Drawing.Point(475, 125);
            this.txtGrossSalary.Name = "txtGrossSalary";
            this.txtGrossSalary.Size = new System.Drawing.Size(220, 23);
            this.txtGrossSalary.TabIndex = 8;
            // 
            // lblAllowance
            // 
            this.lblAllowance.AutoSize = true;
            this.lblAllowance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblAllowance.Location = new System.Drawing.Point(35, 175);
            this.lblAllowance.Name = "lblAllowance";
            this.lblAllowance.Size = new System.Drawing.Size(89, 15);
            this.lblAllowance.TabIndex = 9;
            this.lblAllowance.Text = "Total allowance";
            // 
            // txtAllowance
            // 
            this.txtAllowance.BackColor = System.Drawing.Color.White;
            this.txtAllowance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAllowance.Location = new System.Drawing.Point(155, 170);
            this.txtAllowance.Name = "txtAllowance";
            this.txtAllowance.Size = new System.Drawing.Size(190, 23);
            this.txtAllowance.TabIndex = 10;
            // 
            // lblDeduction
            // 
            this.lblDeduction.AutoSize = true;
            this.lblDeduction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblDeduction.Location = new System.Drawing.Point(380, 175);
            this.lblDeduction.Name = "lblDeduction";
            this.lblDeduction.Size = new System.Drawing.Size(90, 15);
            this.lblDeduction.TabIndex = 11;
            this.lblDeduction.Text = "Total deduction";
            // 
            // txtDeduction
            // 
            this.txtDeduction.BackColor = System.Drawing.Color.White;
            this.txtDeduction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDeduction.Location = new System.Drawing.Point(475, 170);
            this.txtDeduction.Name = "txtDeduction";
            this.txtDeduction.Size = new System.Drawing.Size(220, 23);
            this.txtDeduction.TabIndex = 12;
            // 
            // lblNet
            // 
            this.lblNet.AutoSize = true;
            this.lblNet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblNet.Location = new System.Drawing.Point(35, 220);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(59, 15);
            this.lblNet.TabIndex = 13;
            this.lblNet.Text = "Net salary";
            // 
            // txtNetSalary
            // 
            this.txtNetSalary.BackColor = System.Drawing.Color.White;
            this.txtNetSalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNetSalary.Location = new System.Drawing.Point(155, 215);
            this.txtNetSalary.Name = "txtNetSalary";
            this.txtNetSalary.Size = new System.Drawing.Size(190, 23);
            this.txtNetSalary.TabIndex = 14;
            // 
            // lblPaymentStatus
            // 
            this.lblPaymentStatus.AutoSize = true;
            this.lblPaymentStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblPaymentStatus.Location = new System.Drawing.Point(380, 220);
            this.lblPaymentStatus.Name = "lblPaymentStatus";
            this.lblPaymentStatus.Size = new System.Drawing.Size(88, 15);
            this.lblPaymentStatus.TabIndex = 15;
            this.lblPaymentStatus.Text = "Payment status";
            // 
            // cmbPaymentStatus
            // 
            this.cmbPaymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentStatus.Items.AddRange(new object[] {
            "Pending",
            "Paid"});
            this.cmbPaymentStatus.Location = new System.Drawing.Point(475, 215);
            this.cmbPaymentStatus.Name = "cmbPaymentStatus";
            this.cmbPaymentStatus.Size = new System.Drawing.Size(220, 23);
            this.cmbPaymentStatus.TabIndex = 16;
            // 
            // dgvSalaries
            // 
            this.dgvSalaries.AllowUserToAddRows = false;
            this.dgvSalaries.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSalaries.BackgroundColor = System.Drawing.Color.White;
            this.dgvSalaries.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSalaries.Location = new System.Drawing.Point(35, 325);
            this.dgvSalaries.Name = "dgvSalaries";
            this.dgvSalaries.ReadOnly = true;
            this.dgvSalaries.Size = new System.Drawing.Size(660, 190);
            this.dgvSalaries.TabIndex = 19;
            // 
            // Calculate
            // 
            this.Calculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(86)))), ((int)(((byte)(112)))));
            this.Calculate.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Calculate.Location = new System.Drawing.Point(245, 265);
            this.Calculate.Name = "Calculate";
            this.Calculate.Size = new System.Drawing.Size(84, 40);
            this.Calculate.TabIndex = 20;
            this.Calculate.Text = "Calculate";
            this.Calculate.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(86)))), ((int)(((byte)(112)))));
            this.button2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button2.Location = new System.Drawing.Point(365, 265);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(84, 40);
            this.button2.TabIndex = 21;
            this.button2.Text = "Save Salary";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // SalaryForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(730, 545);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.Calculate);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblEmployeeId);
            this.Controls.Add(this.txtEmployeeId);
            this.Controls.Add(this.lblMonth);
            this.Controls.Add(this.cmbMonth);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.txtYear);
            this.Controls.Add(this.lblGross);
            this.Controls.Add(this.txtGrossSalary);
            this.Controls.Add(this.lblAllowance);
            this.Controls.Add(this.txtAllowance);
            this.Controls.Add(this.lblDeduction);
            this.Controls.Add(this.txtDeduction);
            this.Controls.Add(this.lblNet);
            this.Controls.Add(this.txtNetSalary);
            this.Controls.Add(this.lblPaymentStatus);
            this.Controls.Add(this.cmbPaymentStatus);
            this.Controls.Add(this.dgvSalaries);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "SalaryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Salary management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalaries)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEmployeeId;
        private System.Windows.Forms.TextBox txtEmployeeId;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.TextBox txtGrossSalary;
        private System.Windows.Forms.Label lblAllowance;
        private System.Windows.Forms.TextBox txtAllowance;
        private System.Windows.Forms.Label lblDeduction;
        private System.Windows.Forms.TextBox txtDeduction;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.TextBox txtNetSalary;
        private System.Windows.Forms.Label lblPaymentStatus;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;
        private System.Windows.Forms.DataGridView dgvSalaries;
        private System.Windows.Forms.Button Calculate;
        private System.Windows.Forms.Button button2;
    }
}
