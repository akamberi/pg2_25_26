using POS.BLL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS
{
    public partial class FrmAddSale : Form
    {
        BLL.Entities.SaleBLL _sale;
        public FrmAddSale()
        {
            InitializeComponent();
            _sale = new BLL.Entities.SaleBLL
            {
                Items = new List<BLL.Entities.SaleItemBLL>()
            };
        }

        void FillProducts()
        {
            //var products = Program.Services.ProductManager.GetAll();
            var products = new List<ProductBLL> {
            new ProductBLL
            {
                 Id = 1,
                 Name = "Kafe",
                 Stock = 3,
                  Price = 60
            },
            new ProductBLL
            {
                Id = 2,
                Name = "Uje",
                Stock = 30,
                Price = 60
            }
            };
            cbProducts.Items.Clear();
            foreach (BLL.Entities.ProductBLL product in products)
            {
                cbProducts.Items.Add(product);
            }
            cbProducts.DisplayMember = "Name";
        }

        void FocusCbProducts()
        {
            cbProducts.Focus();
        }

        private void FrmAddSale_Load(object sender, EventArgs e)
        {
            FillProducts();
            FocusCbProducts();
        }

        private void cbProducts_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cbProducts.SelectedItem == null)
                return;
            var selectedValue = cbProducts.SelectedItem as BLL.Entities.ProductBLL;
            var productId = selectedValue.Id;
            _sale.Items.Add(new BLL.Entities.SaleItemBLL
            {
                Product = new BLL.Entities.ProductBLL
                {
                    Name = selectedValue.Name
                },
                Price = selectedValue.Price,
                Quantity = 1
            });
            FillSaleDetails();
            cbProducts.SelectedItem = null;
        }
        void FillSaleDetails()
        {
            dgSaleItems.DataSource = null;
            dgSaleItems.DataSource = _sale.Items.Select(x => new
            {
                x.Product.Name,
                x.Quantity,
                x.Price,
                x.Total
            }).ToList();
            txtTotalAmount.Text = _sale.TotalAmount.ToString("#,##0.##");
        }

        private void txtPaidAmount_KeyUp(object sender, KeyEventArgs e)
        {
            decimal.TryParse(txtPaidAmount.Text, out var paidAmount);
            txtRest.Text = (paidAmount - _sale.TotalAmount).ToString("#,##0.00");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //bej validimet
            Program.Services.SaleService.AddSale(_sale);
            //Printo faturen
            PrintSaleInfo();
        }

        void PrintSaleInfo()
        {
            var sb = new StringBuilder();
            printDocument1.PrintPage += AppendInfoToPrint;
            printDocument1.Print();
        }

        private void AppendInfoToPrint(object sender, PrintPageEventArgs e)
        {
        }
    }
}
