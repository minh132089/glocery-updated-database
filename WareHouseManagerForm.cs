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
    public partial class WareHouseManagerForm : Form
    {
        int employeeId;
        string authorityLevel;
        public WareHouseManagerForm(string authorityLevel, int employeeId)
        {
            InitializeComponent();
            this.authorityLevel = authorityLevel;
            this.employeeId = employeeId;
        }

        private void WareHouseManagerForm_Load(object sender, EventArgs e)
        {

        }

        private void btnProduct_Click(object? sender, EventArgs e)
        {
            Manage_Product_Form manageProduct = new Manage_Product_Form(authorityLevel, employeeId);
            manageProduct.Show();
            this.Hide();
        }

        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            ManageCustomer_Form manageCustomer = new ManageCustomer_Form(authorityLevel, employeeId);
            manageCustomer.Show();
            this.Hide();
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
