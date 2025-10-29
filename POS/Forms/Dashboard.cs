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

            this.Load += AdjustDataGridViewOnLoad;
            this.Resize += AdjustDataGridViewOnResize;

        }

        private void AdjustDataGridViewOnLoad(object sender, EventArgs e)
        {
            AdjustDataGridView();
        }

        private void AdjustDataGridViewOnResize(object sender, EventArgs e)
        {
            AdjustDataGridView();
        }

        private void AdjustDataGridView()
        {
            int topPosition = 460;
            int leftPosition = 340;
            int rightMargin = 30;
            int bottomMargin = 30;

            dgridLowStock.Location = new Point(leftPosition, topPosition);
            dgridLowStock.Width = this.ClientSize.Width - leftPosition - rightMargin;
            dgridLowStock.Height = this.ClientSize.Height - topPosition - bottomMargin;
        }
        public void ExpandColumns(DataGridView source, bool sizable = true)
        {
            foreach (DataGridViewColumn col in source.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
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
        private void LoadDashboardData()
        {
            try
            {
                var totalInventory = productController.GetTotalInventory();
                lblTotalIventory.Text = totalInventory.ToString();

                var lowStock = productController.GetLowStockProducts(10);
                dgridLowStock.DataSource = lowStock;
                lblLowStock.Text = lowStock.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
            }
        }

        private void sataButton4_Click(object sender, EventArgs e)
        {
            SalesReport salesReport = new SalesReport();
            salesReport.Show();
            this.Hide();
        }

        private void sataButton5_Click(object sender, EventArgs e)
        {
            StockReport stockReport = new StockReport();
            stockReport.Show();
            this.Hide();
        }
    }
}
