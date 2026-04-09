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
    public partial class Manage_Product_Form : Form
    {
        int productId;
        string authorityLevel;
        int employeeId;

        public Manage_Product_Form(string authorityLevel, int employeeId)
        {
            productId = 0;
            InitializeComponent();
            this.authorityLevel = authorityLevel;
            this.employeeId = employeeId;
        }

        private void Manage_Product_Form_Load(object? sender, EventArgs e)
        {
            ChangeButtonStatus(false);
            LoadCategoryComboBox();
            LoadProductData();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string productCode = txtProduct_Code.Text;
            string productName = txtProcduct_Name.Text;
            string priceText = txtPrice.Text;
            string inventoryText = txtUnit.Text;
            string categoryText = txtCategory.Text;
            string productImage = cbProduct_img.Text;

            bool isValid = ValidateData(productCode, productName, priceText, inventoryText, categoryText);
            if (!isValid) return;

            int categoryId = int.Parse(categoryText);
            if (!CheckCategoryExists(categoryId))
            {
                MessageBox.Show($"CategoryID {categoryId} does not exist.\nPlease add the category first.",
                    "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCategory.Focus();
                return;
            }
            AddProduct(productCode, productName, decimal.Parse(priceText), int.Parse(inventoryText), productImage, categoryId);
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (productId == 0)
            {
                MessageBox.Show("Please select a product to update", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckProductExistence(productId))
            {
                MessageBox.Show("Product does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string productCode = txtProduct_Code.Text;
            string productName = txtProcduct_Name.Text;
            string priceText = txtPrice.Text;
            string inventoryText = txtUnit.Text;
            string categoryText = txtCategory.Text;
            string productImage = cbProduct_img.Text;

            bool isValid = ValidateData(productCode, productName, priceText, inventoryText, categoryText);
            if (!isValid) return;

            int categoryId = int.Parse(categoryText);
            if (!CheckCategoryExists(categoryId))
            {
                MessageBox.Show($"CategoryID {categoryId} does not exist.\nPlease add the category first.",
                    "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCategory.Focus();
                return;
            }
            UpdateProduct(productId, productCode, productName, decimal.Parse(priceText), int.Parse(inventoryText), productImage, categoryId);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (productId == 0)
            {
                MessageBox.Show("Please select a product to delete", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckProductExistence(productId))
            {
                MessageBox.Show("Product does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show("Are you sure you want to delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
                DeleteProduct(productId);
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
            SearchProduct(search);
        }

        private void dtgProduct_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            int index = dtgProduct.CurrentCell?.RowIndex ?? -1;
            if (index != -1)
            {
                // Column order: ProductID | ProductCode | ProductName | Price | InventoryQuantity | ProductImage | CategoryID | CategoryName
                productId = Convert.ToInt32(dtgProduct.Rows[index].Cells[0].Value);
                ChangeButtonStatus(true);
                txtProduct_Code.Text = dtgProduct.Rows[index].Cells[1].Value?.ToString() ?? string.Empty;
                txtProcduct_Name.Text = dtgProduct.Rows[index].Cells[2].Value?.ToString() ?? string.Empty;
                txtPrice.Text = dtgProduct.Rows[index].Cells[3].Value?.ToString() ?? string.Empty;
                txtUnit.Text = dtgProduct.Rows[index].Cells[4].Value?.ToString() ?? string.Empty;
                cbProduct_img.Text = dtgProduct.Rows[index].Cells[5].Value?.ToString() ?? string.Empty;
                txtCategory.Text = dtgProduct.Rows[index].Cells[6].Value?.ToString() ?? string.Empty;
            }
        }

        private bool ValidateData(string productCode, string productName, string priceText, string inventoryText, string categoryText)
        {
            bool isValid = true;
            if (string.IsNullOrEmpty(productCode))
            {
                MessageBox.Show("Product Code cannot be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtProduct_Code.Focus();
                isValid = false;
            }
            else if (string.IsNullOrEmpty(productName))
            {
                MessageBox.Show("Product Name cannot be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtProcduct_Name.Focus();
                isValid = false;
            }
            else if (string.IsNullOrEmpty(priceText) || !decimal.TryParse(priceText, out _))
            {
                MessageBox.Show("Price must be a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrice.Focus();
                isValid = false;
            }
            else if (string.IsNullOrEmpty(inventoryText) || !int.TryParse(inventoryText, out _))
            {
                MessageBox.Show("Inventory Quantity must be a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUnit.Focus();
                isValid = false;
            }
            else if (string.IsNullOrEmpty(categoryText) || !int.TryParse(categoryText, out _))
            {
                MessageBox.Show("Category ID must be a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCategory.Focus();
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

        private void FlushProductId()
        {
            this.productId = 0;
            ChangeButtonStatus(false);
        }

        private void LoadCategoryComboBox()
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT CategoryID, CategoryName FROM Category";
                    using (var command = new SqlCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        cbProduct_img.Items.Clear();
                        while (reader.Read())
                        {
                            cbProduct_img.Items.Add(reader["CategoryID"].ToString() + " - " + reader["CategoryName"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductData()
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT p.ProductID, p.ProductCode, p.ProductName, " +
                                 "p.Price, p.InventoryQuantity, p.ProductImage, " +
                                 "p.CategoryID, c.CategoryName " +
                                 "FROM Product p " +
                                 "LEFT JOIN Category c ON p.CategoryID = c.CategoryID";
                    var adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgProduct.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearData()
        {
            FlushProductId();
            txtProduct_Code.Text = string.Empty;
            txtProcduct_Name.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtUnit.Text = string.Empty;
            txtCategory.Text = string.Empty;
            cbProduct_img.Text = string.Empty;
            txtProduct_Code.Focus();
        }

        private bool CheckProductExistence(int productId)
        {
            bool isExist = false;
            var connection = DataConnection.GetConnection();
            if (connection == null) return false;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT ProductID FROM Product WHERE ProductID = @productId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@productId", productId);
                        using (var reader = command.ExecuteReader())
                        {
                            isExist = reader.HasRows;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isExist;
        }

        private bool CheckCategoryExists(int categoryId)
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

        private void AddProduct(string productCode, string productName, decimal price, int inventoryQty, string productImage, int categoryId)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "INSERT INTO Product (ProductCode, ProductName, Price, InventoryQuantity, ProductImage, CategoryID) " +
                                 "VALUES (@productCode, @productName, @price, @inventoryQty, @productImage, @categoryId)";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@productCode", productCode);
                        command.Parameters.AddWithValue("@productName", productName);
                        command.Parameters.AddWithValue("@price", price);
                        command.Parameters.AddWithValue("@inventoryQty", inventoryQty);
                        command.Parameters.AddWithValue("@productImage", string.IsNullOrEmpty(productImage) ? DBNull.Value : (object)productImage);
                        command.Parameters.AddWithValue("@categoryId", categoryId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully added new product", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadProductData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot add new product", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateProduct(int productId, string productCode, string productName, decimal price, int inventoryQty, string productImage, int categoryId)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "UPDATE Product SET ProductCode = @productCode, " +
                                 "ProductName = @productName, " +
                                 "Price = @price, " +
                                 "InventoryQuantity = @inventoryQty, " +
                                 "ProductImage = @productImage, " +
                                 "CategoryID = @categoryId " +
                                 "WHERE ProductID = @productId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@productCode", productCode);
                        command.Parameters.AddWithValue("@productName", productName);
                        command.Parameters.AddWithValue("@price", price);
                        command.Parameters.AddWithValue("@inventoryQty", inventoryQty);
                        command.Parameters.AddWithValue("@productImage", string.IsNullOrEmpty(productImage) ? DBNull.Value : (object)productImage);
                        command.Parameters.AddWithValue("@categoryId", categoryId);
                        command.Parameters.AddWithValue("@productId", productId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully updated product", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadProductData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot update product", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteProduct(int productId)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "DELETE FROM Product WHERE ProductID = @productId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@productId", productId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully deleted product", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadProductData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot delete product", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchProduct(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                LoadProductData();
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
                        string query = "SELECT p.ProductID, p.ProductCode, p.ProductName, " +
                                       "p.Price, p.InventoryQuantity, p.ProductImage, " +
                                       "p.CategoryID, c.CategoryName " +
                                       "FROM Product p " +
                                       "LEFT JOIN Category c ON p.CategoryID = c.CategoryID " +
                                       "WHERE p.ProductCode LIKE @search " +
                                       "OR p.ProductName LIKE @search " +
                                       "OR CAST(p.Price AS nvarchar) LIKE @search " +
                                       "OR CAST(p.InventoryQuantity AS nvarchar) LIKE @search " +
                                       "OR c.CategoryName LIKE @search";
                        var adapter = new SqlDataAdapter(query, connection);
                        adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dtgProduct.DataSource = table;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lblEmployeeList_Click(object sender, EventArgs e)
        {

        }
    }
}

