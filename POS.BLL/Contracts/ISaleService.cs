using POS.BLL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.BLL.Contracts
{
    public interface ISaleService
    {
        void AddSale(SaleBLL entity);
    }
}
