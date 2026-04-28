using POS.Utilities;

namespace POS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                string email = Utils.GetValidEmail(txtEmail.Text);
                string password = Utils.GetValidPassword(txtPassword.Text);
                Program.Services.UserManager.SignUp(email, password);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Regjistrimi u krye me sukses!");
            var frm = new FrmUsers();
            frm.Show();
            this.Hide();
        }
    }
}
