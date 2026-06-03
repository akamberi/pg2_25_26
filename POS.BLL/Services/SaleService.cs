using POS.BLL.Contracts;
using POS.BLL.Entities;
using POS.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.BLL.Services
{
    internal class SaleService : ISaleService
    {
        private readonly POSDbContext _dbContext;
        public SaleService(POSDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void AddSale(SaleBLL entity)
        {
            //validimet
            var transaction = _dbContext.Database.BeginTransaction();
            try
            {
                var sale = new DAL.Entities.Sale
                {
                    ClientId = entity.Client.Id,
                    UserId = entity.User.Id,
                    CreatedOn = DateTime.UtcNow
                };
                _dbContext.Sales.Add(sale);
                _dbContext.SaveChanges();
                foreach (var item in entity.Items)
                {
                    var saleItem = new DAL.Entities.SaleItem
                    {
                        SaleId = sale.Id,
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };
                    _dbContext.SalesItems.Add(saleItem);
                }
                _dbContext.SaveChanges();
                foreach (var item in entity.Items)
                {
                    var product = _dbContext.Products.Find(item.Product.Id);
                    product.Stock -= item.Quantity;
                }
                _dbContext.SaveChanges();
                var client = _dbContext.Clients.Find(entity.Client.Id);
                client.TotalSpent += entity.Items.Sum(i => i.Price * i.Quantity);
                _dbContext.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
