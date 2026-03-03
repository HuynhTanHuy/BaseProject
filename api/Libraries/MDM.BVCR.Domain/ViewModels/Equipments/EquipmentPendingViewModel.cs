using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class EquipmentPendingViewModel
    {
        public Guid Id { get; set; }
        public bool IsPending { get; set; }
    }
}
