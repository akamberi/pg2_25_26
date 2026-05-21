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
    public partial class FrmVendors : Form
    {
        public FrmVendors()
        {
            InitializeComponent();
        }

        void FillVendors()
        {
            var vendors = Program.Services.VendorManager.GetAll();
            dgVendors.DataSource = vendors.Select(x =>
            new
            {
                x.Id,
                x.Name,
                x.PhoneNo,
                x.TotalSpent
            }).ToList();
            dgVendors.Columns["Id"].Visible = false;
            dgVendors.Columns["Name"].HeaderText = "Furnitori";
            dgVendors.Columns["PhoneNo"].HeaderText = "Numri i telefonit";
            dgVendors.Columns["TotalSpent"].HeaderText = "Shpenzimet totale";
        }

        private void FrmVendors_Load(object sender, EventArgs e)
        {
            FillVendors();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var frmAddVendor = new FrmAddEditVendor();
            frmAddVendor.FormClosed += (s, e) => { FillVendors(); };
            frmAddVendor.ShowDialog();
        }
    }
}
