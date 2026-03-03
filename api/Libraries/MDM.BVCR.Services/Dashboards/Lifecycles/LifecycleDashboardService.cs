using MDM.BVCR.Core;
using MDM.BVCR.Domain.Dtos.Dashboards;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Dashboards.Lifecycles
{
    public class LifecycleDashboardService: ILifecycleDashboardService
    {
        private readonly MDMDbContext _context;

        public LifecycleDashboardService(MDMDbContext context)
        {
            _context = context;
        }
        public async Task<List<MonthlyLifeCycleSummaryDto>> MonthlyLifecycle(int year)
        {
            // Tạo mảng 12 tháng mặc định = 0
            var result = Enumerable.Range(1, 12)
                .Select(m => new MonthlyLifeCycleSummaryDto
                {
                    Month = m,
                    WarrantyCount = 0,
                    MaintenanceCount = 0,
                    InspectionCount = 0
                }).ToList();

            // Query đếm theo tháng cho WarrantyHit
            var warrantyGroups = await _context.WarrantyHits
                .Where(w => w.StartDate.Year == year)
                .GroupBy(w => w.StartDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            // Query đếm theo tháng cho MaintenanceHit
            var maintenanceGroups = await _context.MaintenanceHits
                .Where(m => m.StartDate.Year == year)
                .GroupBy(m => m.StartDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            // Query đếm theo tháng cho InspectionHit
            var inspectionGroups = await _context.InspectionHits
                .Where(i => i.StartDate.Year == year)
                .GroupBy(i => i.StartDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            // Gán kết quả vào list result
            foreach (var item in warrantyGroups)
            {
                var month = item.Month;
                result[month - 1].WarrantyCount = item.Count;
            }
            foreach (var item in maintenanceGroups)
            {
                var month = item.Month;
                result[month - 1].MaintenanceCount = item.Count;
            }
            foreach (var item in inspectionGroups)
            {
                var month = item.Month;
                result[month - 1].InspectionCount = item.Count;
            }
            return result;
        }
        public async Task<List<RepairRequestByDepartmentDto>> AnnualRepairRequestByDepartment(int year)
        {
            var result = await _context.RepairRequests
                .Where(r => r.CreateDate.Year == year)
                .GroupBy(r => new
                {
                    DepartmentId = r.CreationStaff.Department.Id,
                    DepartmentCode = r.CreationStaff.Department.Code,
                    DepartmentName = r.CreationStaff.Department.Name
                })
                .Select(g => new RepairRequestByDepartmentDto
                {
                    DepartmentId = g.Key.DepartmentId,
                    DepartmentCode = g.Key.DepartmentCode,
                    DepartmentName = g.Key.DepartmentName,
                    RequestCount = g.Count()
                })
                .OrderByDescending(x => x.RequestCount)
                .ToListAsync();

            return result;
        }

    }
}
