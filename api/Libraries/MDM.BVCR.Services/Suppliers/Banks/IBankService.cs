
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Core.Models.Suppliers.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MDM.BVCR.Core.Interfaces
{
    public interface IBankService
    {
        public  Task<List<BankViewModel>> GetAll();
    }
}
