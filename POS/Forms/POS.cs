using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EventDriven.Project.BusinessModel.Controller;
using EventDriven.Project.Model;
using HotelReservationSystem.Domain.Model.Service.Shared;
using HotelReservationSystem.Presenter.Controller;
using POS_UI;

namespace EventDriven.Sales.App.Forms
{
    public partial class POS : Form
    {
        OrderProductController productController;
        public POS()
        {
            InitializeComponent();
            productController = new OrderProductController();
            RefreshGrid();
            txtPaid.TextChanged += txtPaid_TextChanged;


        }
        private void POS_Load(object sender, EventArgs e)
        {

        }

        private void sataButton11_Click(object sender, EventArgs e)
        {
            Cashier cash = new Cashier();
            cash.Show();
            Hide();
        }
        private void sataButton6_Click_1(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            Hide();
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

        private void RefreshGrid()
        {
            dataGridViewReceipt.DataSource = null;
            dataGridViewReceipt.DataSource = productController.GetOrders();
        }

        private void UpdateTotalAndChange()
        {
            decimal total = 0;
            var orders = productController.GetOrders();
            foreach (OrderProduct order in orders)
            {
                total += order.TotalPrice;
            }

            lblTotalReceipt.Text = "Total: ₱" + total.ToString("N2");

            if (decimal.TryParse(txtPaid.Text, out decimal payment))
            {
                decimal change = payment - total;
                lblChange.Text = "Change: ₱" + change.ToString("N2");
            }
            else
            {
                lblChange.Text = "Change: ₱0.00";
            }
        }


        private void dataGridViewReceipt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            productController.GetOrders();
        }

        private void a1_Click(object sender, EventArgs e)
        {
            OrderProduct order = new OrderProduct();
            ProductInitializer.Product1(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a2_Click(object sender, EventArgs e)
        {
            OrderProduct order = new OrderProduct();
            ProductInitializer.Product2(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a3_Click(object sender, EventArgs e)
        {
            OrderProduct order = new OrderProduct();
            ProductInitializer.Product3(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a4_Click(object sender, EventArgs e)
        {
            OrderProduct order = new OrderProduct();
            ProductInitializer.Product4(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a5_Click(object sender, EventArgs e)
        {
            OrderProduct order = new OrderProduct();
            ProductInitializer.Product5(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a6_Click(object sender, EventArgs e)
        {
            OrderProduct order = new OrderProduct();
            ProductInitializer.Product6(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void btnClearReceipt_Click(object sender, EventArgs e)
        {
            productController.ClearAllOrders();
            RefreshGrid();
        }

        private void a7_Click(object sender, EventArgs e)
        {
            OrderProduct order = new OrderProduct();
            ProductInitializer.Product7(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a8_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product8(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a9_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product9(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a10_Click(object sender, EventArgs e)
        {
            OrderProduct order = new OrderProduct();
            ProductInitializer.Product10(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a11_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product11(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a12_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product12(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a13_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product13(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a14_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product14(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a15_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product15(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a16_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product16(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a17_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product17(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a18_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product18(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a19_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product19(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a20_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product20(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a21_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product21(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a22_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product22(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a23_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product23(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a24_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product24(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a25_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product25(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a26_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product26(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a27_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product27(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a28_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product28(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void a29_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product29(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();

        }

        private void a30_Click(object sender, EventArgs e)
        {

            OrderProduct order = new OrderProduct();
            ProductInitializer.Product30(order);
            productController.AddOrder(order);
            RefreshGrid();
            UpdateTotalAndChange();
        }

        private void lblChange_Click(object sender, EventArgs e)
        {
            UpdateTotalAndChange();
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            UpdateTotalAndChange();
        }
    }
}
