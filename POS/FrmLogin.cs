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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var email = txtEmail.Text;
            var passwrd = txtPassword.Text;
            try
            {
                var authorizedUser = Program.Services.UserManager.Login(email, passwrd);
                Program.AuthorizedUser = new Models.AuthorizedUser
                {
                    Id = authorizedUser.Id,
                    Role = authorizedUser.Role,
                    Username = authorizedUser.Email
                };
                var frmAddPurchase = new FrmAddPurchase();
                frmAddPurchase.Show();
                //if(Program.AuthorizedUser.Role == DAL.Entities.UserType.ADMIN)
                //{
                //    var frmProducts = new FrmProducts();
                //    frmProducts.Show();
                //}
                //else
                //{

                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
