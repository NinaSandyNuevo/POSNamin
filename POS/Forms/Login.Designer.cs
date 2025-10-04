namespace POS_UI
{
    partial class Login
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
            SATAUiFramework.BorderRadius borderRadius1 = new SATAUiFramework.BorderRadius();
            SATAUiFramework.BorderRadius borderRadius2 = new SATAUiFramework.BorderRadius();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel1 = new Panel();
            sataPanel2 = new SATAUiFramework.SATAPanel();
            label6 = new Label();
            label7 = new Label();
            pictureBox2 = new PictureBox();
            sataPanel1 = new SATAUiFramework.SATAPanel();
            cbAdmin = new CheckBox();
            label2 = new Label();
            btnLogin = new FrameworkTest.SATAButton();
            label3 = new Label();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            txtPassword = new SATATextBox();
            txtUsername = new SATATextBox();
            pictureBox1 = new PictureBox();
            sataEllipseControl1 = new SATAUiFramework.Controls.SATAEllipseControl();
            Exit = new Label();
            panel1.SuspendLayout();
            sataPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            sataPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(sataPanel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1440, 796);
            panel1.TabIndex = 15;
            // 
            // sataPanel2
            // 
            sataPanel2.BackColor2 = Color.White;
            sataPanel2.BorderColor = Color.Black;
            borderRadius1.BottomLeft = 10;
            borderRadius1.BottomRight = 10;
            borderRadius1.TopLeft = 10;
            borderRadius1.TopRight = 10;
            sataPanel2.BorderRadius = borderRadius1;
            sataPanel2.BorderThickness = 0;
            sataPanel2.Controls.Add(Exit);
            sataPanel2.Controls.Add(label6);
            sataPanel2.Controls.Add(label7);
            sataPanel2.Controls.Add(pictureBox2);
            sataPanel2.Controls.Add(sataPanel1);
            sataPanel2.Controls.Add(pictureBox1);
            sataPanel2.Dock = DockStyle.Fill;
            sataPanel2.Location = new Point(0, 0);
            sataPanel2.Name = "sataPanel2";
            sataPanel2.Size = new Size(1440, 796);
            sataPanel2.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.FromArgb(73, 45, 33);
            label6.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(84, 26);
            label6.Name = "label6";
            label6.Size = new Size(64, 32);
            label6.TabIndex = 0;
            label6.Text = "Pour\r\n";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(73, 45, 33);
            label7.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(84, 43);
            label7.Name = "label7";
            label7.Size = new Size(71, 32);
            label7.TabIndex = 0;
            label7.Text = "Mate";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(73, 45, 33);
            pictureBox2.Image = EventDriven.Sales.App.Properties.Resources.Brown_Green_Cute_Duck_Simple_Project_Presentation_;
            pictureBox2.Location = new Point(-17, -4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(118, 100);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // sataPanel1
            // 
            sataPanel1.BackColor = Color.White;
            sataPanel1.BackColor2 = Color.White;
            sataPanel1.BorderColor = Color.Black;
            borderRadius2.BottomLeft = 10;
            borderRadius2.BottomRight = 10;
            borderRadius2.TopLeft = 10;
            borderRadius2.TopRight = 10;
            sataPanel1.BorderRadius = borderRadius2;
            sataPanel1.BorderThickness = 0;
            sataPanel1.Controls.Add(cbAdmin);
            sataPanel1.Controls.Add(label2);
            sataPanel1.Controls.Add(btnLogin);
            sataPanel1.Controls.Add(label3);
            sataPanel1.Controls.Add(label5);
            sataPanel1.Controls.Add(label4);
            sataPanel1.Controls.Add(label1);
            sataPanel1.Controls.Add(txtPassword);
            sataPanel1.Controls.Add(txtUsername);
            sataPanel1.Location = new Point(769, 139);
            sataPanel1.Name = "sataPanel1";
            sataPanel1.Size = new Size(635, 494);
            sataPanel1.TabIndex = 3;
            // 
            // cbAdmin
            // 
            cbAdmin.AutoSize = true;
            cbAdmin.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbAdmin.ForeColor = Color.DimGray;
            cbAdmin.Location = new Point(99, 344);
            cbAdmin.Name = "cbAdmin";
            cbAdmin.Size = new Size(90, 27);
            cbAdmin.TabIndex = 15;
            cbAdmin.Text = "Admin?";
            cbAdmin.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 40F, FontStyle.Bold);
            label2.Location = new Point(91, 9);
            label2.Name = "label2";
            label2.Size = new Size(502, 89);
            label2.TabIndex = 0;
            label2.Text = "Welcome Back!";
            // 
            // btnLogin
            // 
            btnLogin.ButtonText = "Login";
            btnLogin.CheckedBackground = Color.FromArgb(119, 71, 47);
            btnLogin.CheckedForeColor = Color.White;
            btnLogin.CheckedImageTint = Color.White;
            btnLogin.CheckedOutline = Color.Transparent;
            btnLogin.CustomDialogResult = DialogResult.None;
            btnLogin.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.HoverBackground = Color.FromArgb(119, 71, 47);
            btnLogin.HoverForeColor = Color.White;
            btnLogin.HoverImage = null;
            btnLogin.HoverImageTint = Color.White;
            btnLogin.HoverOutline = Color.Empty;
            btnLogin.Image = null;
            btnLogin.ImageAutoCenter = true;
            btnLogin.ImageExpand = new Point(0, 0);
            btnLogin.ImageOffset = new Point(0, 0);
            btnLogin.ImageTint = Color.White;
            btnLogin.IsToggleButton = false;
            btnLogin.IsToggled = false;
            btnLogin.Location = new Point(91, 379);
            btnLogin.Margin = new Padding(6, 4, 6, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.NormalBackground = Color.FromArgb(136, 88, 61);
            btnLogin.NormalForeColor = Color.White;
            btnLogin.NormalOutline = Color.Empty;
            btnLogin.OutlineThickness = 2F;
            btnLogin.PressedBackground = Color.FromArgb(119, 71, 47);
            btnLogin.PressedForeColor = Color.White;
            btnLogin.PressedImageTint = Color.White;
            btnLogin.PressedOutline = Color.Empty;
            btnLogin.Rounding = new Padding(5);
            btnLogin.Size = new Size(452, 47);
            btnLogin.TabIndex = 14;
            btnLogin.TextAutoCenter = true;
            btnLogin.TextOffset = new Point(0, 0);
            btnLogin.Click += btnLogin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Gray;
            label3.Location = new Point(111, 98);
            label3.Name = "label3";
            label3.Size = new Size(450, 28);
            label3.TabIndex = 0;
            label3.Text = "Please enter your username and password to login";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label5.ForeColor = Color.LightGray;
            label5.Location = new Point(86, 114);
            label5.Name = "label5";
            label5.Size = new Size(574, 32);
            label5.TabIndex = 0;
            label5.Text = "________________________________________________________";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(83, 158);
            label4.Name = "label4";
            label4.Size = new Size(124, 32);
            label4.TabIndex = 0;
            label4.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(86, 250);
            label1.Name = "label1";
            label1.Size = new Size(115, 32);
            label1.TabIndex = 0;
            label1.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BackgroundImageLayout = ImageLayout.Zoom;
            txtPassword.BorderColor = Color.Gainsboro;
            txtPassword.BorderFocusColor = Color.FromArgb(119, 71, 47);
            txtPassword.BorderRadius = 4;
            txtPassword.BorderSize = 1;
            txtPassword.Font = new Font("Segoe UI", 13F);
            txtPassword.ForeColor = Color.FromArgb(38, 49, 64);
            txtPassword.Icon = (Image)resources.GetObject("txtPassword.Icon");
            txtPassword.IconSize = new Size(20, 20);
            txtPassword.Location = new Point(91, 286);
            txtPassword.Margin = new Padding(5);
            txtPassword.Multiline = false;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = true;
            txtPassword.PlaceholderColor = Color.Silver;
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(452, 48);
            txtPassword.TabIndex = 11;
            txtPassword.Texts = "";
            txtPassword.UnderlinedStyle = false;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BackgroundImageLayout = ImageLayout.Zoom;
            txtUsername.BorderColor = Color.Gainsboro;
            txtUsername.BorderFocusColor = Color.FromArgb(119, 71, 47);
            txtUsername.BorderRadius = 4;
            txtUsername.BorderSize = 1;
            txtUsername.Font = new Font("Segoe UI", 13F);
            txtUsername.ForeColor = Color.FromArgb(38, 49, 64);
            txtUsername.Icon = (Image)resources.GetObject("txtUsername.Icon");
            txtUsername.IconSize = new Size(20, 20);
            txtUsername.Location = new Point(91, 194);
            txtUsername.Multiline = false;
            txtUsername.Name = "txtUsername";
            txtUsername.PasswordChar = false;
            txtUsername.PlaceholderColor = Color.Silver;
            txtUsername.PlaceholderText = "Enter your username";
            txtUsername.Size = new Size(452, 48);
            txtUsername.TabIndex = 10;
            txtUsername.Texts = "";
            txtUsername.UnderlinedStyle = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Left;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(734, 796);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // sataEllipseControl1
            // 
            sataEllipseControl1.CornerRadius = 25;
            sataEllipseControl1.TargetControl = this;
            // 
            // Exit
            // 
            Exit.AutoSize = true;
            Exit.Font = new Font("Segoe UI", 12F);
            Exit.ForeColor = Color.Gray;
            Exit.Location = new Point(740, 759);
            Exit.Name = "Exit";
            Exit.Size = new Size(43, 28);
            Exit.TabIndex = 16;
            Exit.Text = "Exit";
            Exit.Click += Exit_Click;
            // 
            // Login
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(1440, 796);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            sataPanel2.ResumeLayout(false);
            sataPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            sataPanel1.ResumeLayout(false);
            sataPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private SATAUiFramework.SATAPanel sataPanel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private SATAUiFramework.SATAPanel sataPanel1;
        private FrameworkTest.SATAButton btnLogin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private SATATextBox txtPassword;
        private SATATextBox txtUsername;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private Label label6;
        private CheckBox cbAdmin;
        private PictureBox pictureBox2;
        private Label label7;
        private SATAUiFramework.Controls.SATAEllipseControl sataEllipseControl1;
        private Label Exit;
    }
}

