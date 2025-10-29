using EventDriven.Project.BusinessModel.Controller;
using EventDriven.Project.Model;
using POS_UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EventDriven.Sales.App.Forms
{
    public partial class POS : Form
    {
        public POS()
        {
            InitializeComponent();
        }
        private void POS_Load(object sender, EventArgs e)
        {

        }

        private void sataButton11_Click(object sender, EventArgs e)
        {
            Cashier cash = new Cashier();
            cash.Show();
            this.Hide();
        }
        private void sataButton6_Click_1(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox34_Click(object sender, EventArgs e)
        {

        }

        private void panel16_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
