using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS
{
    public partial class FrmAddPurchase : Form
    {
        BLL.Entities.InvoiceBLL _purchaseInvoice;
        public FrmAddPurchase()
        {
            InitializeComponent();
            _purchaseInvoice = new BLL.Entities.InvoiceBLL
            {
                Items = new List<BLL.Entities.InvoiceItemBLL>()
            };
        }

        void FillProducts()
        {
            var products = Program.Services.ProductManager.GetAll();
            cbProducts.Items.Clear();
            foreach (var product in products)
            {
                cbProducts.Items.Add(product);
            }
            cbProducts.DisplayMember = "Name";
        }

        void FillVendors()
        {
            var vendors = Program.Services.VendorManager.GetAll();
            cbVendors.Items.Clear();
            foreach (var vendor in vendors)
            {
                cbVendors.Items.Add(vendor);
            }
            cbVendors.DisplayMember = "Name";
        }

        private void FrmAddPurchase_Load(object sender, EventArgs e)
        {
            FillProducts();
            FillVendors();
        }

        private void btnAddVendor_Click(object sender, EventArgs e)
        {
            var frmAddVendor = new FrmAddEditVendor();
            frmAddVendor.ShowDialog();
            FillVendors();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var frmAddProduct = new FrmAddEditProduct();
            frmAddProduct.ShowDialog();
            FillProducts();
        }

        void FillInvoiceDetails()
        {
            dgPurchaseDetails.DataSource = null;
            dgPurchaseDetails.DataSource = _purchaseInvoice.Items.Select(i => new
            {
                ProductName = i.Product.Name,
                i.Quantity,
                i.Price,
                Total = i.Quantity * i.Price
            }).ToList();
            txtTotalAmount.Text = _purchaseInvoice.Items.Sum(i => i.Quantity * i.Price).ToString("#,##0.##");
        }

        private void cbProducts_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cbProducts.SelectedItem == null)
                return;
            var product = (BLL.Entities.ProductBLL)cbProducts.SelectedItem;
            _purchaseInvoice.Items.Add(new BLL.Entities.InvoiceItemBLL
            {
                Product = new BLL.Entities.ProductBLL
                {
                    Id = product.Id,
                    Name = product.Name,
                },
                Price = product.Price,
                Quantity = 1
            });
            FillInvoiceDetails();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _purchaseInvoice.User = new BLL.Entities.Person
            {
                Id = Program.AuthorizedUser.Id
            };
            _purchaseInvoice.Vendor = (BLL.Entities.VendorBLL)cbVendors.SelectedItem;
            Program.Services.PurchasesManager.AddPurchase(_purchaseInvoice);
            var frmProducts = new FrmProducts();
            frmProducts.Show();
            this.Hide();
        }
    }
}
