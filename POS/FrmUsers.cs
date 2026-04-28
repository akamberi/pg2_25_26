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
        }

        private void FrmUsers_Load(object sender, EventArgs e)
        {
            FillUsers();
        }
    }
}
