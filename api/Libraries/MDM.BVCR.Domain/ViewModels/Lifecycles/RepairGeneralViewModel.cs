using MDM.BVCR.Domain.ViewModels.Lifecycles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.Lifecycles
{
    public class RepairGeneralViewModel
    {
        public string RepairButton { get; set; }
        public RepairRequestViewModel RepairRequest { get; set; }
        public List<RepairPlanningViewModel> RepairPlannings { get; set; }
        public EquipmentMovingViewModel EquipmentMoving { get; set; }
        public List<RepairHitViewModel> RepairHits { get; set; }
    }
}
