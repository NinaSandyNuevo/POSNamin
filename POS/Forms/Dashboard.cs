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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void sataButton1_Click(object sender, EventArgs e)
        {
            ProductMaintenance product = new ProductMaintenance();
            this.Hide();
            product.Show();
        }

        private void sataButton6_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            this.Show();
            this.Hide();
        }
    }
}
