using Microsoft.EntityFrameworkCore;
using POS.BLL.Contracts;
using POS.BLL.Entities;

namespace POS.BLL.Services
{
    internal class VendorManager : IVendorManager
    {
        private readonly DbSet<DAL.Entities.Vendor> _vendors;
        private readonly DAL.POSDbContext _dbContext;
        public VendorManager(DAL.POSDbContext dbContext)
        {
            _dbContext = dbContext;
            _vendors = dbContext.Vendors;
        }

        VendorBLL? GetByPhoneNo(string phoneNo)
        {
            var vendor = _vendors.FirstOrDefault(c => c.PhoneNo == phoneNo);
            if (vendor == null)
            {
                return null;
            }
            return new VendorBLL
            {
                Id = vendor.Id,
                Name = vendor.Name
            };
        }

        public VendorBLL Add(VendorBLL vendor)
        {
            var existingVendor = GetByPhoneNo(vendor.PhoneNo);
            if (existingVendor != null)
            {
                throw new InvalidDataException("Klienti me kete numer telefoni ekziston!");
            }
            var dalVendor = new DAL.Entities.Vendor
            {
                Name = vendor.Name,
                PhoneNo = vendor.PhoneNo,
                TotalSpent = vendor.TotalSpent
            };
            _vendors.Add(dalVendor);
            _dbContext.SaveChanges();
            return GetById(dalVendor.Id);
        }

        public void Delete(int id)
        {
            var dbVendor = _vendors.Find(id) ?? throw new KeyNotFoundException("Nuk ezkiston furnitori me kete id");
            _vendors.Remove(dbVendor);
            _dbContext.SaveChanges();
        }

        public IEnumerable<VendorBLL> GetAll()
        {
            return _vendors.AsNoTracking()
                           .Select(c => new VendorBLL
                           {
                               Id = c.Id,
                               Name = c.Name,
                               PhoneNo = c.PhoneNo,
                               TotalSpent = c.TotalSpent
                           }).ToList();
        }

        public VendorBLL GetById(int id)
        {
            var dbVendor = _vendors.Find(id) ?? throw new KeyNotFoundException("Nuk ezkiston klienti me kete id");
            return new VendorBLL
            {
                Id = dbVendor.Id,
                Name = dbVendor.Name,
                PhoneNo = dbVendor.PhoneNo,
                TotalSpent = dbVendor.TotalSpent
            };
        }

        public VendorBLL Update(int id, VendorBLL vendor)
        {
            var dbVendor = _vendors.Find(id) ?? throw new KeyNotFoundException("Nuk ezkiston klienti me kete id");
            dbVendor.Name = vendor.Name;
            dbVendor.TotalSpent = vendor.TotalSpent;
            dbVendor.PhoneNo = vendor.PhoneNo;
            _dbContext.SaveChanges();
            return GetById(id);
        }
    }
}
