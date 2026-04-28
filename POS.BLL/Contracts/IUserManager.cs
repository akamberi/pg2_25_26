using POS.BLL.Entities;

namespace POS.BLL.Contracts
{
    public interface IUserManager
    {
        List<Person> GetAll();
        void SignUp(string email, string password);
    }
}
