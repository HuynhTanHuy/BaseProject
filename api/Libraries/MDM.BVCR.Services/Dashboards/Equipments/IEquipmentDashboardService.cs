using MDM.BVCR.Domain.Dtos.Dashboards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Dashboards.Equipments
{
    public interface IEquipmentDashboardService
    {
        Task<List<EquipmentDepartmentStatsDto>> GetEquipmentByDepartmentAsync();
        Task<List<EquipmentGroupStatsDto>> GetEquipmentByGroupAsync();
        Task<List<RepairedEquipmentDto>> GetTopRepairedEquipmentsAsync();
        Task<List<StatusStatsDto>> GetEquipmentByStatusAsync();
        Task<List<ConditionStatsDto>> GetEquipmentByConditionAsync();
    }
}
