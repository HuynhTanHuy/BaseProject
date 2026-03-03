using MDM.BVCR.Core;
using MDM.BVCR.Domain.Dtos.Dashboards;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Dashboards.Storages
{
    public class StorageDashboardService: IStorageDashboardService
    {

        private readonly MDMDbContext _context;

        public StorageDashboardService(MDMDbContext context)
        {
            _context = context;
        }
        public async Task<List<MonthlyEquipmentStorageSummaryDto>> MonthlyEquipmentStorage(int year)
        {
            // Query nhập kho
            var receivedData = await _context.GoodsReceivedNotes
                .Where(x => x.ReceivingDate.HasValue && x.ReceivingDate.Value.Year == year)
                .GroupBy(x => x.ReceivingDate.Value.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    ReceivedNotes = g.Count(),
                    ReceivedEquipments = g.SelectMany(x => x.Equipments).Count()
                })
                .ToListAsync();

            // Query xuất kho
            var deliveredData = await _context.GoodsDeliveryNotes
                .Where(x => x.ReleasingDate.HasValue && x.ReleasingDate.Value.Year == year)
                .GroupBy(x => x.ReleasingDate.Value.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    DeliveryNotes = g.Count(),
                    DeliveredEquipments = g.SelectMany(x => x.Equipments).Count()
                })
                .ToListAsync();

            // Gộp dữ liệu 12 tháng
            var result = Enumerable.Range(1, 12).Select(month => new MonthlyEquipmentStorageSummaryDto
            {
                Month = month,
                ReceivedNoteCount = receivedData.FirstOrDefault(r => r.Month == month)?.ReceivedNotes ?? 0,
                DeliveryNoteCount = deliveredData.FirstOrDefault(d => d.Month == month)?.DeliveryNotes ?? 0,
                ReceivedEquipmentCount = receivedData.FirstOrDefault(r => r.Month == month)?.ReceivedEquipments ?? 0,
                DeliveredEquipmentCount = deliveredData.FirstOrDefault(d => d.Month == month)?.DeliveredEquipments ?? 0
            }).ToList();

            return result;
        }

    }
}
