using MDM.BVCR.Domain.Dtos.Dashboards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Dashboards.Storages
{
    public interface IStorageDashboardService
    {
        Task<List<MonthlyEquipmentStorageSummaryDto>> MonthlyEquipmentStorage(int year);
    }
}
