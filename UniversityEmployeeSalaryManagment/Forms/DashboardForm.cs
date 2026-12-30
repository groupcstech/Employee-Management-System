using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UniversityEmployeeSalaryManagment.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void addInstructorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InstructorForm instructor = new InstructorForm();

            instructor.Show();
        }
        private void attendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AttendanceForm attendance = new AttendanceForm();

            attendance.Show();
        }

        private void salariesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalaryForm salary= new SalaryForm();
            salary.Show();
        }
    }
}
