using POS.BLL.Entities;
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
    public partial class FrmAddEditVendor : Form
    {
        public FrmAddEditVendor()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var newVendor = new VendorBLL
            {
                Name = txtName.Text,
                PhoneNo = txtPhoneNo.Text,
                TotalSpent = txtTotalSpent.Value
            };
            try
            {
                Program.Services.VendorManager.Add(newVendor);
                MessageBox.Show("Furnitori u shtua me sukses!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ndodhi një gabim gjatë shtimit të furnitorit: " + ex.Message, "Gabim", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
