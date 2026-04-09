namespace ASM_template
{
    partial class Manage_Product_Form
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
            dtgProduct = new DataGridView();
            btnBack = new Button();
            txtSearch = new TextBox();
            lblEmployeeList = new Label();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtProduct_Code = new MaskedTextBox();
            txtProcduct_Name = new MaskedTextBox();
            txtPrice = new MaskedTextBox();
            txtUnit = new MaskedTextBox();
            txtCategory = new MaskedTextBox();
            cbProduct_img = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dtgProduct).BeginInit();
            SuspendLayout();
            // 
            // dtgProduct
            // 
            dtgProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgProduct.Location = new Point(411, 54);
            dtgProduct.Name = "dtgProduct";
            dtgProduct.RowHeadersWidth = 51;
            dtgProduct.Size = new Size(1092, 350);
            dtgProduct.TabIndex = 40;
            dtgProduct.CellClick += dtgProduct_CellClick;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(20, 403);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(76, 29);
            btnBack.TabIndex = 39;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(512, 9);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(991, 27);
            txtSearch.TabIndex = 38;
            txtSearch.KeyUp += txtSearch_KeyUp;
            // 
            // lblEmployeeList
            // 
            lblEmployeeList.AutoSize = true;
            lblEmployeeList.Location = new Point(411, 12);
            lblEmployeeList.Name = "lblEmployeeList";
            lblEmployeeList.Size = new Size(51, 20);
            lblEmployeeList.TabIndex = 37;
            lblEmployeeList.Text = "search";
            lblEmployeeList.Click += lblEmployeeList_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(309, 350);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(76, 29);
            btnClear.TabIndex = 36;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(20, 350);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(76, 29);
            btnDelete.TabIndex = 35;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(309, 299);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(76, 29);
            btnUpdate.TabIndex = 34;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 299);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(76, 29);
            btnAdd.TabIndex = 33;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 81);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 41;
            label1.Text = "Product code";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 114);
            label2.Name = "label2";
            label2.Size = new Size(104, 20);
            label2.TabIndex = 42;
            label2.Text = "Product Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 150);
            label3.Name = "label3";
            label3.Size = new Size(41, 20);
            label3.TabIndex = 43;
            label3.Text = "Price";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 183);
            label4.Name = "label4";
            label4.Size = new Size(106, 20);
            label4.TabIndex = 44;
            label4.Text = "Product image";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 216);
            label5.Name = "label5";
            label5.Size = new Size(36, 20);
            label5.TabIndex = 45;
            label5.Text = "Unit";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 259);
            label6.Name = "label6";
            label6.Size = new Size(69, 20);
            label6.TabIndex = 46;
            label6.Text = "Category";
            // 
            // txtProduct_Code
            // 
            txtProduct_Code.Location = new Point(134, 78);
            txtProduct_Code.Name = "txtProduct_Code";
            txtProduct_Code.Size = new Size(251, 27);
            txtProduct_Code.TabIndex = 47;
            // 
            // txtProcduct_Name
            // 
            txtProcduct_Name.Location = new Point(134, 114);
            txtProcduct_Name.Name = "txtProcduct_Name";
            txtProcduct_Name.Size = new Size(251, 27);
            txtProcduct_Name.TabIndex = 48;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(134, 150);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(251, 27);
            txtPrice.TabIndex = 49;
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(134, 216);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(251, 27);
            txtUnit.TabIndex = 50;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(134, 252);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(251, 27);
            txtCategory.TabIndex = 51;
            // 
            // cbProduct_img
            // 
            cbProduct_img.FormattingEnabled = true;
            cbProduct_img.Location = new Point(134, 183);
            cbProduct_img.Name = "cbProduct_img";
            cbProduct_img.Size = new Size(251, 28);
            cbProduct_img.TabIndex = 52;
            // 
            // Manage_Product_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1532, 450);
            Controls.Add(cbProduct_img);
            Controls.Add(txtCategory);
            Controls.Add(txtUnit);
            Controls.Add(txtPrice);
            Controls.Add(txtProcduct_Name);
            Controls.Add(txtProduct_Code);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtgProduct);
            Controls.Add(btnBack);
            Controls.Add(txtSearch);
            Controls.Add(lblEmployeeList);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Name = "Manage_Product_Form";
            Text = "Manage_Product_Form";
            Load += Manage_Product_Form_Load;
            ((System.ComponentModel.ISupportInitialize)dtgProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dtgProduct;
        private Button btnBack;
        private TextBox txtSearch;
        private Label lblEmployeeList;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private MaskedTextBox txtProduct_Code;
        private MaskedTextBox txtProcduct_Name;
        private MaskedTextBox txtPrice;
        private MaskedTextBox txtUnit;
        private MaskedTextBox txtCategory;
        private ComboBox cbProduct_img;
    }
}