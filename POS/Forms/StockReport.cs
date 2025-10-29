using POS_UI;
using System.Data;
using EventDriven.Project.BusinessModel.Controller;

namespace EventDriven.Sales.App.Forms
{
    public partial class StockReport : Form
    {
        private readonly StockController controller = new StockController();

        public StockReport()
        {
            InitializeComponent();

            this.Load += StockReport_Load;
            this.Resize += AdjustDataGridViewOnResize;

            dtpStartDate.DateChanged += FilterSalesByDate;
        }

        private void StockReport_Load(object sender, EventArgs e)
        {
            try
            {
                dGridStock.Visible = true;
                dtpStartDate.Text = DateTime.Today.ToString("MM/dd/yyyy");

                LoadStockSummary();
                FilterSalesByDate(null, null);
                AdjustDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing stock report: " + ex.Message);
            }
        }

        private void AdjustDataGridViewOnResize(object sender, EventArgs e) => AdjustDataGridView();

        private void AdjustDataGridView()
        {
            try
            {
                int topPosition = 440;
                int leftPosition = 385;
                int rightMargin = 20;
                int bottomMargin = 40;

                dGridStock.Location = new Point(leftPosition, topPosition);
                dGridStock.Width = this.ClientSize.Width - leftPosition - rightMargin;
                dGridStock.Height = this.ClientSize.Height - topPosition - bottomMargin;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adjusting grid layout: " + ex.Message);
            }
        }

        private void LoadStockSummary()
        {
            try
            {
                lblTotalIventory.Text = controller.GetTotalInventory().ToString();
                lblLowStock.Text = controller.GetLowStockCount().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stock summary: " + ex.Message);
            }
        }

        private void FilterSalesByDate(object sender, EventArgs e)
        {
            try
            {
                if (!DateTime.TryParse(dtpStartDate.Text, out DateTime salesDate))
                {
                    MessageBox.Show("Please select a valid date.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dt = controller.GetSalesByDate(salesDate);

                if (dt == null || dt.Rows.Count == 0)
                {
                    dGridStock.DataSource = null;
                    lblTotalSales.Text = "0";
                    MessageBox.Show("No sales data found for the selected date.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dGridStock.DataSource = dt;
                dGridStock.Visible = true;

                decimal totalSales = controller.GetTotalSalesByDate(salesDate);
                lblTotalSales.Text = totalSales.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales: " + ex.Message);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dGridStock.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = $"StockReport_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName))
                {
                    sw.WriteLine($"Report Date: {dtpStartDate.Text}");
                    sw.WriteLine($"Total Sales: {lblTotalSales.Text}");
                    sw.WriteLine();

                    for (int i = 0; i < dGridStock.Columns.Count; i++)
                    {
                        sw.Write(dGridStock.Columns[i].HeaderText);
                        if (i < dGridStock.Columns.Count - 1)
                            sw.Write(",");
                    }
                    sw.WriteLine();

                    foreach (DataGridViewRow row in dGridStock.Rows)
                    {
                        for (int i = 0; i < dGridStock.Columns.Count; i++)
                        {
                            sw.Write(row.Cells[i].Value?.ToString());
                            if (i < dGridStock.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();
                    }
                }

                MessageBox.Show("Export Successful!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ✅ Navigation buttons
        private void sataButton4_Click(object sender, EventArgs e)
        {
            SalesReport salesReport = new SalesReport();
            salesReport.Show();
            this.Hide();
        }

        private void sataButton1_Click(object sender, EventArgs e)
        {
            ProductMaintenance productMaintenance = new ProductMaintenance();
            productMaintenance.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void sataButton6_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}
