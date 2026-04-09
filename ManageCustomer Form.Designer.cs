namespace ASM_template
{
    partial class ManageCustomer_Form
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
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            lblEmployeeList = new Label();
            btnBack = new Button();
            lblAddress = new Label();
            lblEmail = new Label();
            lblEmployeeName = new Label();
            lblEmployeeCode = new Label();
            label1 = new Label();
            txtCode = new TextBox();
            txtFull_Name = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtAddress = new TextBox();
            dtgCustomer = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dtgCustomer).BeginInit();
            SuspendLayout();
            // 
            // btnClear
            // 
            btnClear.Location = new Point(295, 362);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(76, 29);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(39, 362);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(76, 29);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(295, 311);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(76, 29);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(39, 311);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(76, 29);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(531, 35);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(831, 27);
            txtSearch.TabIndex = 20;
            txtSearch.KeyUp += txtSearch_KeyUp;
            // 
            // lblEmployeeList
            // 
            lblEmployeeList.AutoSize = true;
            lblEmployeeList.Location = new Point(430, 35);
            lblEmployeeList.Name = "lblEmployeeList";
            lblEmployeeList.Size = new Size(51, 20);
            lblEmployeeList.TabIndex = 19;
            lblEmployeeList.Text = "search";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(39, 429);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(76, 29);
            btnBack.TabIndex = 21;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(42, 249);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(62, 20);
            lblAddress.TabIndex = 25;
            lblAddress.Text = "Address";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(40, 214);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 20);
            lblEmail.TabIndex = 24;
            lblEmail.Text = "Email";
            // 
            // lblEmployeeName
            // 
            lblEmployeeName.AutoSize = true;
            lblEmployeeName.Location = new Point(42, 140);
            lblEmployeeName.Name = "lblEmployeeName";
            lblEmployeeName.Size = new Size(72, 20);
            lblEmployeeName.TabIndex = 23;
            lblEmployeeName.Text = "FullName";
            // 
            // lblEmployeeCode
            // 
            lblEmployeeCode.AutoSize = true;
            lblEmployeeCode.Location = new Point(42, 105);
            lblEmployeeCode.Name = "lblEmployeeCode";
            lblEmployeeCode.Size = new Size(109, 20);
            lblEmployeeCode.TabIndex = 22;
            lblEmployeeCode.Text = "Customer code";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 177);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 26;
            label1.Text = "Phone";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(157, 105);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(255, 27);
            txtCode.TabIndex = 27;
            txtCode.TextChanged += txtCode_TextChanged;
            // 
            // txtFull_Name
            // 
            txtFull_Name.Location = new Point(157, 140);
            txtFull_Name.Name = "txtFull_Name";
            txtFull_Name.Size = new Size(255, 27);
            txtFull_Name.TabIndex = 28;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(157, 177);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(255, 27);
            txtPhone.TabIndex = 29;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(157, 214);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(255, 27);
            txtEmail.TabIndex = 30;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(157, 247);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(255, 27);
            txtAddress.TabIndex = 31;
            // 
            // dtgCustomer
            // 
            dtgCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgCustomer.Location = new Point(430, 85);
            dtgCustomer.Name = "dtgCustomer";
            dtgCustomer.RowHeadersWidth = 51;
            dtgCustomer.Size = new Size(932, 350);
            dtgCustomer.TabIndex = 32;
            dtgCustomer.CellClick += dtgCustomer_CellClick;
            // 
            // ManageCustomer_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1389, 487);
            Controls.Add(dtgCustomer);
            Controls.Add(txtAddress);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtFull_Name);
            Controls.Add(txtCode);
            Controls.Add(label1);
            Controls.Add(lblAddress);
            Controls.Add(lblEmail);
            Controls.Add(lblEmployeeName);
            Controls.Add(lblEmployeeCode);
            Controls.Add(btnBack);
            Controls.Add(txtSearch);
            Controls.Add(lblEmployeeList);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Name = "ManageCustomer_Form";
            Text = "ManageCustomer_Form";
            Load += ManageCustomer_Form_Load;
            ((System.ComponentModel.ISupportInitialize)dtgCustomer).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private TextBox txtSearch;
        private Label lblEmployeeList;
        private Button btnBack;
        private Label lblAddress;
        private Label lblEmail;
        private Label lblEmployeeName;
        private Label lblEmployeeCode;
        private Label label1;
        private TextBox txtCode;
        private TextBox txtFull_Name;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private DataGridView dtgCustomer;
    }
}