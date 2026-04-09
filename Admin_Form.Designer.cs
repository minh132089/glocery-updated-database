namespace ASM_template
{
    partial class Admin_Form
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
            gbAdminFeature = new Label();
            btnManageEmployee = new Button();
            btnManageProduct = new Button();
            btnManageOrder = new Button();
            btnManageCategory = new Button();
            btnManageImport = new Button();
            btnViewStatistic = new Button();
            btnManager_Customer = new Button();
            btnLog_out = new Button();
            btnChangePassword = new Button();
            SuspendLayout();
            // 
            // gbAdminFeature
            // 
            gbAdminFeature.AutoSize = true;
            gbAdminFeature.Location = new Point(407, 37);
            gbAdminFeature.Name = "gbAdminFeature";
            gbAdminFeature.Size = new Size(104, 20);
            gbAdminFeature.TabIndex = 0;
            gbAdminFeature.Text = "Admin feature";
            // 
            // btnManageEmployee
            // 
            btnManageEmployee.Location = new Point(147, 98);
            btnManageEmployee.Name = "btnManageEmployee";
            btnManageEmployee.Size = new Size(233, 81);
            btnManageEmployee.TabIndex = 1;
            btnManageEmployee.Text = "Manage Employee ";
            btnManageEmployee.UseVisualStyleBackColor = true;
            btnManageEmployee.Click += btnManageEmployee_Click;
            // 
            // btnManageProduct
            // 
            btnManageProduct.Location = new Point(528, 98);
            btnManageProduct.Name = "btnManageProduct";
            btnManageProduct.Size = new Size(233, 81);
            btnManageProduct.TabIndex = 2;
            btnManageProduct.Text = "Manage Product ";
            btnManageProduct.UseVisualStyleBackColor = true;
            btnManageProduct.Click += btnManageProduct_Click;
            // 
            // btnManageOrder
            // 
            btnManageOrder.Location = new Point(528, 203);
            btnManageOrder.Name = "btnManageOrder";
            btnManageOrder.Size = new Size(233, 81);
            btnManageOrder.TabIndex = 4;
            btnManageOrder.Text = "Manage Order ";
            btnManageOrder.UseVisualStyleBackColor = true;
            btnManageOrder.Click += btnManageOrder_Click;
            // 
            // btnManageCategory
            // 
            btnManageCategory.Location = new Point(147, 203);
            btnManageCategory.Name = "btnManageCategory";
            btnManageCategory.Size = new Size(233, 81);
            btnManageCategory.TabIndex = 3;
            btnManageCategory.Text = "Manage Category ";
            btnManageCategory.UseVisualStyleBackColor = true;
            btnManageCategory.Click += btnManageCategory_Click;
            // 
            // btnManageImport
            // 
            btnManageImport.Location = new Point(147, 309);
            btnManageImport.Name = "btnManageImport";
            btnManageImport.Size = new Size(233, 81);
            btnManageImport.TabIndex = 5;
            btnManageImport.Text = "Manage Import ";
            btnManageImport.UseVisualStyleBackColor = true;
            btnManageImport.Click += btnManageImport_Click;
            // 
            // btnViewStatistic
            // 
            btnViewStatistic.Location = new Point(147, 432);
            btnViewStatistic.Name = "btnViewStatistic";
            btnViewStatistic.Size = new Size(614, 81);
            btnViewStatistic.TabIndex = 7;
            btnViewStatistic.Text = "View Statistic ";
            btnViewStatistic.UseVisualStyleBackColor = true;
            btnViewStatistic.Click += btnViewStatistic_Click;
            // 
            // btnManager_Customer
            // 
            btnManager_Customer.Location = new Point(528, 309);
            btnManager_Customer.Name = "btnManager_Customer";
            btnManager_Customer.Size = new Size(233, 81);
            btnManager_Customer.TabIndex = 8;
            btnManager_Customer.Text = "Manage Customer ";
            btnManager_Customer.UseVisualStyleBackColor = true;
            btnManager_Customer.Click += btnManager_Customer_Click;
            // 
            // btnLog_out
            // 
            btnLog_out.Location = new Point(387, 541);
            btnLog_out.Name = "btnLog_out";
            btnLog_out.Size = new Size(169, 47);
            btnLog_out.TabIndex = 9;
            btnLog_out.Text = "Log out";
            btnLog_out.UseVisualStyleBackColor = true;
            btnLog_out.Click += btnLog_out_Click;
            // 
            // btnChangePassword
            // 
            btnChangePassword.Location = new Point(170, 541);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(169, 47);
            btnChangePassword.TabIndex = 10;
            btnChangePassword.Text = "Change Password";
            btnChangePassword.UseVisualStyleBackColor = true;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // Admin_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(btnChangePassword);
            Controls.Add(btnLog_out);
            Controls.Add(btnManager_Customer);
            Controls.Add(btnViewStatistic);
            Controls.Add(btnManageImport);
            Controls.Add(btnManageOrder);
            Controls.Add(btnManageCategory);
            Controls.Add(btnManageProduct);
            Controls.Add(btnManageEmployee);
            Controls.Add(gbAdminFeature);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Admin_Form";
            Text = "Admin Form";
            Load += Admin_Form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label gbAdminFeature;
        private Button btnManageEmployee;
        private Button btnManageProduct;
        private Button btnManageOrder;
        private Button btnManageCategory;
        private Button btnManageImport;
        private Button btnViewStatistic;
        private Button btnManager_Customer;
        private Button btnLog_out;
        private Button btnChangePassword;
    }
}