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
    public partial class FrmEditUser : Form
    {
        private int _userId;
        public FrmEditUser(int userId)
        {
            _userId = userId;
            InitializeComponent();
        }

        private void FrmEditUser_Load(object sender, EventArgs e)
        {
            //kerko nga db te dhenat e userit
            var person = Program.Services.UserManager.GetById(_userId);
            txtEmail.Text = person.Email;
            txtName.Text = person.Name;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Program.Services.UserManager.EditUser(_userId, txtEmail.Text, txtName.Text);
            this.Close();
        }
    }
}
