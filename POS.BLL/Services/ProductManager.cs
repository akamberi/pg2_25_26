using Microsoft.EntityFrameworkCore;
using POS.BLL.Contracts;
using POS.BLL.Entities;

namespace POS.BLL.Services
{
    internal class ProductManager : IProductManager
    {
        private readonly DbSet<DAL.Entities.Product> _products;
        private readonly POS.DAL.POSDbContext _dbContext;
        public ProductManager(DAL.POSDbContext dbContext)
        {
            _dbContext = dbContext;
            _products = dbContext.Products;
        }

        ProductBLL? GetByName(string name)
        {
            var dbProduct = _products.FirstOrDefault(p => p.Name.ToUpper() == name.ToUpper());
            if (dbProduct == null)
                return null;
            return new ProductBLL
            {
                Id = dbProduct.Id
            };
        }

        public ProductBLL Add(ProductBLL product)
        {
            var existingProduct = GetByName(product.Name);
            if (existingProduct != null)
                throw new ArgumentException($"Produkt me emrin {product.Name} ekziston ne sistem!");
            var dbProduct = new DAL.Entities.Product
            {
                Name = product.Name,
                Category = product.Category,
                Price = product.Price,
                Stock = product.Stock
            };
            _products.Add(dbProduct);
            _dbContext.SaveChanges();
            return GetById(dbProduct.Id);
        }

        public ProductBLL GetById(int id)
        {
            var dbProduct = _products.Find(id) ?? throw new InvalidDataException("Nuk ekziston produkti me kete id!");
            return new ProductBLL
            {
                Id = dbProduct.Id,
                Name = dbProduct.Name,
                Category = dbProduct.Category,
                Price = dbProduct.Price,
                Stock = dbProduct.Stock
            };
        }

        public void Delete(int id)
        {
            var dbProduct = _products.Find(id) ?? throw new InvalidDataException("Nuk ekziston produkti me kete id!");
            _products.Remove(dbProduct);
            _dbContext.SaveChanges();
        }

        public IEnumerable<ProductBLL> GetAll()
        {
            return _products.AsNoTracking()
                            .Select(p => new ProductBLL
                            {
                                Id = p.Id,
                                Name = p.Name,
                                Category = p.Category,
                                Price = p.Price,
                                Stock = p.Stock
                            })
                            .ToList();
        }

        public ProductBLL Update(int id, ProductBLL product)
        {
            var dbProduct = _products.Find(id) ?? throw new InvalidDataException("Nuk ekziston produkti me kete id!");
            dbProduct.Name = product.Name;
            dbProduct.Category = product.Category;
            dbProduct.Price = product.Price;
            dbProduct.Stock = product.Stock;
            _dbContext.SaveChanges();
            return GetById(dbProduct.Id);
        }
    }
}
