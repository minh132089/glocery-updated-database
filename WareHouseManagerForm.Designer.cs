namespace ASM_template
{
    partial class WareHouseManagerForm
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
            btnProduct = new Button();
            btnLog_out = new Button();
            btnChangePassword = new Button();
            SuspendLayout();
            // 
            // btnProduct
            // 
            btnProduct.Location = new Point(344, 133);
            btnProduct.Name = "btnProduct";
            btnProduct.Size = new Size(225, 87);
            btnProduct.TabIndex = 0;
            btnProduct.Text = "Product";
            btnProduct.UseVisualStyleBackColor = true;
            btnProduct.Click += btnProduct_Click;
            // 
            // btnLog_out
            // 
            btnLog_out.Location = new Point(373, 277);
            btnLog_out.Name = "btnLog_out";
            btnLog_out.Size = new Size(169, 47);
            btnLog_out.TabIndex = 10;
            btnLog_out.Text = "Log out";
            btnLog_out.UseVisualStyleBackColor = true;
            btnLog_out.Click += btnLog_out_Click;
            // 
            // btnChangePassword
            // 
            btnChangePassword.Location = new Point(373, 220);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(169, 47);
            btnChangePassword.TabIndex = 11;
            btnChangePassword.Text = "Change Password";
            btnChangePassword.UseVisualStyleBackColor = true;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // WareHouseManagerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(btnChangePassword);
            Controls.Add(btnLog_out);
            Controls.Add(btnProduct);
            Margin = new Padding(3, 4, 3, 4);
            Name = "WareHouseManagerForm";
            Text = "WareHouseManagerForm";
            Load += WareHouseManagerForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnProduct;
        private Button btnLog_out;
        private Button btnChangePassword;
    }
}