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
    public partial class Order_Form : Form
    {
        int orderId;
        string authorityLevel;
        int employeeId;
        DataTable _orderDetailTable = new DataTable();

        public Order_Form(string authorityLevel, int employeeId)
        {
            orderId = 0;
            InitializeComponent();
            this.authorityLevel = authorityLevel;
            this.employeeId = employeeId;
        }

        private void Order_Form_Load(object? sender, EventArgs e)
        {
            ChangeButtonStatus(false);
            InitOrderDetailTable();
            LoadProductsComboBox();
            LoadOrderData();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
        }

        // --- Order Header Events ---------------------------------------------

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string customerIdText = txtCustomer_ID.Text;
            string employeeIdText = txtEmployee_ID.Text;
            string orderDate = txtOrder_date.Text;
            string totalText = txtTotal.Text == string.Empty ? "0" : txtTotal.Text;

            bool isValid = ValidateHeaderData(customerIdText, employeeIdText, orderDate);
            if (!isValid) return;

            int customerId = int.Parse(customerIdText);
            int empId = int.Parse(employeeIdText);

            if (!CheckCustomerExists(customerId))
            {
                MessageBox.Show($"CustomerID {customerId} does not exist in the Customer table.\nPlease add the customer first.",
                    "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCustomer_ID.Focus();
                return;
            }
            if (!CheckEmployeeExists(empId))
            {
                MessageBox.Show($"EmployeeID {empId} does not exist in the Employee table.",
                    "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmployee_ID.Focus();
                return;
            }
            AddOrder(customerId, empId, DateTime.Parse(orderDate), decimal.Parse(totalText));
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (orderId == 0)
            {
                MessageBox.Show("Please select an order to update", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckOrderExistence(orderId))
            {
                MessageBox.Show("Order does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string customerIdText = txtCustomer_ID.Text;
            string employeeIdText = txtEmployee_ID.Text;
            string orderDate = txtOrder_date.Text;
            string totalText = txtTotal.Text == string.Empty ? "0" : txtTotal.Text;

            bool isValid = ValidateHeaderData(customerIdText, employeeIdText, orderDate);
            if (!isValid) return;

            int customerId = int.Parse(customerIdText);
            int empId = int.Parse(employeeIdText);

            if (!CheckCustomerExists(customerId))
            {
                MessageBox.Show($"CustomerID {customerId} does not exist in the Customer table.\nPlease add the customer first.",
                    "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCustomer_ID.Focus();
                return;
            }
            if (!CheckEmployeeExists(empId))
            {
                MessageBox.Show($"EmployeeID {empId} does not exist in the Employee table.",
                    "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmployee_ID.Focus();
                return;
            }
            UpdateOrder(orderId, customerId, empId, DateTime.Parse(orderDate), decimal.Parse(totalText));
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (orderId == 0)
            {
                MessageBox.Show("Please select an order to delete", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!CheckOrderExistence(orderId))
            {
                MessageBox.Show("Order does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show("Are you sure you want to delete this order?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
                DeleteOrder(orderId);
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
            SearchOrder(search);
        }

        private void dtgOrder_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            int index = dtgOrder.CurrentCell?.RowIndex ?? -1;
            if (index != -1)
            {
                // Column order: OrderID | OrderDate | EmployeeID | EmployeeName | CustomerID | CustomerName | TotalAmount
                orderId = Convert.ToInt32(dtgOrder.Rows[index].Cells[0].Value);
                ChangeButtonStatus(true);
                txtOrder_date.Text = Convert.ToDateTime(dtgOrder.Rows[index].Cells[1].Value).ToString("yyyy-MM-dd");
                txtEmployee_ID.Text = dtgOrder.Rows[index].Cells[2].Value?.ToString() ?? string.Empty;
                txtCustomer_ID.Text = dtgOrder.Rows[index].Cells[4].Value?.ToString() ?? string.Empty;
                txtTotal.Text = dtgOrder.Rows[index].Cells[6].Value?.ToString() ?? string.Empty;
                LoadOrderDetailData(orderId);
            }
        }

        // --- Order Items Events ----------------------------------------------

        private void btnAddItem_Click(object? sender, EventArgs e)
        {
            if (cbProduct.SelectedItem == null)
            {
                MessageBox.Show("Please select a product.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbProduct.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtOrderQty.Text) || !int.TryParse(txtOrderQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be a positive number.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOrderQty.Focus();
                return;
            }

            // cbProduct item format: "ID|ProductName|Price"
            string[] parts = cbProduct.SelectedItem.ToString()!.Split('|');
            int productId = int.Parse(parts[0]);
            string productName = parts[1];
            decimal unitPrice = decimal.Parse(parts[2]);
            decimal subtotal = unitPrice * qty;

            // Check if product already exists in detail table — update qty
            foreach (DataRow row in _orderDetailTable.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == productId)
                {
                    row["Quantity"] = Convert.ToInt32(row["Quantity"]) + qty;
                    row["Subtotal"] = Convert.ToDecimal(row["UnitPrice"]) * Convert.ToInt32(row["Quantity"]);
                    CalculateTotal();
                    txtOrderQty.Clear();
                    return;
                }
            }

            DataRow newRow = _orderDetailTable.NewRow();
            newRow["ProductID"] = productId;
            newRow["ProductName"] = productName;
            newRow["UnitPrice"] = unitPrice;
            newRow["Quantity"] = qty;
            newRow["Subtotal"] = subtotal;
            _orderDetailTable.Rows.Add(newRow);
            CalculateTotal();
            txtOrderQty.Clear();
        }

        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            int index = dtgOrderDetail.CurrentCell?.RowIndex ?? -1;
            if (index < 0 || index >= _orderDetailTable.Rows.Count)
            {
                MessageBox.Show("Please select an item to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _orderDetailTable.Rows[index].Delete();
            _orderDetailTable.AcceptChanges();
            CalculateTotal();
        }

        private void btnSaveOrder_Click(object? sender, EventArgs e)
        {
            string customerIdText = txtCustomer_ID.Text;
            string employeeIdText = txtEmployee_ID.Text;
            string orderDate = txtOrder_date.Text;

            bool isValid = ValidateHeaderData(customerIdText, employeeIdText, orderDate);
            if (!isValid) return;

            if (_orderDetailTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one product to the order.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = int.Parse(customerIdText);
            int empId = int.Parse(employeeIdText);

            if (!CheckCustomerExists(customerId))
            {
                MessageBox.Show($"CustomerID {customerId} does not exist.\nPlease add the customer first.",
                    "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCustomer_ID.Focus();
                return;
            }
            if (!CheckEmployeeExists(empId))
            {
                MessageBox.Show($"EmployeeID {empId} does not exist.",
                    "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmployee_ID.Focus();
                return;
            }

            decimal totalAmount = _orderDetailTable.AsEnumerable().Sum(r => r.Field<decimal>("Subtotal"));
            SaveFullOrder(customerId, empId, DateTime.Parse(orderDate), totalAmount);
        }

        // --- Helper & Data Methods -------------------------------------------

        private void InitOrderDetailTable()
        {
            _orderDetailTable = new DataTable();
            _orderDetailTable.Columns.Add("ProductID", typeof(int));
            _orderDetailTable.Columns.Add("ProductName", typeof(string));
            _orderDetailTable.Columns.Add("UnitPrice", typeof(decimal));
            _orderDetailTable.Columns.Add("Quantity", typeof(int));
            _orderDetailTable.Columns.Add("Subtotal", typeof(decimal));
            dtgOrderDetail.DataSource = _orderDetailTable;
        }

        private void LoadProductsComboBox()
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT ProductID, ProductName, Price FROM Product";
                    using (var command = new SqlCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        cbProduct.Items.Clear();
                        while (reader.Read())
                        {
                            // Format: "ID|Name|Price" — parsed in btnAddItem_Click
                            cbProduct.Items.Add($"{reader["ProductID"]}|{reader["ProductName"]}|{reader["Price"]}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrderDetailData(int orderIdToLoad)
        {
            _orderDetailTable.Rows.Clear();
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT od.ProductID, p.ProductName, p.Price AS UnitPrice, " +
                                 "od.QuantitySold AS Quantity, (p.Price * od.QuantitySold) AS Subtotal " +
                                 "FROM OrderDetail od " +
                                 "LEFT JOIN Product p ON od.ProductID = p.ProductID " +
                                 "WHERE od.OrderID = @orderId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", orderIdToLoad);
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DataRow row = _orderDetailTable.NewRow();
                                row["ProductID"] = reader["ProductID"];
                                row["ProductName"] = reader["ProductName"]?.ToString() ?? string.Empty;
                                row["UnitPrice"] = reader["UnitPrice"];
                                row["Quantity"] = reader["Quantity"];
                                row["Subtotal"] = reader["Subtotal"];
                                _orderDetailTable.Rows.Add(row);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in _orderDetailTable.Rows)
                total += Convert.ToDecimal(row["Subtotal"]);
            txtTotal.Text = total.ToString("F2");
        }

        private bool ValidateHeaderData(string customerIdText, string employeeIdText, string orderDate)
        {
            if (string.IsNullOrEmpty(customerIdText) || !int.TryParse(customerIdText, out _))
            {
                MessageBox.Show("Customer ID must be a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCustomer_ID.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(employeeIdText) || !int.TryParse(employeeIdText, out _))
            {
                MessageBox.Show("Employee ID must be a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmployee_ID.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(orderDate) || !DateTime.TryParse(orderDate, out _))
            {
                MessageBox.Show("Order date must be a valid date (yyyy-MM-dd)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtOrder_date.Focus();
                return false;
            }
            return true;
        }

        private bool ValidateData(string customerIdText, string employeeIdText, string orderDate, string totalText)
        {
            if (!ValidateHeaderData(customerIdText, employeeIdText, orderDate)) return false;
            if (string.IsNullOrEmpty(totalText) || !decimal.TryParse(totalText, out _))
            {
                MessageBox.Show("Total amount must be a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTotal.Focus();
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

        private void FlushOrderId()
        {
            this.orderId = 0;
            ChangeButtonStatus(false);
        }

        private void LoadOrderData()
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT o.OrderID, o.OrderDate, " +
                                 "o.EmployeeID, e.EmployeeName, " +
                                 "o.CustomerID, c.CustomerName, " +
                                 "o.TotalAmount " +
                                 "FROM Orders o " +
                                 "LEFT JOIN Employee e ON o.EmployeeID = e.EmployeeID " +
                                 "LEFT JOIN Customer c ON o.CustomerID = c.CustomerID";
                    var adapter = new SqlDataAdapter(sql, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dtgOrder.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearData()
        {
            FlushOrderId();
            txtCustomer_ID.Text = string.Empty;
            txtEmployee_ID.Text = string.Empty;
            txtOrder_date.Text = string.Empty;
            txtTotal.Text = string.Empty;
            _orderDetailTable.Rows.Clear();
            cbProduct.SelectedIndex = -1;
            txtOrderQty.Clear();
            txtCustomer_ID.Focus();
        }

        private bool CheckOrderExistence(int orderId)
        {
            bool isExist = false;
            var connection = DataConnection.GetConnection();
            if (connection == null) return false;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT * FROM Orders WHERE OrderID = @orderId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", orderId);
                        using (var reader = command.ExecuteReader())
                        {
                            isExist = reader.HasRows;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isExist;
        }

        private bool CheckCustomerExists(int customerId)
        {
            bool isExist = false;
            var connection = DataConnection.GetConnection();
            if (connection == null) return false;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT CustomerID FROM Customer WHERE CustomerID = @customerId";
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

        private bool CheckEmployeeExists(int employeeId)
        {
            bool isExist = false;
            var connection = DataConnection.GetConnection();
            if (connection == null) return false;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "SELECT EmployeeID FROM Employee WHERE EmployeeID = @employeeId";
                    using (var command = new SqlCommand(sql, connection))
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
                MessageBox.Show($"Error checking employee: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isExist;
        }

        private void SaveFullOrder(int customerId, int empId, DateTime orderDate, decimal totalAmount)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            int targetOrderId = orderId;

                            if (targetOrderId == 0)
                            {
                                // INSERT new order and get generated ID
                                string insertSql = "INSERT INTO Orders (OrderDate, EmployeeID, CustomerID, TotalAmount) " +
                                                   "VALUES (@orderDate, @empId, @customerId, @totalAmount); " +
                                                   "SELECT SCOPE_IDENTITY();";
                                using (var cmd = new SqlCommand(insertSql, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@orderDate", orderDate);
                                    cmd.Parameters.AddWithValue("@empId", empId);
                                    cmd.Parameters.AddWithValue("@customerId", customerId);
                                    cmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                                    targetOrderId = Convert.ToInt32(cmd.ExecuteScalar());
                                }
                            }
                            else
                            {
                                // UPDATE existing order header
                                string updateSql = "UPDATE Orders SET OrderDate = @orderDate, EmployeeID = @empId, " +
                                                   "CustomerID = @customerId, TotalAmount = @totalAmount " +
                                                   "WHERE OrderID = @orderId";
                                using (var cmd = new SqlCommand(updateSql, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@orderDate", orderDate);
                                    cmd.Parameters.AddWithValue("@empId", empId);
                                    cmd.Parameters.AddWithValue("@customerId", customerId);
                                    cmd.Parameters.AddWithValue("@totalAmount", totalAmount);
                                    cmd.Parameters.AddWithValue("@orderId", targetOrderId);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // DELETE old order details then re-insert
                            string deleteSql = "DELETE FROM OrderDetail WHERE OrderID = @orderId";
                            using (var cmd = new SqlCommand(deleteSql, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@orderId", targetOrderId);
                                cmd.ExecuteNonQuery();
                            }

                            // INSERT all order detail rows
                            foreach (DataRow row in _orderDetailTable.Rows)
                            {
                                string detailSql = "INSERT INTO OrderDetail (OrderID, ProductID, QuantitySold) " +
                                                   "VALUES (@orderId, @productId, @qty)";
                                using (var cmd = new SqlCommand(detailSql, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@orderId", targetOrderId);
                                    cmd.Parameters.AddWithValue("@productId", Convert.ToInt32(row["ProductID"]));
                                    cmd.Parameters.AddWithValue("@qty", Convert.ToInt32(row["Quantity"]));
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show("Order saved successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadOrderData();
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddOrder(int customerId, int employeeId, DateTime orderDate, decimal totalAmount)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "INSERT INTO Orders (OrderDate, EmployeeID, CustomerID, TotalAmount) " +
                                 "VALUES (@orderDate, @employeeId, @customerId, @totalAmount)";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@orderDate", orderDate);
                        command.Parameters.AddWithValue("@employeeId", employeeId);
                        command.Parameters.AddWithValue("@customerId", customerId);
                        command.Parameters.AddWithValue("@totalAmount", totalAmount);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully added new order", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadOrderData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot add new order", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrder(int orderId, int customerId, int employeeId, DateTime orderDate, decimal totalAmount)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "UPDATE Orders SET OrderDate = @orderDate, " +
                                 "EmployeeID = @employeeId, " +
                                 "CustomerID = @customerId, " +
                                 "TotalAmount = @totalAmount " +
                                 "WHERE OrderID = @orderId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@orderDate", orderDate);
                        command.Parameters.AddWithValue("@employeeId", employeeId);
                        command.Parameters.AddWithValue("@customerId", customerId);
                        command.Parameters.AddWithValue("@totalAmount", totalAmount);
                        command.Parameters.AddWithValue("@orderId", orderId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully updated order", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadOrderData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot update order", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteOrder(int orderId)
        {
            var connection = DataConnection.GetConnection();
            if (connection == null) return;
            try
            {
                using (connection)
                {
                    connection.Open();
                    string sql = "DELETE FROM OrderDetail WHERE OrderID = @orderId; " +
                                 "DELETE FROM Orders WHERE OrderID = @orderId";
                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", orderId);
                        int result = command.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Successfully deleted order", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearData();
                            LoadOrderData();
                        }
                        else
                        {
                            MessageBox.Show("Cannot delete order", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchOrder(string search)
        {
            if (string.IsNullOrEmpty(search))
            {
                LoadOrderData();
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
                        string query = "SELECT o.OrderID, o.OrderDate, " +
                                       "o.EmployeeID, e.EmployeeName, " +
                                       "o.CustomerID, c.CustomerName, " +
                                       "o.TotalAmount " +
                                       "FROM Orders o " +
                                       "LEFT JOIN Employee e ON o.EmployeeID = e.EmployeeID " +
                                       "LEFT JOIN Customer c ON o.CustomerID = c.CustomerID " +
                                       "WHERE CAST(o.OrderID AS nvarchar) LIKE @search " +
                                       "OR e.EmployeeName LIKE @search " +
                                       "OR c.CustomerName LIKE @search " +
                                       "OR CONVERT(nvarchar, o.OrderDate, 23) LIKE @search " +
                                       "OR CAST(o.TotalAmount AS nvarchar) LIKE @search";
                        var adapter = new SqlDataAdapter(query, connection);
                        adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dtgOrder.DataSource = table;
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