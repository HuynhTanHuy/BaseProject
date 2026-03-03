using MDM.BVCR.Domain.Dtos.Dashboards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Dashboards.Lifecycles
{
    public interface ILifecycleDashboardService
    {
        Task<List<MonthlyLifeCycleSummaryDto>> MonthlyLifecycle(int year);
        Task<List<RepairRequestByDepartmentDto>> AnnualRepairRequestByDepartment(int year);
    }
}
