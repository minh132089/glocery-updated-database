using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ASM_template
{
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
            InitializeCombobox();
        }
        public void InitializeCombobox()
        {
            cbbRole.Items.Add("Admin");
            cbbRole.Items.Add("Warehouse Manager");
            cbbRole.Items.Add("Sale");

            cbbRole.SelectedIndex = 0;
        }





        private bool ValidateData(string Username, string Password, string Role)
        {
            bool isValid = true;
            if (Username == null || Username == string.Empty)
            {
                MessageBox.Show("Username can not be blank", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
                tbUsername.Focus();
            }
            else if (Password == null || Password == string.Empty)
            {
                MessageBox.Show("Password can not be blank", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
                tbPassword.Focus();
            }
            else if (Role == null || Role == string.Empty)
            {
                MessageBox.Show("Role can not be blank", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
                cbbRole.Focus();
            }
            return isValid;
        }
        private void RedirectPage(string selectRole, int EmployeeId)
        {
            if (string.IsNullOrEmpty(selectRole))
                return;

            if (selectRole == "Admin")
            {
                var adminForm = new Admin_Form(selectRole, EmployeeId);
                this.Hide();
                adminForm.Show();
            }
            else if (selectRole == "Warehouse Manager")
            {
                var wareHouseManagerForm = new WareHouseManagerForm(selectRole, EmployeeId);
                this.Hide();
                wareHouseManagerForm.Show();
            }
            else if (selectRole == "Sale")
            {
                var salesForm = new SalesForm(selectRole, EmployeeId);
                this.Hide();
                salesForm.Show();
            }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string Username = tbUsername.Text;
            string Password = tbPassword.Text;
            string Role = cbbRole.SelectedItem?.ToString() ?? string.Empty;

            bool isValid = ValidateData(Username, Password, Role);
            if (!isValid)
                return;

            var connection = DataConnection.GetConnection();
            if (connection == null)
            {
                MessageBox.Show("Cannot create database connection", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (connection)
                {
                    connection.Open();

                    string query = "select EmployeeID from Employee where Username = @Username and Password = @Password and AuthorityLevel = @Role";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", Username);
                        command.Parameters.AddWithValue("@Password", Password);
                        command.Parameters.AddWithValue("@Role", Role);

                        using (var reader = command.ExecuteReader())
                        {
                            int employeeID = 0;
                            if (reader.Read())
                            {
                                employeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID"));
                            }

                            if (employeeID > 0)
                            {
                                MessageBox.Show("Login success", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                RedirectPage(Role, employeeID);
                            }
                            else
                            {
                                MessageBox.Show("Invalid login credential", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                ClearData();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during login: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            tbUsername.Text = string.Empty;
            tbPassword.Text = string.Empty;
            cbbRole.SelectedIndex = 0;
            tbUsername.Focus();
        }
        private void ClearData()
        {
            tbUsername.Clear();
            tbPassword.Clear();
            cbbRole.SelectedIndex = 0;
            tbUsername.Focus();
        }

        private void cbbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Login_Form_Load(object sender, EventArgs e)
        {

        }

        private void tbPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
