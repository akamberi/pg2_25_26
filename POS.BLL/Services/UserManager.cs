using Microsoft.EntityFrameworkCore;
using POS.BLL.Contracts;
using POS.BLL.Entities;
using POS.DAL;

namespace POS.BLL.Services
{
    internal class UserManager : IUserManager
    {
        private POSDbContext _dbContext;
        public UserManager(POSDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        private Person? GetByEmail(string email)
        {
            var user = _dbContext.Users.Where(x => x.Email == email)
                                       .FirstOrDefault();
            if (user == null)
                return null;
            return new Person
            {
                Email = user.Email
            };
        }

        public void SignUp(string email, string password)
        {
            var p = GetByEmail(email);
            if (p != null)
                throw new Exception("Email already exists");
            _dbContext.Users.Add(new DAL.Entities.User
            {
                Email = email,
                Password = password,
                Type = DAL.Entities.UserType.USER
            });
            _dbContext.SaveChanges();
        }

        public List<Person> GetAll()
        {
            return _dbContext.Users.Select(x => new Person
            {
                Id = x.Id,
                Email = x.Email,
                Name = x.FullName,
            })
                .ToList();
        }

        public Person GetById(int userId)
        {
            var dbUser = _dbContext.Users.Find(userId);
            if (dbUser == null)
                throw new Exception("User not found");
            return new Person
            {
                Email = dbUser.Email,
                Name = dbUser.FullName?.Split(" ")[0] ?? ""
            };
        }
        public void EditUser(int userId, string email, string name)
        {
            var dbUser = _dbContext.Users.Find(userId);
            if (dbUser == null)
                throw new Exception("User not found");
            dbUser.Email = email;
            dbUser.FullName = name;
            _dbContext.SaveChanges();
        }
    }
}
