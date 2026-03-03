using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.Dtos.Dashboards
{
    public class StorageDashboardDto
    {
    }
    public class MonthlyEquipmentStorageSummaryDto
    {
        public int Month { get; set; }
        public int ReceivedNoteCount { get; set; }
        public int DeliveryNoteCount { get; set; }
        public int ReceivedEquipmentCount { get; set; }
        public int DeliveredEquipmentCount { get; set; }
    }
}
