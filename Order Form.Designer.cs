namespace ASM_template
{
    partial class Order_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dtgOrder = new DataGridView();
            dtgOrderDetail = new DataGridView();
            btnBack = new Button();
            txtSearch = new TextBox();
            lblEmployeeList = new Label();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            btnSaveOrder = new Button();
            txtOrder_date = new MaskedTextBox();
            txtEmployee_ID = new MaskedTextBox();
            txtCustomer_ID = new MaskedTextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtTotal = new MaskedTextBox();
            label4 = new Label();
            lblOrderItems = new Label();
            lblProduct = new Label();
            lblQuantity = new Label();
            cbProduct = new ComboBox();
            txtOrderQty = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dtgOrder).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtgOrderDetail).BeginInit();
            SuspendLayout();
            // 
            // dtgOrder
            // 
            dtgOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgOrder.Location = new Point(413, 62);
            dtgOrder.Name = "dtgOrder";
            dtgOrder.RowHeadersWidth = 51;
            dtgOrder.Size = new Size(896, 180);
            dtgOrder.TabIndex = 40;
            dtgOrder.CellClick += dtgOrder_CellClick;
            // 
            // dtgOrderDetail
            // 
            dtgOrderDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgOrderDetail.Location = new Point(413, 258);
            dtgOrderDetail.Name = "dtgOrderDetail";
            dtgOrderDetail.RowHeadersWidth = 51;
            dtgOrderDetail.Size = new Size(896, 390);
            dtgOrderDetail.TabIndex = 60;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(22, 580);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(76, 29);
            btnBack.TabIndex = 39;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(514, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(795, 27);
            txtSearch.TabIndex = 38;
            txtSearch.KeyUp += txtSearch_KeyUp;
            // 
            // lblEmployeeList
            // 
            lblEmployeeList.AutoSize = true;
            lblEmployeeList.Location = new Point(413, 12);
            lblEmployeeList.Name = "lblEmployeeList";
            lblEmployeeList.Size = new Size(51, 20);
            lblEmployeeList.TabIndex = 37;
            lblEmployeeList.Text = "search";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(190, 515);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 29);
            btnClear.TabIndex = 36;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(22, 515);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 29);
            btnDelete.TabIndex = 35;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(190, 465);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(90, 29);
            btnUpdate.TabIndex = 34;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(22, 465);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 29);
            btnAdd.TabIndex = 33;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtOrder_date
            // 
            txtOrder_date.Location = new Point(142, 134);
            txtOrder_date.Name = "txtOrder_date";
            txtOrder_date.Size = new Size(251, 27);
            txtOrder_date.TabIndex = 55;
            // 
            // txtEmployee_ID
            // 
            txtEmployee_ID.Location = new Point(142, 98);
            txtEmployee_ID.Name = "txtEmployee_ID";
            txtEmployee_ID.Size = new Size(251, 27);
            txtEmployee_ID.TabIndex = 54;
            // 
            // txtCustomer_ID
            // 
            txtCustomer_ID.Location = new Point(142, 62);
            txtCustomer_ID.Name = "txtCustomer_ID";
            txtCustomer_ID.Size = new Size(251, 27);
            txtCustomer_ID.TabIndex = 53;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 134);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 52;
            label3.Text = "Order date";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 98);
            label2.Name = "label2";
            label2.Size = new Size(94, 20);
            label2.TabIndex = 51;
            label2.Text = "Employee ID";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 65);
            label1.Name = "label1";
            label1.Size = new Size(91, 20);
            label1.TabIndex = 50;
            label1.Text = "Customer ID";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(142, 178);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(251, 27);
            txtTotal.TabIndex = 57;
            txtTotal.MaskInputRejected += maskedTextBox1_MaskInputRejected;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 178);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 56;
            label4.Text = "Total amount";
            // 
            // lblOrderItems
            // 
            lblOrderItems.AutoSize = true;
            lblOrderItems.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrderItems.Location = new Point(22, 222);
            lblOrderItems.Name = "lblOrderItems";
            lblOrderItems.Size = new Size(100, 20);
            lblOrderItems.TabIndex = 61;
            lblOrderItems.Text = "── Order Items ──";
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(28, 258);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(56, 20);
            lblProduct.TabIndex = 62;
            lblProduct.Text = "Product";
            // 
            // cbProduct
            // 
            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProduct.FormattingEnabled = true;
            cbProduct.Location = new Point(142, 255);
            cbProduct.Name = "cbProduct";
            cbProduct.Size = new Size(251, 28);
            cbProduct.TabIndex = 63;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(28, 296);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(63, 20);
            lblQuantity.TabIndex = 64;
            lblQuantity.Text = "Quantity";
            // 
            // txtOrderQty
            // 
            txtOrderQty.Location = new Point(142, 293);
            txtOrderQty.Name = "txtOrderQty";
            txtOrderQty.Size = new Size(120, 27);
            txtOrderQty.TabIndex = 65;
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(22, 338);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(100, 29);
            btnAddItem.TabIndex = 66;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Location = new Point(180, 338);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(120, 29);
            btnRemoveItem.TabIndex = 67;
            btnRemoveItem.Text = "Remove Item";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // btnSaveOrder
            // 
            btnSaveOrder.BackColor = Color.FromArgb(0, 122, 204);
            btnSaveOrder.ForeColor = Color.White;
            btnSaveOrder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSaveOrder.Location = new Point(22, 388);
            btnSaveOrder.Name = "btnSaveOrder";
            btnSaveOrder.Size = new Size(262, 47);
            btnSaveOrder.TabIndex = 68;
            btnSaveOrder.Text = "Save Order";
            btnSaveOrder.UseVisualStyleBackColor = false;
            btnSaveOrder.Click += btnSaveOrder_Click;
            // 
            // Order_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1338, 670);
            Controls.Add(dtgOrderDetail);
            Controls.Add(btnSaveOrder);
            Controls.Add(btnRemoveItem);
            Controls.Add(btnAddItem);
            Controls.Add(txtOrderQty);
            Controls.Add(lblQuantity);
            Controls.Add(cbProduct);
            Controls.Add(lblProduct);
            Controls.Add(lblOrderItems);
            Controls.Add(txtTotal);
            Controls.Add(label4);
            Controls.Add(txtOrder_date);
            Controls.Add(txtEmployee_ID);
            Controls.Add(txtCustomer_ID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtgOrder);
            Controls.Add(btnBack);
            Controls.Add(txtSearch);
            Controls.Add(lblEmployeeList);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Name = "Order_Form";
            Text = "Order_Form";
            Load += Order_Form_Load;
            ((System.ComponentModel.ISupportInitialize)dtgOrder).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtgOrderDetail).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dtgOrder;
        private DataGridView dtgOrderDetail;
        private Button btnBack;
        private TextBox txtSearch;
        private Label lblEmployeeList;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private Button btnSaveOrder;
        private MaskedTextBox txtOrder_date;
        private MaskedTextBox txtEmployee_ID;
        private MaskedTextBox txtCustomer_ID;
        private Label label3;
        private Label label2;
        private Label label1;
        private MaskedTextBox txtTotal;
        private Label label4;
        private Label lblOrderItems;
        private Label lblProduct;
        private Label lblQuantity;
        private ComboBox cbProduct;
        private TextBox txtOrderQty;
    }
}