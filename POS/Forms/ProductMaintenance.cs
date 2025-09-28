using EventDriven.Project.BusinessModel.Controller;
using EventDriven.Project.Model;
using POS_UI;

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
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }

            if (!sizable) return;

            for (int i = 0; i < source.Columns.Count; i++)
            {
                int colWidth = source.Columns[i].Width;
                source.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                source.Columns[i].Width = colWidth;
            }
        }

        private void EnableControls(bool enabled)
        {
            sataButton7.Enabled = btnUpdate.Enabled = btnDelete.Enabled = btnRefresh.Enabled = !enabled;
            btnSave.Enabled = btnCancel.Enabled = enabled;

            // FIX: Use actual group container, e.g., grpProduct
            foreach (Control control in dgridProducts.Controls)
            {
                if (control is TextBox textBox)
                    textBox.ReadOnly = !enabled;
                else if (control is ComboBox comboBox)
                    comboBox.Enabled = enabled;
                else if (control is DateTimePicker dtp)
                    dtp.Enabled = enabled;
            }
        }

        private void ClearFields()
        {
            txtProductID.Texts = "0";
            txtProductName.Texts = "";
            txtQuantity.Texts = "";
            txtAmount.Texts = "0.00";
        }

        private void sataButton7_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgridProducts.ClearSelection();
            EnableControls(true);
            isAdd = true;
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
                // Validate
                string name = txtProductName.Texts.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Product Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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
                    product.ProductId = Convert.ToInt32(txtProductID.Texts);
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
                int productId = Convert.ToInt32(txtProductID.Texts);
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
    }
}
