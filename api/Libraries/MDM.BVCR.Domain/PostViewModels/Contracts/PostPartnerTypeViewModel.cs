using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.PostViewModels.Contracts
{
    public class PostPartnerTypeViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public bool IsUsing { get; set; }
    }
}
