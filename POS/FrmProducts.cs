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
    public partial class FrmProducts : Form
    {
        public FrmProducts()
        {
            InitializeComponent();
        }

        void FillProducts()
        {
            var dbProducts = Program.Services.ProductManager.GetAll();
            dgProducts.DataSource = dbProducts.Select(p => new
            {
                p.Id,
                p.Category,
                p.Name,
                p.Price,
                p.Stock
            }).ToList();
            dgProducts.Columns["Id"].Visible = false;
            dgProducts.Columns["Category"].HeaderText = "Kategoria";
            dgProducts.Columns["Name"].HeaderText = "Produkti";
            dgProducts.Columns["Price"].HeaderText = "Çmimi";
            dgProducts.Columns["Stock"].HeaderText = "Gjendja";
        }

        private void FrmProducts_Load(object sender, EventArgs e)
        {
            FillProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var frmAddProduct = new FrmAddEditProduct();
            frmAddProduct.FormClosed += (s, args) => FillProducts();
            frmAddProduct.ShowDialog();
        }

        private void dgProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgProducts.SelectedRows.Count == 1)
            {
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
            }
            else
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var productId = (int)dgProducts.SelectedRows[0].Cells["Id"].Value;
            var frmEditProduct = new FrmAddEditProduct(productId);
            frmEditProduct.FormClosed += (s, args) => FillProducts();
            frmEditProduct.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var productId = (int)dgProducts.SelectedRows[0].Cells["Id"].Value;
            var productName = dgProducts.SelectedRows[0].Cells["Name"].Value.ToString();
            var confirmResult = MessageBox.Show($"A jeni i sigurt qe doni te fshini produktin {productName}?",
                                                "Kujdes!",
                                                MessageBoxButtons.OKCancel,
                                                MessageBoxIcon.Question
                                                );
            if (confirmResult == DialogResult.OK)
            {
                Program.Services.ProductManager.Delete(productId);
                FillProducts();
            }
        }
    }
}
