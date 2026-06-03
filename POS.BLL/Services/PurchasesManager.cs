using POS.BLL.Contracts;
using POS.BLL.Entities;
using POS.DAL;

namespace POS.BLL.Services
{

    internal class PurchasesManager : IPurchasesManager
    {
        private readonly POSDbContext _dbContext;
        public PurchasesManager(POSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddPurchase(InvoiceBLL model)
        {
            //valido nqs ekzistojne te dhenat e user, furnitorit dhe produkteve
            var transaction = _dbContext.Database.BeginTransaction();
            try
            {
                DAL.Entities.Invoice invoice = new DAL.Entities.Invoice
                {
                    TotalAmount = model.Items.Sum(x => x.Quantity * x.Price),
                    UserId = model.User.Id,
                    VendorId = model.Vendor.Id
                };
                _dbContext.Invoices.Add(invoice);
                _dbContext.SaveChanges();
                foreach (var item in model.Items)
                {
                    DAL.Entities.InvoiceItem invoiceItem = new DAL.Entities.InvoiceItem
                    {
                        InvoiceId = invoice.Id,
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        Price = item.Price
                    };
                    _dbContext.InvoiceItems.Add(invoiceItem);
                }
                _dbContext.SaveChanges();
                foreach (var item in model.Items)
                {
                    var product = _dbContext.Products.Find(item.Product.Id);
                    product.Stock += item.Quantity;
                }
                _dbContext.SaveChanges();
                var vendor = _dbContext.Vendors.Find(model.Vendor.Id);
                vendor.TotalSpent += invoice.TotalAmount;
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
