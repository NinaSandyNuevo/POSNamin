using POS_UI;
using System;
using System.Data;
using System.Windows.Forms;
using EventDriven.Project.BusinessModel.Controller;
using EventDriven.Project.Model;

namespace EventDriven.Sales.App.Forms
{
    public partial class ProductMaintenance : Form
    {
        public ProductMaintenance()
        {
            InitializeComponent();
           
            this.Load += ProductMaintenance_Load;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            Hide();
            dashboard.Show();
        }

        private void sataButton6_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            Hide();
        }

        private void ProductMaintenance_Load(object sender, EventArgs e)
        {
            LoadTop50Products();
            dgridProducts.AutoGenerateColumns = true;
        }

        private void sataButton9_Click(object sender, EventArgs e)
        {
            try
            {
                string productName = txtProductName.Texts.Trim();
                if (string.IsNullOrWhiteSpace(productName))
                {
                    MessageBox.Show("Product Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtProductName.Focus();
                    return;
                }

                if (!int.TryParse(txtQuantity.Texts.Trim(), out int quantity))
                {
                    MessageBox.Show("Please enter a valid Quantity (numbers only).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                string amountText = txtAmount.Texts.Replace("₱", "").Replace(",", "").Trim();
                if (!decimal.TryParse(amountText, out decimal amount))
                {
                    MessageBox.Show("Please enter a valid Amount (numbers only).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAmount.Focus();
                    return;
                }

                
                var product = new ProductDetailModel
                {
                    ProductName = productName,
                    Quantity = quantity,
                    Amount = amount
                };

                
                var controller = new ProductController();
                int newProductId = controller.AddProductReturnId(product); 

                
                DataTable dt = (DataTable)dgridProducts.DataSource;
                if (dt == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("ProductId", typeof(int));
                    dt.Columns.Add("ProductName", typeof(string));
                    dt.Columns.Add("Quantity", typeof(int));
                    dt.Columns.Add("Amount", typeof(decimal));
                }

                DataRow newRow = dt.NewRow();
                newRow["ProductId"] = newProductId;
                newRow["ProductName"] = productName;
                newRow["Quantity"] = quantity;
                newRow["Amount"] = amount;

                dt.Rows.Add(newRow);

                dgridProducts.DataSource = dt; 
                dgridProducts.Refresh();

                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearProductFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearProductFields()
        {
            txtProductID.Texts = "";
            txtProductName.Texts = "";
            txtQuantity.Texts = "";
            txtAmount.Texts = "";
        }

        private void LoadTop50Products()
        {
            try
            {
                var controller = new ProductController();
                DataTable dt = controller.GetTop50Products();
                dgridProducts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
