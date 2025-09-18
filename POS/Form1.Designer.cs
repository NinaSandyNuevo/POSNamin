namespace POS_UI
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.sataEllipseControl1 = new SATAUiFramework.Controls.SATAEllipseControl();
            this.panel1 = new System.Windows.Forms.Panel();
            this.sataPanel2 = new SATAUiFramework.SATAPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.sataPanel1 = new SATAUiFramework.SATAPanel();
            this.btnLogin = new FrameworkTest.SATAButton();
            this.cuiCheckbox1 = new CuoreUI.Controls.cuiCheckbox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPassword = new SATATextBox();
            this.txtUsername = new SATATextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.sataPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.sataPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // sataEllipseControl1
            // 
            this.sataEllipseControl1.CornerRadius = 25;
            this.sataEllipseControl1.TargetControl = this;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.sataPanel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1440, 796);
            this.panel1.TabIndex = 15;
            // 
            // sataPanel2
            // 
            this.sataPanel2.BackColor2 = System.Drawing.Color.White;
            this.sataPanel2.BorderColor = System.Drawing.Color.Black;
            borderRadius1.BottomLeft = 10;
            borderRadius1.BottomRight = 10;
            borderRadius1.TopLeft = 10;
            borderRadius1.TopRight = 10;
            this.sataPanel2.BorderRadius = borderRadius1;
            this.sataPanel2.BorderThickness = 0;
            this.sataPanel2.Controls.Add(this.label2);
            this.sataPanel2.Controls.Add(this.sataPanel1);
            this.sataPanel2.Controls.Add(this.pictureBox1);
            this.sataPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sataPanel2.Location = new System.Drawing.Point(0, 0);
            this.sataPanel2.Name = "sataPanel2";
            this.sataPanel2.Size = new System.Drawing.Size(1440, 796);
            this.sataPanel2.TabIndex = 2;
            this.sataPanel2.Paint += new System.Windows.Forms.PaintEventHandler(this.sataPanel2_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(734, 796);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // sataPanel1
            // 
            this.sataPanel1.BackColor = System.Drawing.Color.White;
            this.sataPanel1.BackColor2 = System.Drawing.Color.White;
            this.sataPanel1.BorderColor = System.Drawing.Color.Black;
            borderRadius2.BottomLeft = 10;
            borderRadius2.BottomRight = 10;
            borderRadius2.TopLeft = 10;
            borderRadius2.TopRight = 10;
            this.sataPanel1.BorderRadius = borderRadius2;
            this.sataPanel1.BorderThickness = 0;
            this.sataPanel1.Controls.Add(this.btnLogin);
            this.sataPanel1.Controls.Add(this.cuiCheckbox1);
            this.sataPanel1.Controls.Add(this.label3);
            this.sataPanel1.Controls.Add(this.label5);
            this.sataPanel1.Controls.Add(this.label4);
            this.sataPanel1.Controls.Add(this.label1);
            this.sataPanel1.Controls.Add(this.txtPassword);
            this.sataPanel1.Controls.Add(this.txtUsername);
            this.sataPanel1.Location = new System.Drawing.Point(769, 139);
            this.sataPanel1.Name = "sataPanel1";
            this.sataPanel1.Size = new System.Drawing.Size(635, 494);
            this.sataPanel1.TabIndex = 3;
            // 
            // btnLogin
            // 
            this.btnLogin.ButtonText = "Login";
            this.btnLogin.CheckedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(71)))), ((int)(((byte)(47)))));
            this.btnLogin.CheckedForeColor = System.Drawing.Color.White;
            this.btnLogin.CheckedImageTint = System.Drawing.Color.White;
            this.btnLogin.CheckedOutline = System.Drawing.Color.Transparent;
            this.btnLogin.CustomDialogResult = System.Windows.Forms.DialogResult.None;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.HoverBackground = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(71)))), ((int)(((byte)(47)))));
            this.btnLogin.HoverForeColor = System.Drawing.Color.White;
            this.btnLogin.HoverImage = null;
            this.btnLogin.HoverImageTint = System.Drawing.Color.White;
            this.btnLogin.HoverOutline = System.Drawing.Color.Empty;
            this.btnLogin.Image = null;
            this.btnLogin.ImageAutoCenter = true;
            this.btnLogin.ImageExpand = new System.Drawing.Point(0, 0);
            this.btnLogin.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnLogin.ImageTint = System.Drawing.Color.White;
            this.btnLogin.IsToggleButton = false;
            this.btnLogin.IsToggled = false;
            this.btnLogin.Location = new System.Drawing.Point(91, 379);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.NormalBackground = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(88)))), ((int)(((byte)(61)))));
            this.btnLogin.NormalForeColor = System.Drawing.Color.White;
            this.btnLogin.NormalOutline = System.Drawing.Color.Empty;
            this.btnLogin.OutlineThickness = 2F;
            this.btnLogin.PressedBackground = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(71)))), ((int)(((byte)(47)))));
            this.btnLogin.PressedForeColor = System.Drawing.Color.White;
            this.btnLogin.PressedImageTint = System.Drawing.Color.White;
            this.btnLogin.PressedOutline = System.Drawing.Color.Empty;
            this.btnLogin.Rounding = new System.Windows.Forms.Padding(5);
            this.btnLogin.Size = new System.Drawing.Size(452, 47);
            this.btnLogin.TabIndex = 14;
            this.btnLogin.TextAutoCenter = true;
            this.btnLogin.TextOffset = new System.Drawing.Point(0, 0);
            // 
            // cuiCheckbox1
            // 
            this.cuiCheckbox1.Checked = false;
            this.cuiCheckbox1.CheckedForeground = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(64)))));
            this.cuiCheckbox1.CheckedOutlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(64)))));
            this.cuiCheckbox1.CheckedSymbolColor = System.Drawing.Color.White;
            this.cuiCheckbox1.Content = "Admin";
            this.cuiCheckbox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cuiCheckbox1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.cuiCheckbox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(64)))));
            this.cuiCheckbox1.Location = new System.Drawing.Point(91, 342);
            this.cuiCheckbox1.MinimumSize = new System.Drawing.Size(16, 16);
            this.cuiCheckbox1.Name = "cuiCheckbox1";
            this.cuiCheckbox1.OutlineStyle = true;
            this.cuiCheckbox1.OutlineThickness = 1F;
            this.cuiCheckbox1.Rounding = 5;
            this.cuiCheckbox1.ShowSymbols = true;
            this.cuiCheckbox1.Size = new System.Drawing.Size(90, 16);
            this.cuiCheckbox1.TabIndex = 13;
            this.cuiCheckbox1.Text = "Admin";
            this.cuiCheckbox1.UncheckedForeground = System.Drawing.Color.Empty;
            this.cuiCheckbox1.UncheckedOutlineColor = System.Drawing.Color.Gray;
            this.cuiCheckbox1.UncheckedSymbolColor = System.Drawing.Color.Empty;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.label3.ForeColor = System.Drawing.Color.Gray;
            this.label3.Location = new System.Drawing.Point(131, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(361, 21);
            this.label3.TabIndex = 0;
            this.label3.Text = "Please enter your username and password to login";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 40F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(91, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(403, 72);
            this.label2.TabIndex = 0;
            this.label2.Text = "Welcome Back!";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.txtPassword.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtPassword.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(71)))), ((int)(((byte)(47)))));
            this.txtPassword.BorderRadius = 4;
            this.txtPassword.BorderSize = 1;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(64)))));
            this.txtPassword.Icon = ((System.Drawing.Image)(resources.GetObject("txtPassword.Icon")));
            this.txtPassword.IconSize = new System.Drawing.Size(20, 20);
            this.txtPassword.Location = new System.Drawing.Point(91, 286);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(5);
            this.txtPassword.Multiline = false;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = true;
            this.txtPassword.PlaceholderColor = System.Drawing.Color.Silver;
            this.txtPassword.PlaceholderText = "Enter your password";
            this.txtPassword.Size = new System.Drawing.Size(452, 43);
            this.txtPassword.TabIndex = 11;
            this.txtPassword.Texts = "";
            this.txtPassword.UnderlinedStyle = false;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.White;
            this.txtUsername.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.txtUsername.BorderColor = System.Drawing.Color.Gainsboro;
            this.txtUsername.BorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(71)))), ((int)(((byte)(47)))));
            this.txtUsername.BorderRadius = 4;
            this.txtUsername.BorderSize = 1;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(49)))), ((int)(((byte)(64)))));
            this.txtUsername.Icon = ((System.Drawing.Image)(resources.GetObject("txtUsername.Icon")));
            this.txtUsername.IconSize = new System.Drawing.Size(20, 20);
            this.txtUsername.Location = new System.Drawing.Point(91, 194);
            this.txtUsername.Multiline = false;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PasswordChar = false;
            this.txtUsername.PlaceholderColor = System.Drawing.Color.Silver;
            this.txtUsername.PlaceholderText = "Enter your username";
            this.txtUsername.Size = new System.Drawing.Size(452, 43);
            this.txtUsername.TabIndex = 10;
            this.txtUsername.Texts = "";
            this.txtUsername.UnderlinedStyle = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(86, 253);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Password";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(83, 163);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 25);
            this.label4.TabIndex = 0;
            this.label4.Text = "Username";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.LightGray;
            this.label5.Location = new System.Drawing.Point(86, 114);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(460, 25);
            this.label5.TabIndex = 0;
            this.label5.Text = "________________________________________________________";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1440, 796);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.sataPanel2.ResumeLayout(false);
            this.sataPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.sataPanel1.ResumeLayout(false);
            this.sataPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private SATAUiFramework.Controls.SATAEllipseControl sataEllipseControl1;
        private System.Windows.Forms.Panel panel1;
        private SATAUiFramework.SATAPanel sataPanel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private SATAUiFramework.SATAPanel sataPanel1;
        private FrameworkTest.SATAButton btnLogin;
        private CuoreUI.Controls.cuiCheckbox cuiCheckbox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private SATATextBox txtPassword;
        private SATATextBox txtUsername;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
    }
}

