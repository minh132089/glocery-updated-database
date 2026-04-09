namespace ASM_template
{
    partial class MangeEmployee_Form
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
            lblEmployeeCode = new Label();
            lblEmployeeName = new Label();
            lblPosition = new Label();
            lblAuthorityLevel = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnBack = new Button();
            label7 = new Label();
            lblEmployeeList = new Label();
            txtEmployeeCode = new TextBox();
            txtEmployeeName = new TextBox();
            texttxtEmployeePositionBox3 = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtSearch = new TextBox();
            dtgEmployee = new DataGridView();
            label9 = new Label();
            cbAuthorityLevel = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dtgEmployee).BeginInit();
            SuspendLayout();
            // 
            // lblEmployeeCode
            // 
            lblEmployeeCode.AutoSize = true;
            lblEmployeeCode.Location = new Point(53, 83);
            lblEmployeeCode.Name = "lblEmployeeCode";
            lblEmployeeCode.Size = new Size(42, 20);
            lblEmployeeCode.TabIndex = 0;
            lblEmployeeCode.Text = "code";
            // 
            // lblEmployeeName
            // 
            lblEmployeeName.AutoSize = true;
            lblEmployeeName.Location = new Point(53, 118);
            lblEmployeeName.Name = "lblEmployeeName";
            lblEmployeeName.Size = new Size(72, 20);
            lblEmployeeName.TabIndex = 1;
            lblEmployeeName.Text = "FullName";
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Location = new Point(53, 160);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(61, 20);
            lblPosition.TabIndex = 2;
            lblPosition.Text = "Position";
            // 
            // lblAuthorityLevel
            // 
            lblAuthorityLevel.AutoSize = true;
            lblAuthorityLevel.Location = new Point(53, 204);
            lblAuthorityLevel.Name = "lblAuthorityLevel";
            lblAuthorityLevel.Size = new Size(39, 20);
            lblAuthorityLevel.TabIndex = 3;
            lblAuthorityLevel.Text = "Role";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(53, 252);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(78, 20);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "UserName";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(53, 299);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 20);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(69, 353);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(76, 29);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(325, 353);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(76, 29);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(69, 404);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(76, 29);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(325, 404);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(76, 29);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(27, 452);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(76, 29);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(53, 41);
            label7.Name = "label7";
            label7.Size = new Size(105, 20);
            label7.TabIndex = 11;
            label7.Text = "Employee info";
            // 
            // lblEmployeeList
            // 
            lblEmployeeList.AutoSize = true;
            lblEmployeeList.Location = new Point(419, 41);
            lblEmployeeList.Name = "lblEmployeeList";
            lblEmployeeList.Size = new Size(98, 20);
            lblEmployeeList.TabIndex = 12;
            lblEmployeeList.Text = "Employee list";
            // 
            // txtEmployeeCode
            // 
            txtEmployeeCode.Location = new Point(146, 83);
            txtEmployeeCode.Name = "txtEmployeeCode";
            txtEmployeeCode.Size = new Size(255, 27);
            txtEmployeeCode.TabIndex = 13;
            // 
            // txtEmployeeName
            // 
            txtEmployeeName.Location = new Point(146, 118);
            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.Size = new Size(255, 27);
            txtEmployeeName.TabIndex = 14;
            // 
            // texttxtEmployeePositionBox3
            // 
            texttxtEmployeePositionBox3.Location = new Point(146, 160);
            texttxtEmployeePositionBox3.Name = "texttxtEmployeePositionBox3";
            texttxtEmployeePositionBox3.Size = new Size(255, 27);
            texttxtEmployeePositionBox3.TabIndex = 15;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(146, 249);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(255, 27);
            txtUsername.TabIndex = 16;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(146, 292);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(255, 27);
            txtPassword.TabIndex = 17;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(523, 34);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(603, 27);
            txtSearch.TabIndex = 18;
            // 
            // dtgEmployee
            // 
            dtgEmployee.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgEmployee.Location = new Point(419, 83);
            dtgEmployee.Name = "dtgEmployee";
            dtgEmployee.RowHeadersWidth = 51;
            dtgEmployee.Size = new Size(707, 350);
            dtgEmployee.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 9);
            label9.Name = "label9";
            label9.Size = new Size(133, 20);
            label9.TabIndex = 20;
            label9.Text = "Manage Employee";
            // 
            // cbAuthorityLevel
            // 
            cbAuthorityLevel.FormattingEnabled = true;
            cbAuthorityLevel.Location = new Point(146, 202);
            cbAuthorityLevel.Name = "cbAuthorityLevel";
            cbAuthorityLevel.Size = new Size(255, 28);
            cbAuthorityLevel.TabIndex = 21;
            // 
            // MangeEmployee_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1138, 493);
            Controls.Add(cbAuthorityLevel);
            Controls.Add(label9);
            Controls.Add(dtgEmployee);
            Controls.Add(txtSearch);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(texttxtEmployeePositionBox3);
            Controls.Add(txtEmployeeName);
            Controls.Add(txtEmployeeCode);
            Controls.Add(lblEmployeeList);
            Controls.Add(label7);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(lblAuthorityLevel);
            Controls.Add(lblPosition);
            Controls.Add(lblEmployeeName);
            Controls.Add(lblEmployeeCode);
            Name = "MangeEmployee_Form";
            Text = "MangeEmployee_Form";
            Load += ManageEmployee_Load;
            ((System.ComponentModel.ISupportInitialize)dtgEmployee).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmployeeCode;
        private Label lblEmployeeName;
        private Label lblPosition;
        private Label lblAuthorityLevel;
        private Label lblUsername;
        private Label lblPassword;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnBack;
        private Label label7;
        private Label lblEmployeeList;
        private TextBox txtEmployeeCode;
        private TextBox txtEmployeeName;
        private TextBox texttxtEmployeePositionBox3;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtSearch;
        private DataGridView dtgEmployee;
        private Label label9;
        private ComboBox cbAuthorityLevel;
    }
}