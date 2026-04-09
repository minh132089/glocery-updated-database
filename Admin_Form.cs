using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASM_template
{
    public partial class Admin_Form : Form
    {
        int employeeId;
        string authorityLevel;

        public Admin_Form(string authorityLevel, int employeeId)
        {
            InitializeComponent();
            this.authorityLevel = authorityLevel;
            this.employeeId = employeeId;
        }

        private void Admin_Form_Load(object sender, EventArgs e)
        {

        }

        private void btnManageEmployee_Click(object? sender, EventArgs e)
        {
            MangeEmployee_Form mangeEmployee = new MangeEmployee_Form(authorityLevel);
            mangeEmployee.Show();
            this.Hide();
        }

        private void btnManageProduct_Click(object? sender, EventArgs e)
        {
            Manage_Product_Form manageProduct = new Manage_Product_Form(authorityLevel, employeeId);
            manageProduct.Show();
            this.Hide();
        }

        private void btnManageCategory_Click(object? sender, EventArgs e)
        {
            ManageCategory_Form manageCategory = new ManageCategory_Form(authorityLevel, employeeId);
            manageCategory.Show();
            this.Hide();
        }

        private void btnManageOrder_Click(object? sender, EventArgs e)
        {
            Order_Form orderForm = new Order_Form(authorityLevel, employeeId);
            orderForm.Show();
            this.Hide();
        }

        private void btnManageImport_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Manage Import feature is coming soon.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnManager_Customer_Click(object? sender, EventArgs e)
        {
            ManageCustomer_Form manageCustomer = new ManageCustomer_Form(authorityLevel, employeeId);
            manageCustomer.Show();
            this.Hide();
        }

        private void btnViewStatistic_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("View Statistic feature is coming soon.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLog_out_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to log out?",
                "Log out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                Login_Form loginForm = new Login_Form();
                loginForm.Show();
                this.Close();
            }
        }

        private void btnChangePassword_Click(object? sender, EventArgs e)
        {
            ChangePassword changePasswordForm = new ChangePassword(employeeId, authorityLevel);
            changePasswordForm.Show();
            this.Hide();
        }
    }
}
