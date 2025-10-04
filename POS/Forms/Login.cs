using EventDriven.Project.BusinessModel.Controller;
using EventDriven.Project.Model;
using EventDriven.Sales.App.Forms;
using POS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_UI
{
    public partial class Login : Form
    {
        private UserController userController;

        public Login()
        {
            InitializeComponent();
            userController = new UserController();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Texts.Trim();
                string password = txtPassword.Texts.Trim();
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
                        Dashboard dashboard = new Dashboard();
                        dashboard.Show();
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

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
