using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.Dtos.Dashboards
{
    public class LifecycleDashboardDto
    {
    }
    public class MonthlyLifeCycleSummaryDto
    {
        public int Month { get; set; }
        public int WarrantyCount { get; set; }
        public int MaintenanceCount { get; set; }
        public int InspectionCount { get; set; }
    }
    public class RepairRequestByDepartmentDto
    {
        public Guid DepartmentId { get; set; }
        public string DepartmentCode { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public int RequestCount { get; set; }
    }
}
