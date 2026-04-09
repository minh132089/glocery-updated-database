namespace ASM_template
{
    partial class Login_Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtUsername = new Label();
            tbUsername = new TextBox();
            btnLogin = new Button();
            cbbRole = new ComboBox();
            btnClear = new Button();
            tbPassword = new TextBox();
            txtPassword = new Label();
            txtRole = new Label();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.AutoSize = true;
            txtUsername.Location = new Point(170, 143);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(82, 20);
            txtUsername.TabIndex = 0;
            txtUsername.Text = "Username: ";
            // 
            // tbUsername
            // 
            tbUsername.Location = new Point(249, 139);
            tbUsername.Margin = new Padding(3, 4, 3, 4);
            tbUsername.Name = "tbUsername";
            tbUsername.Size = new Size(259, 27);
            tbUsername.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(249, 281);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(86, 31);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // cbbRole
            // 
            cbbRole.FormattingEnabled = true;
            cbbRole.Location = new Point(249, 243);
            cbbRole.Margin = new Padding(3, 4, 3, 4);
            cbbRole.Name = "cbbRole";
            cbbRole.Size = new Size(259, 28);
            cbbRole.TabIndex = 3;
            cbbRole.SelectedIndexChanged += cbbRole_SelectedIndexChanged;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(422, 281);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(86, 31);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(249, 188);
            tbPassword.Margin = new Padding(3, 4, 3, 4);
            tbPassword.Name = "tbPassword";
            tbPassword.PasswordChar = '*';
            tbPassword.Size = new Size(259, 27);
            tbPassword.TabIndex = 5;
            tbPassword.TextChanged += tbPassword_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.AutoSize = true;
            txtPassword.Location = new Point(170, 192);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(77, 20);
            txtPassword.TabIndex = 4;
            txtPassword.Text = "Password: ";
            // 
            // txtRole
            // 
            txtRole.AutoSize = true;
            txtRole.Location = new Point(170, 247);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(46, 20);
            txtRole.TabIndex = 7;
            txtRole.Text = "Role: ";
            // 
            // Login_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(txtRole);
            Controls.Add(btnClear);
            Controls.Add(tbPassword);
            Controls.Add(txtPassword);
            Controls.Add(cbbRole);
            Controls.Add(btnLogin);
            Controls.Add(tbUsername);
            Controls.Add(txtUsername);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Login_Form";
            Text = "Login";
            Load += Login_Form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtUsername;
        private TextBox tbUsername;
        private Button btnLogin;
        private ComboBox cbbRole;
        private Button btnClear;
        private TextBox tbPassword;
        private Label txtPassword;
        private Label txtRole;
    }
}
