using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DEJOS_MIDTERM_LABEXAM1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       
        private void OpenChildWindow(string title)
        {
            var child = new Form();
            child.Text = title;
            child.MdiParent = this;
            child.Width = 400;
            child.Height = 300;
            var lbl = new Label();
            lbl.Text = title + " - Placeholder";
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            child.Controls.Add(lbl);
            child.Show();
        }

        private void PosInc_Click(object sender, EventArgs e)
        {
            OpenChildWindow("4Jee POS Inc.");
        }

        private void PosOrdering_Click(object sender, EventArgs e)
        {
            OpenChildWindow("4Jee POS Ordering");
        }

        private void SimplePOS_Click(object sender, EventArgs e)
        {
            OpenChildWindow("Simple POS");
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void UserAccountPage_Click(object sender, EventArgs e)
        {
            OpenChildWindow("User Account Page");
        }

        private void Payroll_Click(object sender, EventArgs e)
        {
            OpenChildWindow("Payroll");
        }

        private void EmployeeInfo_Click(object sender, EventArgs e)
        {
            OpenChildWindow("Employee Information");
        }

        private void SalesReports_Click(object sender, EventArgs e)
        {
            OpenChildWindow("Sales Reports");
        }

        private void ProductReports_Click(object sender, EventArgs e)
        {
            OpenChildWindow("Product Reports");
        }

        private void EmployeesReports_Click(object sender, EventArgs e)
        {
            OpenChildWindow("Employees Reports");
        }

        private void PayrollReports_Click(object sender, EventArgs e)
        {
            OpenChildWindow("Payroll Reports");
        }

        private void UserReports_Click(object sender, EventArgs e)
        {
            OpenChildWindow("User Reports");
        }

        private void TileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void Cascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
