using POS.BLL.Contracts;
using POS.BLL.Services;

namespace POS.BLL
{
    public class ServiceContainer
    {
        private readonly DAL.POSDbContext _dbContext;
        public ServiceContainer(DAL.POSDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        private IUserManager _userManager;
        public IUserManager UserManager
        {
            get
            {
                _userManager ??= new UserManager(_dbContext);
                //if (_userManager == null)
                //    _userManager = new UserManager();
                return _userManager;
            }
        }

        private IProductManager _productManager;
        public IProductManager ProductManager
        {
            get
            {
                _productManager ??= new ProductManager(_dbContext);
                return _productManager;
            }
        }

        private IClientManager _clientManager;
        public IClientManager ClientManager
        {
            get
            {
                _clientManager ??= new ClientManager(_dbContext);
                return _clientManager;
            }
        }

        private IVendorManager _vendorManager;
        public IVendorManager VendorManager
        {
            get
            {
                _vendorManager ??= new VendorManager(_dbContext);
                return _vendorManager;
            }
        }

        private ISaleService _saleService;
        public ISaleService SaleService
        {
            get
            {
                _saleService ??= new SaleService(_dbContext);
                return _saleService;
            }
        }

        private IPurchasesManager _purchasesManager;
        public IPurchasesManager PurchasesManager
        {
            get
            {
                _purchasesManager ??= new PurchasesManager(_dbContext);
                return _purchasesManager;

            }
        }
    }
}
