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
    public partial class MangeEmployee_Form : Form
    {
        int employeeId;
        string employeePosition;
        public MangeEmployee_Form(string employeePosition)
        {
            employeeId = 0;
            InitializeComponent();
            this.employeePosition = employeePosition;

            btnUpdate.Click += btnUpdate_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;
            txtSearch.KeyUp += txtSearch_KeyUp;
            dtgEmployee.CellClick += dtgEmployee_CellClick;
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (employeeId == 0)
            {
                MessageBox.Show("Please select an user to delete", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckUserExistence(employeeId))
            {
                MessageBox.Show("User does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show("Are you sure you want to delete this user?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
                DeleteUser(employeeId);
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            // Get user input data
            string employeeCode = txtEmployeeCode.Text;
            string employeeName = txtEmployeeName.Text;
            string employeePosition = texttxtEmployeePositionBox3.Text;
            string authorityLevel = cbAuthorityLevel.SelectedItem?.ToString() ?? string.Empty;
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            // Validate data
            bool isValid = ValidateData(employeeCode,
                                        employeeName,
                                        employeePosition,
                                        authorityLevel,
                                        username,
                                        password);
            if (isValid)
            {
                AddUser(employeeCode, employeeName, employeePosition, authorityLevel, username, password);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (employeeId == 0)
            {
                MessageBox.Show("Please select an user to update", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckUserExistence(employeeId))
            {
                MessageBox.Show("Employee does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Get user input data
            string employeeCode = txtEmployeeCode.Text;
            string employeeName = txtEmployeeName.Text;
            string employeePosition = texttxtEmployeePositionBox3.Text;
            string authorityLevel = cbAuthorityLevel.SelectedItem?.ToString() ?? string.Empty;
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            // Validate data
            bool isValid = ValidateData(employeeCode,
                                        employeeName,
                                        employeePosition,
                                        authorityLevel,
                                        username,
                                        password);
            if (isValid)
            {
                UpdateUser(employeeId, employeeCode, employeeName, employeePosition, authorityLevel, username, password);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            switch (employeePosition)
            {
                case "Admin":
                    {
                        Admin_Form adminForm = new Admin_Form(employeePosition, employeeId);
                        this.Hide();
                        adminForm.Show();
                        break;
                    }
                case "Warehouse Manager":
                    {
                        WareHouseManagerForm warehouseManagerForm = new WareHouseManagerForm(employeePosition, employeeId);
                        this.Hide();
                        warehouseManagerForm.Show();
                        break;
                    }
                case "Sale":
                    {
                        SalesForm salesForm = new SalesForm(employeePosition, employeeId);
                        this.Hide();
                        salesForm.Show();
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }

        private void txtSearch_KeyUp(object? sender, KeyEventArgs e)
        {
            string search = txtSearch.Text;
            SearchUser(search);
        }

        private void dtgEmployee_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Get row index based on current cell (cell clicked)
            int index = dtgEmployee.CurrentCell?.RowIndex ?? -1;
            // Check Index
            if (index != -1)
            {
                // get value of each cell based on row index
                // you have to check the sql query which is used to load data from database (LoadEmployeeData function)
                // use this query and execute it in SSMS to imagine the datagridview
                // the order of the column header is follow: ID | Code | Name | Position | AuthorityLevel | Username | Password | PasswordChanged
                // and the index is from 0 to 7
                // Get the employeeId (index is 0)
                employeeId = Convert.ToInt32(dtgEmployee.Rows[index].Cells[0].Value);
                // Get the button status to update, delete, clear is enable when employeeId is assigned with value > 0)
                ChangeButtonStatus(true);
                // Get the employeeCode (index is 1)
                txtEmployeeCode.Text = dtgEmployee.Rows[index].Cells[1].Value?.ToString() ?? string.Empty;
                // Get the employeeName (index is 2)
                txtEmployeeName.Text = dtgEmployee.Rows[index].Cells[2].Value?.ToString() ?? string.Empty;
                // Get the employeePosition (index is 3)
                texttxtEmployeePositionBox3.Text = dtgEmployee.Rows[index].Cells[3].Value?.ToString() ?? string.Empty;
                // Get the authorityLevel (index is 4)
                string authorityLevel = dtgEmployee.Rows[index].Cells[4].Value?.ToString() ?? string.Empty;
                // Change the combobox selected index base on the value of authority level
                if (authorityLevel == "Admin")
                {
                    cbAuthorityLevel.SelectedIndex = 0;
                }
                else if (authorityLevel == "Warehouse Manager")
                {
                    cbAuthorityLevel.SelectedIndex = 1;
                }
                else if (authorityLevel == "Sale")
                {
                    cbAuthorityLevel.SelectedIndex = 2;
                }
                // Get the Username (index is 5)
                txtUsername.Text = dtgEmployee.Rows[index].Cells[5].Value?.ToString() ?? string.Empty;
                // Get the Password (index is 6)
                txtPassword.Text = dtgEmployee.Rows[index].Cells[6].Value?.ToString() ?? string.Empty;
            }
        }

        private void ManageEmployee_Load(object? sender, EventArgs e)
        {
            InitializeCombobox();
            ChangeButtonStatus(false);
            LoadEmployeeData();
        }
        private bool ValidateData(string employeeCode,
                          string employeeName,
                          string employeePosition,
                          string authorityLevel,
                          string username,
                          string password)
        {
            bool isValid = true;
            if (employeeCode == null || employeeCode == string.Empty)
            {
                MessageBox.Show(
                        "Employee Code cannot be blank",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                txtEmployeeCode.Focus();
                isValid = false;
            }
            else if (employeeName == null || employeeName == string.Empty)
            {
                MessageBox.Show(
                        "Employee Name cannot be blank",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                txtEmployeeName.Focus();
                isValid = false;
            }
            else if (employeePosition == null || employeePosition == string.Empty)
            {
                MessageBox.Show(
                        "Employee Position cannot be blank",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                // position textbox name in designer is 'texttxtEmployeePositionBox3'
                texttxtEmployeePositionBox3.Focus();
                isValid = false;
            }
            else if (authorityLevel == null || authorityLevel == string.Empty)
            {
                MessageBox.Show(
                        "Authority level cannot be blank",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                cbAuthorityLevel.Focus();
                isValid = false;
            }
            else if (username == null || username == string.Empty)
            {
                MessageBox.Show(
                        "Username cannot be blank",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                txtUsername.Focus();
                isValid = false;
            }
            else if (password == null || password == string.Empty)
            {
                MessageBox.Show(
                        "Password cannot be blank",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                txtPassword.Focus();
                isValid = false;
            }
            return isValid;
        }
        private void ChangeButtonStatus(bool buttonStatus)
        {
            // When employee is selected, button add will be disabled
            // button Update, Delete & Clear will be enabled and vice versa
            btnUpdate.Enabled = buttonStatus;
            btnDelete.Enabled = buttonStatus;
            btnClear.Enabled = buttonStatus;
            btnAdd.Enabled = !buttonStatus;
        }
        private void FlushEmployeeId()
        {
            // Flush employeeId value to check button and setup status for buttons
            this.employeeId = 0;
            ChangeButtonStatus(false);
        }
        private void LoadEmployeeData()
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT * FROM Employee";
                    var adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgEmployee.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearData()
        {
            FlushEmployeeId();
            txtEmployeeCode.Text = string.Empty;
            txtEmployeeName.Text = string.Empty;
            texttxtEmployeePositionBox3.Text = string.Empty;
            cbAuthorityLevel.SelectedIndex = 0;
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtEmployeeCode.Focus();
        }
        public void InitializeCombobox()
        {
            // Setup for combobox
            cbAuthorityLevel.Items.Add("Admin");
            cbAuthorityLevel.Items.Add("Warehouse Manager");
            cbAuthorityLevel.Items.Add("Sale");
            // Set the selected index to the first item of the array (Admin)
            cbAuthorityLevel.SelectedIndex = 0;
        }
        private bool CheckUserExistence(int employeeId)
        {
            bool isExist = false;
            var connection = DataConnection.GetConnection();
            if (connection == null) return false;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string checkCustomerQuery = "SELECT * FROM Employee WHERE EmployeeID = @employeeId";
                    using (var command = new SqlCommand(checkCustomerQuery, connection))
                    {
                        command.Parameters.AddWithValue("@employeeId", employeeId);
                        using (var reader = command.ExecuteReader())
                        {
                            isExist = reader.HasRows;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isExist;
        }
        private void AddUser(string employeeCode,
                     string employeeName,
                     string employeePosition,
                     string authorityLevel,
                     string username,
                     string password)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "INSERT INTO Employee VALUES (@employeeCode, " +
                                 "@employeeName, @employeePosition, " +
                                 "@authorityLevel, @username, @password, 0)";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@employeeCode", employeeCode);
                        command.Parameters.AddWithValue("@employeeName", employeeName);
                        command.Parameters.AddWithValue("@employeePosition", employeePosition);
                        command.Parameters.AddWithValue("@authorityLevel", authorityLevel);
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully add new user", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadEmployeeData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot add new user", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateUser(int employeeId,
                        string employeeCode,
                        string employeeName,
                        string employeePosition,
                        string authorityLevel,
                        string username,
                        string password)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "UPDATE Employee SET EmployeeCode = @employeeCode, " +
                                 "EmployeeName = @employeeName, " +
                                 "Position = @employeePosition, " +
                                 "AuthorityLevel = @authorityLevel, " +
                                 "Username = @username, " +
                                 "Password = @password " +
                                 "WHERE EmployeeID = @employeeId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@employeeCode", employeeCode);
                        command.Parameters.AddWithValue("@employeeName", employeeName);
                        command.Parameters.AddWithValue("@employeePosition", employeePosition);
                        command.Parameters.AddWithValue("@authorityLevel", authorityLevel);
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);
                        command.Parameters.AddWithValue("@employeeId", employeeId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully update user", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadEmployeeData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot update user", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DeleteUser(int employeeId)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "DELETE FROM Employee WHERE EmployeeID = @employeeId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@employeeId", employeeId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully delete user", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadEmployeeData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot delete user", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SearchUser(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                LoadEmployeeData();
            }
            else
            {
                var connection = DataConnection.GetConnection();
                if (connection == null) return;
                try
                {
                    using (connection)
                    {
                        connection.Open();
                        string query = "SELECT * FROM Employee WHERE EmployeeCode LIKE @search " +
                                       "OR EmployeeName LIKE @search " +
                                       "OR Position LIKE @search " +
                                       "OR AuthorityLevel LIKE @search " +
                                       "OR Username LIKE @search " +
                                       "OR Password LIKE @search";
                        var adapter = new SqlDataAdapter(query, connection);
                        adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dtgEmployee.DataSource = table;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
