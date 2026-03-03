using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class GoodsReceivedNoteTypeViewModel : ViewModelEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public bool IsWithSupplier { get; set; }
        public bool IsUsing { get; set; }
    }
}
