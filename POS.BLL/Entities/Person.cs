using POS.DAL.Entities;
using POS.Enums;
using POS.Utilities;

namespace POS.BLL.Entities
{
    public class Person
    {
        public int Id { get; set; }
        public UserType Role { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        private string _email, _password;
        public string Email
        {
            get => _email;
            set => _email = Utils.GetValidEmail(value);
        }
        public string Password
        {
            get => _password;
            set => _password = Utils.GetValidPassword(value);
        }
    }
}
