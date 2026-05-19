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
    public partial class FrmAddEditProduct : Form
    {
        private readonly int _productId;
        public FrmAddEditProduct(int productId = 0)
        {
            InitializeComponent();
            _productId = productId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var productToSave = new BLL.Entities.ProductBLL
                {
                    Name = txtProduct.Text,
                    Price = txtPrice.Value,
                    Stock = txtStock.Value,
                    Category = cbxCategory.SelectedItem?.ToString() ?? "Undefined"
                };
                if (_productId == 0)
                {
                    Program.Services.ProductManager.Add(productToSave);
                    MessageBox.Show("Produkti u shtua me sukses!");
                }
                else
                {
                    Program.Services.ProductManager.Update(_productId, productToSave);
                    MessageBox.Show("Produkti u perditesua me sukses!");
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmAddEditProduct_Load(object sender, EventArgs e)
        {
            if (_productId > 0)
            {
                try
                {
                    var product = Program.Services.ProductManager.GetById(_productId);
                    txtProduct.Text = product.Name;
                    txtPrice.Value = product.Price;
                    txtStock.Value = product.Stock;
                    if (product.Category != "Undefined")
                    {
                        cbxCategory.SelectedItem = product.Category;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    Close();
                }
            }
        }
    }
}
