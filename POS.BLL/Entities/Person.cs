using POS.Utilities;

namespace POS.BLL.Entities
{
    public class Person
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        private string _email, _password;
        public string Email
        {
            get => _email;
            set => Utils.GetValidEmail(value);
        }
        public string Password
        {
            get => _password;
            set => Utils.GetValidPassword(value);
        }
    }
}
