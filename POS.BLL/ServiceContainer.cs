using POS.BLL.Contracts;
using POS.BLL.Services;

namespace POS.BLL
{
    public class ServiceContainer
    {
        private IUserManager _userManager;
        public IUserManager UserManager
        {
            get
            {
                _userManager ??= new UserManager();
                //if (_userManager == null)
                //    _userManager = new UserManager();
                return _userManager;
            }
        }
    }
}
