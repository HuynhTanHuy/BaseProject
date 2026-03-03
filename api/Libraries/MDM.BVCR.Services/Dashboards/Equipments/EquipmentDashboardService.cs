using AutoMapper;
using MDM.BVCR.Core;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.Dtos.Dashboards;
using MDM.BVCR.Services.Files;
using MDM.BVCR.Utility.Enums.Equipments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Dashboards.Equipments
{
    public class EquipmentDashboardService: IEquipmentDashboardService
    {
        private readonly MDMDbContext _context;

        public EquipmentDashboardService(MDMDbContext context)
        {
            _context = context;
        }
        public async Task<List<EquipmentDepartmentStatsDto>> GetEquipmentByDepartmentAsync()
        {
            return await _context.Equipments
                .Where(e => !e.Delete)
                .SelectMany(e => e.Managements.DefaultIfEmpty(), (e, m) => new
                {
                    DepartmentCode = m.Department.Code ?? "Không rõ",
                    DepartmentName = m.Department.Name ?? "Không rõ",
                    e.Condition,
                    e.OriginalPrice
                })
                .GroupBy(x => new { x.DepartmentCode, x.DepartmentName })
                .Select(g => new EquipmentDepartmentStatsDto
                {
                    DepartmentCode = g.Key.DepartmentCode,
                    DepartmentName = g.Key.DepartmentName,
                    Condition1 = g.Count(x => x.Condition == EquipmentCondition.Condition1),
                    Condition2 = g.Count(x => x.Condition == EquipmentCondition.Condition2),
                    Condition3 = g.Count(x => x.Condition == EquipmentCondition.Condition3),
                    Condition4 = g.Count(x => x.Condition == EquipmentCondition.Condition4),
                    TotalOriginalPrice = g.Sum(x => x.OriginalPrice)
                })
                .ToListAsync();
        }

        public async Task<List<EquipmentGroupStatsDto>> GetEquipmentByGroupAsync()
        {
            return await _context.Equipments
                .Where(e => !e.Delete)
                .GroupBy(e => e.EquipmentGroup.Name ?? "Không rõ")
                .Select(g => new EquipmentGroupStatsDto
                {
                    Group = g.Key,
                    Count = g.Count(),
                    TotalOriginalPrice = g.Sum(e => e.OriginalPrice)
                })
                .ToListAsync();
        }

        public async Task<List<RepairedEquipmentDto>> GetTopRepairedEquipmentsAsync()
        {
            var top10 = await _context.RepairRequests
                .Where(r => !r.Delete)
                .GroupBy(r => r.EquipmentId)
                .Select(g => new
                {
                    EquipmentId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync();

            var equipmentIds = top10.Select(x => x.EquipmentId).ToList();
            var equipments = await _context.Equipments
                .Where(e => equipmentIds.Contains(e.Id))
                .ToListAsync();

            var result = top10
                .Join(equipments,
                      x => x.EquipmentId,
                      e => e.Id,
                      (x, e) => new RepairedEquipmentDto
                      {
                          EquipmentId = e.Id,
                          EquipmentCode = e.Code,
                          EquipmentName = e.Name,
                          Count = x.Count
                      })
                .ToList();

            return result;
        }

        public async Task<List<StatusStatsDto>> GetEquipmentByStatusAsync()
        {
            return await _context.Equipments
                .Where(e => !e.Delete)
                .GroupBy(e => e.Status)
                .Select(g => new StatusStatsDto
                {
                    Status = g.Key.GetDescription(),
                    Count = g.Count()
                })
                .ToListAsync();
        }

        public async Task<List<ConditionStatsDto>> GetEquipmentByConditionAsync()
        {
            return await _context.Equipments
                .Where(e => !e.Delete)
                .GroupBy(e => e.Condition)
                .Select(g => new ConditionStatsDto
                {
                    Condition = g.Key.GetDescription(),
                    Count = g.Count()
                })
                .ToListAsync();
        }
    }
}
