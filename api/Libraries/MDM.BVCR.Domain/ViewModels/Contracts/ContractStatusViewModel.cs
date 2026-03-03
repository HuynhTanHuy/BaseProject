using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.Contracts
{
    public class ContractStatusViewModel: ViewModelEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public bool IsUsing { get; set; }
    }
}
