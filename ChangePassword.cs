using Microsoft.Data.SqlClient;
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
    public partial class ChangePassword : Form
    {
        string? role;

        int employeeId;
        public ChangePassword(int employeeId, string? role)
        {
            this.employeeId = employeeId;
            this.role = role;
            InitializeComponent();
            // wire up button events so the methods are actually used
            btnClear.Click += btnClear_Click;
            btnChange.Click += btnChange_Click;
        }
        private void ClearData()
        {
            txtNewPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;
            txtConfirmPassword.Focus();
        }
        private void RedirectPage(int employeeId, string authorityLevel)
        {
            if (authorityLevel == "Admin")
            {
                Admin_Form adminForm = new Admin_Form(authorityLevel, employeeId);
                this.Hide();
                adminForm.Show();
            }
            else if (authorityLevel == "Warehouse Manager")
            {
                WareHouseManagerForm warehouseManagerForm = new WareHouseManagerForm(authorityLevel, employeeId);
                this.Hide();
                warehouseManagerForm.Show();
            }
            else if (authorityLevel == "Sale")
            {
                SalesForm salesForm = new SalesForm(authorityLevel, employeeId);
                this.Hide();
                salesForm.Show();
            }
        }
        private void ChangePassword_Load(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearData();
        }

        private void btnChange_Click(object? sender, EventArgs e)
        {
            var newPwd = txtNewPassword.Text ?? string.Empty;
            var confirm = txtConfirmPassword.Text ?? string.Empty;

            // Use the existing ValidateData method so it has a reference
            if (!ValidateData(newPwd, confirm))
                return;

            // Update employee password in database
            UpdateEmployee(employeeId, newPwd);
        }
        private bool ValidateData(string newPassword, string confirmPassword)
        {
            bool isValid = true;

            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show(
                    "New password cannot be blank",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtNewPassword.Focus();
                isValid = false;
            }
            else if (string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show(
                    "Confirm password cannot be blank",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtConfirmPassword.Focus();
                isValid = false;
            }
            else if (newPassword != confirmPassword)
            {
                MessageBox.Show(
                    "New & confirm passwords are not similar",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                ClearData();
                isValid = false;
            }

            return isValid;
        }
        private void UpdateEmployee(int employeeId, string newPassword)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null)
            {
                MessageBox.Show("Cannot connect to database", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "UPDATE Employee SET Password = @newPassword, PasswordChanged = 1 WHERE EmployeeID = @employeeId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@newPassword", newPassword);
                        command.Parameters.AddWithValue("@employeeId", employeeId);
                        int isChanged = command.ExecuteNonQuery();
                        if (isChanged > 0)
                        {
                            MessageBox.Show("Successfully changed password", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            RedirectPage(employeeId, role ?? string.Empty);
                        }
                        else
                        {
                            MessageBox.Show("An error occurred while changing password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            ClearData();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating password: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
