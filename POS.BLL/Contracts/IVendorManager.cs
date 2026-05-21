using POS.BLL.Entities;

namespace POS.BLL.Contracts
{
    public interface IVendorManager
    {
        VendorBLL Add(VendorBLL vendor);
        VendorBLL GetById(int id);
        VendorBLL Update(int id, VendorBLL vendor);
        void Delete(int id);
        IEnumerable<VendorBLL> GetAll();
    }
}
