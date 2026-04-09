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
    public partial class ManageCustomer_Form : Form
    {
        int customerId;
        string authorityLevel;
        int employeeId;

        public ManageCustomer_Form(string authorityLevel, int employeeId)
        {
            customerId = 0;
            InitializeComponent();
            this.authorityLevel = authorityLevel;
            this.employeeId = employeeId;
        }

        private void ManageCustomer_Form_Load(object sender, EventArgs e)
        {
            ChangeButtonStatus(false);
            LoadCustomerData();
        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string customerCode = txtCode.Text;
            string customerName = txtFull_Name.Text;
            string phone = txtPhone.Text;
            string email = txtEmail.Text;
            string address = txtAddress.Text;
            bool isValid = ValidateData(customerCode, customerName);
            if (isValid)
            {
                AddCustomer(customerCode, customerName, phone, email, address);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (customerId == 0)
            {
                MessageBox.Show("Please select a customer to update", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckCustomerExistence(customerId))
            {
                MessageBox.Show("Customer does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string customerCode = txtCode.Text;
            string customerName = txtFull_Name.Text;
            string phone = txtPhone.Text;
            string email = txtEmail.Text;
            string address = txtAddress.Text;
            bool isValid = ValidateData(customerCode, customerName);
            if (isValid)
            {
                UpdateCustomer(customerId, customerCode, customerName, phone, email, address);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (customerId == 0)
            {
                MessageBox.Show("Please select a customer to delete", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckCustomerExistence(customerId))
            {
                MessageBox.Show("Customer does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
                DeleteCustomer(customerId);
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearData();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            switch (authorityLevel)
            {
                case "Admin":
                    {
                        Admin_Form adminForm = new Admin_Form(authorityLevel, employeeId);
                        this.Hide();
                        adminForm.Show();
                        break;
                    }
                case "Warehouse Manager":
                    {
                        WareHouseManagerForm warehouseManagerForm = new WareHouseManagerForm(authorityLevel, employeeId);
                        this.Hide();
                        warehouseManagerForm.Show();
                        break;
                    }
                case "Sale":
                    {
                        SalesForm salesForm = new SalesForm(authorityLevel, employeeId);
                        this.Hide();
                        salesForm.Show();
                        break;
                    }
                default:
                    break;
            }
        }

        private void txtSearch_KeyUp(object? sender, KeyEventArgs e)
        {
            string search = txtSearch.Text;
            SearchCustomer(search);
        }

        private void dtgCustomer_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            int index = dtgCustomer.CurrentCell?.RowIndex ?? -1;
            if (index != -1)
            {
                // Column order: CustomerID | CustomerCode | CustomerName | PhoneNumber | Email | Address
                customerId = Convert.ToInt32(dtgCustomer.Rows[index].Cells[0].Value);
                ChangeButtonStatus(true);
                txtCode.Text = dtgCustomer.Rows[index].Cells[1].Value?.ToString() ?? string.Empty;
                txtFull_Name.Text = dtgCustomer.Rows[index].Cells[2].Value?.ToString() ?? string.Empty;
                txtPhone.Text = dtgCustomer.Rows[index].Cells[3].Value?.ToString() ?? string.Empty;
                txtEmail.Text = dtgCustomer.Rows[index].Cells[4].Value?.ToString() ?? string.Empty;
                txtAddress.Text = dtgCustomer.Rows[index].Cells[5].Value?.ToString() ?? string.Empty;
            }
        }

        private bool ValidateData(string customerCode, string customerName)
        {
            bool isValid = true;
            if (string.IsNullOrEmpty(customerCode))
            {
                MessageBox.Show("Customer Code cannot be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCode.Focus();
                isValid = false;
            }
            else if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Customer Name cannot be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFull_Name.Focus();
                isValid = false;
            }
            return isValid;
        }

        private void ChangeButtonStatus(bool buttonStatus)
        {
            btnUpdate.Enabled = buttonStatus;
            btnDelete.Enabled = buttonStatus;
            btnClear.Enabled = buttonStatus;
            btnAdd.Enabled = !buttonStatus;
        }

        private void FlushCustomerId()
        {
            this.customerId = 0;
            ChangeButtonStatus(false);
        }

        private void LoadCustomerData()
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT CustomerID, CustomerCode, CustomerName, PhoneNumber, Email, Address FROM Customer";
                    var adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgCustomer.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearData()
        {
            FlushCustomerId();
            txtCode.Text = string.Empty;
            txtFull_Name.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtCode.Focus();
        }

        private bool CheckCustomerExistence(int customerId)
        {
            bool isExist = false;
            var connection = DataConnection.GetConnection();
            if (connection == null) return false;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT * FROM Customer WHERE CustomerID = @customerId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@customerId", customerId);
                        using (var reader = command.ExecuteReader())
                        {
                            isExist = reader.HasRows;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isExist;
        }

        private void AddCustomer(string customerCode, string customerName, string phone, string email, string address)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "INSERT INTO Customer (CustomerCode, CustomerName, PhoneNumber, Email, Address) " +
                                 "VALUES (@customerCode, @customerName, @phone, @email, @address)";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@customerCode", customerCode);
                        command.Parameters.AddWithValue("@customerName", customerName);
                        command.Parameters.AddWithValue("@phone", phone);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@address", address);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully added new customer", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadCustomerData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot add new customer", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCustomer(int customerId, string customerCode, string customerName, string phone, string email, string address)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "UPDATE Customer SET CustomerCode = @customerCode, " +
                                 "CustomerName = @customerName, " +
                                 "PhoneNumber = @phone, " +
                                 "Email = @email, " +
                                 "Address = @address " +
                                 "WHERE CustomerID = @customerId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@customerCode", customerCode);
                        command.Parameters.AddWithValue("@customerName", customerName);
                        command.Parameters.AddWithValue("@phone", phone);
                        command.Parameters.AddWithValue("@email", email);
                        command.Parameters.AddWithValue("@address", address);
                        command.Parameters.AddWithValue("@customerId", customerId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully updated customer", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadCustomerData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot update customer", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteCustomer(int customerId)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "DELETE FROM Customer WHERE CustomerID = @customerId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@customerId", customerId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully deleted customer", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadCustomerData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot delete customer", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchCustomer(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                LoadCustomerData();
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
                        string query = "SELECT CustomerID, CustomerCode, CustomerName, PhoneNumber, Email, Address FROM Customer " +
                                       "WHERE CustomerCode LIKE @search " +
                                       "OR CustomerName LIKE @search " +
                                       "OR PhoneNumber LIKE @search " +
                                       "OR Email LIKE @search " +
                                       "OR Address LIKE @search";
                        var adapter = new SqlDataAdapter(query, connection);
                        adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dtgCustomer.DataSource = table;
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
