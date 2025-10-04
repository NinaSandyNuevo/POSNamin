using EventDriven.Project.BusinessModel.Controller;
using POS_UI;
using System;
using EventDriven.Project.Model;

namespace EventDriven.Sales.App.Forms
{
    public partial class Dashboard : Form
    {
        private readonly ProductController productController;

        public Dashboard()
        {
            InitializeComponent();
            productController = new ProductController();
            LoadDashboardData();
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
            login.Show();
            this.Hide();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadDashboardData()
        {
            try
            {
                int totalInventory = productController.GetTotalInventory();
                lblTotalIventory.Text = totalInventory.ToString();

                var allProducts = productController.GetAllProducts();
                dgridTotalInventory.DataSource = allProducts;

                var lowStock = productController.GetLowStockProducts(10);
                dgridLowStock.DataSource = lowStock;

                lblLowStock.Text = lowStock.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void dgridTotalInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgridLowStock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
