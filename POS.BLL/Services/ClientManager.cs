using Microsoft.EntityFrameworkCore;
using POS.BLL.Contracts;
using POS.BLL.Entities;

namespace POS.BLL.Services
{
    internal class ClientManager : IClientManager
    {
        private readonly DbSet<DAL.Entities.Client> _clients;
        private readonly DAL.POSDbContext _dbContext;
        public ClientManager(DAL.POSDbContext dbContext)
        {
            _dbContext = dbContext;
            _clients = dbContext.Clients;
        }

        ClientBLL? GetByPhoneNo(string phoneNo)
        {
            var client = _clients.FirstOrDefault(c => c.PhoneNo == phoneNo);
            if (client == null)
            {
                return null;
            }
            return new ClientBLL
            {
                Id = client.Id,
                Name = client.Name
            };
        }

        public ClientBLL Add(ClientBLL client)
        {
            var existingClient = GetByPhoneNo(client.PhoneNo);
            if (existingClient != null)
            {
                throw new InvalidDataException("Klienti me kete numer telefoni ekziston!");
            }
            var dalClient = new DAL.Entities.Client
            {
                Name = client.Name,
                PhoneNo = client.PhoneNo,
                TotalSpent = client.TotalSpent
            };
            _clients.Add(dalClient);
            _dbContext.SaveChanges();
            return GetById(dalClient.Id);
        }

        public void Delete(int id)
        {
            var dbClient = _clients.Find(id) ?? throw new KeyNotFoundException("Nuk ezkiston klienti me kete id");
            _clients.Remove(dbClient);
            _dbContext.SaveChanges();
        }

        public IEnumerable<ClientBLL> GetAll()
        {
            return _clients.AsNoTracking()
                           .Select(c => new ClientBLL
                           {
                               Id = c.Id,
                               Name = c.Name,
                               PhoneNo = c.PhoneNo,
                               TotalSpent = c.TotalSpent
                           }).ToList();
        }

        public ClientBLL GetById(int id)
        {
            var dbClient = _clients.Find(id) ?? throw new KeyNotFoundException("Nuk ezkiston klienti me kete id");
            return new ClientBLL
            {
                Id = dbClient.Id,
                Name = dbClient.Name,
                PhoneNo = dbClient.PhoneNo,
                TotalSpent = dbClient.TotalSpent
            };
        }

        public ClientBLL Update(int id, ClientBLL client)
        {
            var dbClient = _clients.Find(id) ?? throw new KeyNotFoundException("Nuk ezkiston klienti me kete id");
            dbClient.Name = client.Name;
            dbClient.TotalSpent = client.TotalSpent;
            dbClient.PhoneNo = client.PhoneNo;
            _dbContext.SaveChanges();
            return GetById(id);
        }
    }
}
