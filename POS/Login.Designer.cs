namespace POS
{
    partial class Form1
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
            btnExit = new Button();
            btnlogin = new Button();
            cbAdmin = new CheckBox();
            txtpassword = new TextBox();
            label3 = new Label();
            txtusername = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(255, 224, 192);
            btnExit.Location = new Point(12, 611);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 29);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click_1;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = Color.OldLace;
            btnlogin.Location = new Point(178, 252);
            btnlogin.Name = "btnlogin";
            btnlogin.RightToLeft = RightToLeft.No;
            btnlogin.Size = new Size(217, 29);
            btnlogin.TabIndex = 3;
            btnlogin.Text = "login";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click_1;
            // 
            // cbAdmin
            // 
            cbAdmin.AutoSize = true;
            cbAdmin.BackColor = Color.Transparent;
            cbAdmin.Location = new Point(178, 222);
            cbAdmin.Name = "cbAdmin";
            cbAdmin.RightToLeft = RightToLeft.No;
            cbAdmin.Size = new Size(75, 24);
            cbAdmin.TabIndex = 4;
            cbAdmin.Text = "Admin";
            cbAdmin.UseVisualStyleBackColor = false;
            // 
            // txtpassword
            // 
            txtpassword.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtpassword.Location = new Point(178, 179);
            txtpassword.Name = "txtpassword";
            txtpassword.RightToLeft = RightToLeft.No;
            txtpassword.Size = new Size(217, 32);
            txtpassword.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(178, 156);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(89, 20);
            label3.TabIndex = 6;
            label3.Text = "Password";
            // 
            // txtusername
            // 
            txtusername.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtusername.ForeColor = SystemColors.WindowText;
            txtusername.Location = new Point(178, 118);
            txtusername.Name = "txtusername";
            txtusername.RightToLeft = RightToLeft.No;
            txtusername.Size = new Size(217, 32);
            txtusername.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Verdana", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(178, 95);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.No;
            label2.Size = new Size(95, 20);
            label2.TabIndex = 5;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Verdana", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(197, 33);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(184, 41);
            label1.TabIndex = 0;
            label1.Text = "Welcome!";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = EventDriven.Sales.App.Properties.Resources._1757084262468_523d115f_48ac_4edb_bc57_1890c8462332_1_removebg_preview;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(96, 66);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackgroundImage = EventDriven.Sales.App.Properties.Resources.Cute_brown_border_with_coffee_beans_shadow_background___Free_Photo;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnlogin);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtusername);
            panel1.Controls.Add(cbAdmin);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtpassword);
            panel1.Location = new Point(340, 159);
            panel1.Name = "panel1";
            panel1.Size = new Size(574, 329);
            panel1.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            BackgroundImage = EventDriven.Sales.App.Properties.Resources.Screenshot_2025_09_04_125209;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1285, 652);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(btnExit);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnExit;
        private Button btnlogin;
        private CheckBox cbAdmin;
        private TextBox txtpassword;
        private Label label3;
        private TextBox txtusername;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel1;
    }
}
