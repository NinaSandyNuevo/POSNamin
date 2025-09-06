namespace POS
{
    partial class Cashier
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
            panel1 = new Panel();
            btnlogout = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Left;
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(btnlogout);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(179, 657);
            panel1.TabIndex = 1;
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.FromArgb(255, 224, 192);
            btnlogout.Location = new Point(33, 610);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(112, 29);
            btnlogout.TabIndex = 9;
            btnlogout.Text = "logout";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Verdana", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(581, 9);
            label1.Name = "label1";
            label1.Size = new Size(324, 41);
            label1.TabIndex = 10;
            label1.Text = "Welcome Cashier!";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = EventDriven.Sales.App.Properties.Resources._1757084262468_523d115f_48ac_4edb_bc57_1890c8462332_1_removebg_preview;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(1177, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(96, 66);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // Cashier
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = EventDriven.Sales.App.Properties.Resources.Screenshot_2025_09_04_125209;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1285, 652);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Cashier";
            Text = "Cashier";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btnlogout;
        private PictureBox pictureBox1;
    }
}
