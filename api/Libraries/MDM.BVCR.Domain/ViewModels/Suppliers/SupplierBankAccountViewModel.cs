using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.Suppliers
{
   public class SupplierBankAccountViewModel: ViewModelEntityNotDelete
    {
        public string AccountNumber { get; set; }
        public string AccountHolderName { get; set; }
        public string BranchName { get; set; }
        public bool IsUsing { get; set; }

        public Guid SupplierId { get; set; }
        public string SupplierName { get; set; } 

        public Guid BankId { get; set; }
        public string BankName { get; set; } 

    }
}
