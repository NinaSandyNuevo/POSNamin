using EventDriven.Project.BusinessModel.Controller;
using EventDriven.Project.Model;
using System;
using System.Windows.Forms;

namespace POS
{
    public partial class Form1 : Form
    {
        private UserController userController;

        public Form1()
        {
            InitializeComponent();
            userController = new UserController();
        }

        private void btnlogin_Click_1(object sender, EventArgs e)
        {
            try
            {
                string username = txtusername.Text.Trim();
                string password = txtpassword.Text.Trim();
                bool isAdminChecked = cbAdmin.Checked;

                UserModel user = userController.Login(username, password);

                if (user != null)
                {
                    if (isAdminChecked && user.Role != "Admin")
                    {
                        MessageBox.Show("You must log in as an Admin!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!isAdminChecked && user.Role == "Admin")
                    {
                        MessageBox.Show("Please check the Admin box to log in as Admin!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show($"Welcome {user.Username}! Role: {user.Role}", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (user.Role == "Admin")
                    {
                        Admin adminForm = new Admin();
                        adminForm.Show();
                       this.Hide();
                    }
                    else
                    {
                        Cashier cashierForm = new Cashier();
                        cashierForm.Show();
                        this.Hide();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
