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
    public partial class ManageCategory_Form : Form
    {
        int categoryId;
        string authorityLevel;
        int employeeId;

        public ManageCategory_Form(string authorityLevel, int employeeId)
        {
            categoryId = 0;
            InitializeComponent();
            this.authorityLevel = authorityLevel;
            this.employeeId = employeeId;
        }

        private void ManageCategory_Form_Load(object? sender, EventArgs e)
        {
            txtCategory_ID.ReadOnly = true;
            ChangeButtonStatus(false);
            LoadCategoryData();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string categoryName = txtFull_Name.Text;
            if (!ValidateData(categoryName)) return;
            AddCategory(categoryName);
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (categoryId == 0)
            {
                MessageBox.Show("Please select a category to update", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckCategoryExistence(categoryId))
            {
                MessageBox.Show("Category does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string categoryName = txtFull_Name.Text;
            if (!ValidateData(categoryName)) return;
            UpdateCategory(categoryId, categoryName);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (categoryId == 0)
            {
                MessageBox.Show("Please select a category to delete", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckCategoryExistence(categoryId))
            {
                MessageBox.Show("Category does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show("Are you sure you want to delete this category?\nAll related products will also be affected.",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
                DeleteCategory(categoryId);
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
            SearchCategory(txtSearch.Text);
        }

        private void dtgCategory_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            int index = dtgCategory.CurrentCell?.RowIndex ?? -1;
            if (index != -1)
            {
                // Column order: CategoryID | CategoryName
                categoryId = Convert.ToInt32(dtgCategory.Rows[index].Cells[0].Value);
                ChangeButtonStatus(true);
                txtCategory_ID.Text = dtgCategory.Rows[index].Cells[0].Value?.ToString() ?? string.Empty;
                txtFull_Name.Text = dtgCategory.Rows[index].Cells[1].Value?.ToString() ?? string.Empty;
            }
        }

        private bool ValidateData(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
            {
                MessageBox.Show("Category Name cannot be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFull_Name.Focus();
                return false;
            }
            return true;
        }

        private void ChangeButtonStatus(bool buttonStatus)
        {
            btnUpdate.Enabled = buttonStatus;
            btnDelete.Enabled = buttonStatus;
            btnClear.Enabled = buttonStatus;
            btnAdd.Enabled = !buttonStatus;
        }

        private void FlushCategoryId()
        {
            this.categoryId = 0;
            ChangeButtonStatus(false);
        }

        private void LoadCategoryData()
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT CategoryID, CategoryName FROM Category";
                    var adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgCategory.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearData()
        {
            FlushCategoryId();
            txtCategory_ID.Text = string.Empty;
            txtFull_Name.Text = string.Empty;
            txtFull_Name.Focus();
        }

        private bool CheckCategoryExistence(int categoryId)
        {
            bool isExist = false;
            var connection = DataConnection.GetConnection();
            if (connection == null) return false;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT CategoryID FROM Category WHERE CategoryID = @categoryId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@categoryId", categoryId);
                        using (var reader = command.ExecuteReader())
                        {
                            isExist = reader.HasRows;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isExist;
        }

        private void AddCategory(string categoryName)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "INSERT INTO Category (CategoryName) VALUES (@categoryName)";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@categoryName", categoryName);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully added new category", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadCategoryData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot add new category", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCategory(int categoryId, string categoryName)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "UPDATE Category SET CategoryName = @categoryName WHERE CategoryID = @categoryId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@categoryName", categoryName);
                        command.Parameters.AddWithValue("@categoryId", categoryId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully updated category", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadCategoryData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot update category", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteCategory(int categoryId)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "DELETE FROM Category WHERE CategoryID = @categoryId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@categoryId", categoryId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully deleted category", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadCategoryData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot delete category", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchCategory(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                LoadCategoryData();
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
                        string query = "SELECT CategoryID, CategoryName FROM Category " +
                                       "WHERE CAST(CategoryID AS nvarchar) LIKE @search " +
                                       "OR CategoryName LIKE @search";
                        var adapter = new SqlDataAdapter(query, connection);
                        adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dtgCategory.DataSource = table;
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

