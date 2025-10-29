using EventDriven.Project.BusinessModel.Controller;
using EventDriven.Project.Model;
using POS_UI;
using System.Windows.Forms;

namespace EventDriven.Sales.App.Forms
{
    public partial class ProductMaintenance : Form
    {
        private bool isAdd = true;
        private List<ProductDetailModel> productList = new List<ProductDetailModel>();
        private readonly ProductController productController;

        public ProductMaintenance()
        {
            InitializeComponent();
            productController = new ProductController();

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
            int topPosition = 440;
            int leftPosition = 385;
            int rightMargin = 20;
            int bottomMargin = 40;

            dgridProducts.Location = new Point(leftPosition, topPosition);
            dgridProducts.Width = this.ClientSize.Width - leftPosition - rightMargin;
            dgridProducts.Height = this.ClientSize.Height - topPosition - bottomMargin;
        }

        private void ProductMaintenance_Load_1(object sender, EventArgs e)
        {
            InitialState();
            dgridProducts.AutoGenerateColumns = true;
            dgridProducts.CellClick += dgridProducts_CellClick;
        }

        private void InitialState()
        {
            LoadData();
            EnableControls(false);

            if (dgridProducts.Rows.Count > 0)
            {
                dgridProducts.Rows[0].Selected = true;
                DisplaySelectedProduct(0);
            }
        }
        private string GenerateRandomProductId()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
        }
        private void LoadData()
        {
            productList = productController.GetAllProducts();
            dgridProducts.DataSource = null;
            dgridProducts.DataSource = productList;
            ExpandColumns(dgridProducts, true);
        }

        public void ExpandColumns(DataGridView source, bool sizable = true)
        {
            foreach (DataGridViewColumn col in source.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void EnableControls(bool enabled)
        {
            sataButton7.Enabled = btnUpdate.Enabled = btnDelete.Enabled = btnRefresh.Enabled = !enabled;
            btnSave.Enabled = btnCancel.Enabled = enabled;

            foreach (Control control in grpProduct.Controls)
            {
                if (control is TextBox textBox)
                {
                    if (textBox.Name == "txtProductID")
                        textBox.ReadOnly = true;
                    else
                        textBox.ReadOnly = !enabled;
                }
                else if (control is ComboBox comboBox)
                    comboBox.Enabled = enabled;
                else if (control is DateTimePicker dtp)
                    dtp.Enabled = enabled;
            }
        }


        private void ClearFields()
        {
            txtProductName.Texts = "";
            txtCategory.Texts = "";
            txtSupplier.Texts = "";
            txtQuantity.Texts = "";
            txtAmount.Texts = "";
        }

        private void sataButton7_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgridProducts.ClearSelection();
            EnableControls(true);
            isAdd = true;

            string randomId = GenerateRandomProductId();
            txtProductID.Texts = randomId;
            txtProductName.Focus();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductID.Texts))
            {
                MessageBox.Show("Please select a product to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EnableControls(true);
            isAdd = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtProductName.Texts.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Product Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string category = txtCategory.Texts.Trim();
                string supplier = txtSupplier.Texts.Trim();

                if (!int.TryParse(txtQuantity.Texts.Trim(), out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Invalid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtAmount.Texts.Trim(), out decimal amount) || amount < 0)
                {
                    MessageBox.Show("Invalid amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = new ProductDetailModel
                {
                    ProductName = name,
                    Category = category,
                    Supplier = supplier,
                    Quantity = quantity,
                    Amount = amount
                };

                if (isAdd)
                {
                    productController.Add(product);
                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    product.ProductId = txtProductID.Texts;
                    productController.Update(product);
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                InitialState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductID.Texts))
            {
                MessageBox.Show("Please select a product to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this product?", "Warning",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                string productId = txtProductID.Texts.Trim();
                productController.Delete(productId);

                LoadData();
                ClearFields();
                MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            InitialState();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            InitialState();
        }

        private void dgridProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DisplaySelectedProduct(e.RowIndex);
        }

        private void DisplaySelectedProduct(int index)
        {
            if (index >= 0 && index < productList.Count)
            {
                var product = productList[index];
                txtProductID.Texts = product.ProductId.ToString();
                txtProductName.Texts = product.ProductName;
                txtCategory.Texts = product.Category;
                txtSupplier.Texts = product.Supplier;
                txtQuantity.Texts = product.Quantity.ToString();
                txtAmount.Texts = product.Amount.ToString("F2");
            }
        }

        private void sataButton6_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Texts.Trim();
                productList = productController.SearchProducts(keyword);

                dgridProducts.DataSource = null;
                dgridProducts.DataSource = productList;
                ExpandColumns(dgridProducts, true);

                if (productList.Count > 0)
                {
                    dgridProducts.Rows[0].Selected = true;
                    DisplaySelectedProduct(0);
                }
                else
                {
                    ClearFields();
                    MessageBox.Show("No products found matching your search.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during search: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtSearch.Texts = "";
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
