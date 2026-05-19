using POS.BLL.Entities;

namespace POS
{
    public partial class FrmAddEditClient : Form
    {
        private readonly int _clientId;
        public FrmAddEditClient(int clientId = 0)
        {
            InitializeComponent();
            _clientId = clientId;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var clientToSave = new ClientBLL
            {
                Name = txtName.Text,
                PhoneNo = txtPhoneNo.Text,
                TotalSpent = txtTotalSpent.Value
            };
            try
            {
                if (_clientId == 0)
                {
                    Program.Services.ClientManager.Add(clientToSave);
                    MessageBox.Show("Klienti u shtua me sukses.");
                }
                else
                {
                    Program.Services.ClientManager.Update(_clientId, clientToSave);
                    MessageBox.Show("Klienti u modifikua me sukses.");
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FrmAddEditClient_Load(object sender, EventArgs e)
        {
            if(_clientId > 0)
            {
                Text = "Modifiko Klientin - POS";
                var client = Program.Services.ClientManager.GetById(_clientId);
                txtName.Text = client.Name;
                txtPhoneNo.Text = client.PhoneNo;
                txtTotalSpent.Value = client.TotalSpent;
            }
        }
    }
}
