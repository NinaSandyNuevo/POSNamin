using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POS_UI;

namespace EventDriven.Sales.App.Forms
{
    public partial class POS : Form
    {
        public POS()
        {
            InitializeComponent();
        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label62_Click(object sender, EventArgs e)
        {

        }

        private void label84_Click(object sender, EventArgs e)
        {

        }

        private void pnlReceipt_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sataButton11_Click(object sender, EventArgs e)
        {
            Cashier cash = new Cashier();
            cash.Show();
            this.Hide();
        }

        private void sataButton6_Click(object sender, EventArgs e)
        {
           

        }

        private void sataButton6_Click_1(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}
