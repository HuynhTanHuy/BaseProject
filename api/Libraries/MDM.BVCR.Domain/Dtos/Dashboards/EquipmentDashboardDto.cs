using MDM.BVCR.Utility.Enums.Equipments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.Dtos.Dashboards
{
    public class EquipmentDashboardDto
    {
    }
    public class EquipmentDepartmentStatsDto
    {
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public int Condition1 { get; set; }
        public int Condition2 { get; set; }
        public int Condition3 { get; set; }
        public int Condition4 { get; set; }
        public decimal TotalOriginalPrice { get; set; }
    }

    public class EquipmentGroupStatsDto
    {
        public string Group { get; set; }
        public int Count { get; set; }
        public decimal TotalOriginalPrice { get; set; }
    }

    public class RepairedEquipmentDto
    {
        public Guid EquipmentId { get; set; }
        public string EquipmentCode { get; set; } = string.Empty;
        public string EquipmentName { get; set; } = string.Empty;
        public int Count { get; set; }
    }


    public class StatusStatsDto
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }

    public class ConditionStatsDto
    {
        public string Condition { get; set; }
        public int Count { get; set; }
    }
}
