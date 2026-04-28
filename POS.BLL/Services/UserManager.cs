using POS.BLL.Contracts;
using POS.BLL.Entities;

namespace POS.BLL.Services
{
    internal class UserManager : IUserManager
    {
        private static List<Person> _persons = new List<Person>();

        private Person? GetByEmail(string email)
        {
            foreach (var p in _persons)
                if (p.Email == email)
                    return p;
            return null;
        }

        public void SignUp(string email, string password)
        {
            var p = GetByEmail(email);
            if (p != null)
                throw new Exception("Email already exists");
            p = new Person
            {
                Email = email,
                Password = password
            };
            _persons.Add(p);
        }

        public List<Person> GetAll()
        {
            return _persons;
        }
    }
}
