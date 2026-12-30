using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using UniversityEmployeeSalaryManagment.Forms;

namespace UniversityEmployeeSalaryManagement
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Get username and password
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Check empty fields
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password!");
                return;
            }

            // Check login credentials
            if (username == "admin" && password == "1234")
            {
                MessageBox.Show("Login Successful!");

                // Open Dashboard
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();

                // Hide Login Form
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!");

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
