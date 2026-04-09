namespace ASM_template
{
    partial class ManageCategory_Form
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
            btnBack = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            dtgCategory = new DataGridView();
            txtSearch = new TextBox();
            lblEmployeeList = new Label();
            txtFull_Name = new TextBox();
            txtCategory_ID = new TextBox();
            txtCategory_NAME = new Label();
            lblEmployeeCode = new Label();
            ((System.ComponentModel.ISupportInitialize)dtgCategory).BeginInit();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Location = new Point(40, 388);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(76, 29);
            btnBack.TabIndex = 26;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(296, 321);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(76, 29);
            btnClear.TabIndex = 25;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(40, 321);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(76, 29);
            btnDelete.TabIndex = 24;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(296, 270);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(76, 29);
            btnUpdate.TabIndex = 23;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(40, 270);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(76, 29);
            btnAdd.TabIndex = 22;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // dtgCategory
            // 
            dtgCategory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgCategory.Location = new Point(404, 67);
            dtgCategory.Name = "dtgCategory";
            dtgCategory.RowHeadersWidth = 51;
            dtgCategory.Size = new Size(719, 350);
            dtgCategory.TabIndex = 33;
            dtgCategory.CellClick += dtgCategory_CellClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(505, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(618, 27);
            txtSearch.TabIndex = 35;
            txtSearch.KeyUp += txtSearch_KeyUp;
            // 
            // lblEmployeeList
            // 
            lblEmployeeList.AutoSize = true;
            lblEmployeeList.Location = new Point(404, 23);
            lblEmployeeList.Name = "lblEmployeeList";
            lblEmployeeList.Size = new Size(51, 20);
            lblEmployeeList.TabIndex = 34;
            lblEmployeeList.Text = "search";
            // 
            // txtFull_Name
            // 
            txtFull_Name.Location = new Point(153, 102);
            txtFull_Name.Name = "txtFull_Name";
            txtFull_Name.Size = new Size(219, 27);
            txtFull_Name.TabIndex = 39;
            // 
            // txtCategory_ID
            // 
            txtCategory_ID.Location = new Point(153, 67);
            txtCategory_ID.Name = "txtCategory_ID";
            txtCategory_ID.Size = new Size(219, 27);
            txtCategory_ID.TabIndex = 38;
            // 
            // txtCategory_NAME
            // 
            txtCategory_NAME.AutoSize = true;
            txtCategory_NAME.Location = new Point(38, 102);
            txtCategory_NAME.Name = "txtCategory_NAME";
            txtCategory_NAME.Size = new Size(110, 20);
            txtCategory_NAME.TabIndex = 37;
            txtCategory_NAME.Text = "Category name";
            // 
            // lblEmployeeCode
            // 
            lblEmployeeCode.AutoSize = true;
            lblEmployeeCode.Location = new Point(38, 67);
            lblEmployeeCode.Name = "lblEmployeeCode";
            lblEmployeeCode.Size = new Size(88, 20);
            lblEmployeeCode.TabIndex = 36;
            lblEmployeeCode.Text = "Catagory ID";
            // 
            // ManageCategory_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1152, 450);
            Controls.Add(txtFull_Name);
            Controls.Add(txtCategory_ID);
            Controls.Add(txtCategory_NAME);
            Controls.Add(lblEmployeeCode);
            Controls.Add(txtSearch);
            Controls.Add(lblEmployeeList);
            Controls.Add(dtgCategory);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Name = "ManageCategory_Form";
            Text = "ManageCategory_Form";
            Load += ManageCategory_Form_Load;
            ((System.ComponentModel.ISupportInitialize)dtgCategory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dtgCategory;
        private TextBox txtSearch;
        private Label lblEmployeeList;
        private TextBox txtFull_Name;
        private TextBox txtCategory_ID;
        private Label txtCategory_NAME;
        private Label lblEmployeeCode;
    }
}