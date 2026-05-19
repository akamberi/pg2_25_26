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
    public partial class FrmUsers : Form
    {
        public FrmUsers()
        {
            InitializeComponent();
        }

        private void FillUsers()
        {
            dgUsers.DataSource = null;
            dgUsers.DataSource = Program.Services.UserManager.GetAll();
            dgUsers.Columns["Password"].Visible = false;
        }

        private void FrmUsers_Load(object sender, EventArgs e)
        {
            FillUsers();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            FillUsers();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            var frm = new Form1();
            frm.Show();
            this.Hide();
        }

        private void dgUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgUsers.SelectedRows.Count == 1)
            {
                btnEdit.Enabled = true;
            }
            else
            {
                btnEdit.Enabled = false;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var selectedRow = dgUsers.SelectedRows[0];
            var userId = (int)selectedRow.Cells["Id"].Value;
            var frm = new FrmEditUser(userId);
            frm.ShowDialog();
            FillUsers();
        }
    }
}
