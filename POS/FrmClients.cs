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
    public partial class FrmClients : Form
    {
        public FrmClients()
        {
            InitializeComponent();
        }

        private void FillCLients()
        {
            var clients = Program.Services.ClientManager.GetAll();
            dgClients.DataSource = clients.Select(c => new
            {
                c.Id,
                c.Name,
                c.PhoneNo,
                c.TotalSpent
            }).ToList();
            dgClients.Columns["Id"].Visible = false;
            dgClients.Columns["Name"].HeaderText = "Emri";
            dgClients.Columns["PhoneNo"].HeaderText = "Numri i Telefonit";
            dgClients.Columns["TotalSpent"].HeaderText = "Totali i Shpenzuar";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var frmAddClient = new FrmAddEditClient();
            frmAddClient.FormClosed += (s, args) => FillCLients();
            frmAddClient.ShowDialog();
        }

        private void FrmClients_Load(object sender, EventArgs e)
        {
            FillCLients();
        }

        private void dgClients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgClients.SelectedRows.Count == 1)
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var clientId = (int)dgClients.SelectedRows[0].Cells["Id"].Value;
            var clientName = (string)dgClients.SelectedRows[0].Cells["Name"].Value;
            var confirmResult = MessageBox.Show($"A jeni i sigurt qe doni te fshini klientin {clientName}?",
                                                "Kujdes!",
                                                MessageBoxButtons.OKCancel,
                                                MessageBoxIcon.Question
                                                );
            if (confirmResult == DialogResult.OK)
            {
                try
                {
                    Program.Services.ClientManager.Delete(clientId);
                    FillCLients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var clientId = (int)dgClients.SelectedRows[0].Cells["Id"].Value;
            var frmAddEditClient = new FrmAddEditClient(clientId);
            frmAddEditClient.FormClosed += (s, args) => FillCLients();
            frmAddEditClient.ShowDialog();
        }
    }
}
