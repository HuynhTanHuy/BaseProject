using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.ExportWords;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Words.NET;

namespace MDM.BVCR.Services.ExportFile.ReturnAssetNotes
{
    public class ExportFileReturnAssetNotesService : IExportFileReturnAssetNotesService

    {
        private readonly IRepository<GoodsReceivedNote> _goodsReceivedNoteResponse;
        private readonly IRepository<Equipment> _equipmentResponse;

        private readonly ExportFileListService _exportFileListService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
       
        public ExportFileReturnAssetNotesService(ExportFileListService exportFileListServiceIRepository, IRepository<GoodsReceivedNote> goodsReceivedNoteResponse, IRepository<Equipment> equipmentResponse, IMapper mapper, IWebHostEnvironment env)
        {
            _goodsReceivedNoteResponse = goodsReceivedNoteResponse;
            _equipmentResponse = equipmentResponse;
            _exportFileListService = exportFileListServiceIRepository;
            _mapper = mapper;
            _env = env;
        }

        public async Task<byte[]> ExportReturnAssetNote(Guid id, Guid monitorId, Guid fileWordId)
        {
            // Lấy phiếu nhập kho
            var goodsReceivedNoteVm = await _goodsReceivedNoteResponse.Queryable()
                .Where(x => !x.Delete && x.Id == id)
                .ProjectTo<GoodsReceivedNoteViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (goodsReceivedNoteVm == null)
                throw new Exception($"Không tìm thấy phiếu nhập kho {id}");

            // Lấy file Word template từ DB / Storage
            var fileResult = await _exportFileListService.GetFileWordAsync(monitorId, fileWordId);
            if (fileResult == null)
                throw new Exception("Không tìm thấy file Word mẫu");

            // Lấy danh sách equipment từ DB
            var equipmentId = goodsReceivedNoteVm.Equipments.Select(e => e.EquipmentId).ToList();
            var equipmentVm = await _equipmentResponse.Queryable()
                .Where(x => equipmentId.Contains(x.Id))
                .ToListAsync();


            using (var ms = new MemoryStream(fileResult.FileContents))
            using (var doc = DocX.Load(ms))
            {
                doc.ReplaceText("{HandoverDepartmentName}", goodsReceivedNoteVm.HandoverDepartmentName ?? "");
                doc.ReplaceText("{TicketNumber}", goodsReceivedNoteVm.Code.ToString() ?? "");
        

                if (goodsReceivedNoteVm.ApprovalDate.HasValue)
                {
                    var d = goodsReceivedNoteVm.ApprovalDate.Value;
                    var formattedDate = $"Ngày {d:dd} tháng {d:MM} năm {d:yyyy}";
                    doc.ReplaceText("{SigningDate}", formattedDate);
                }
                else
                {
                    doc.ReplaceText("{SigningDate}", "");
                }

                // --- Table Equipments ---
                var table = doc.Tables.FirstOrDefault(t =>
                    t.Rows.Any(r => r.Cells.Any(c => c.Paragraphs.Any(p => p.Text.Contains("{STT}")))));

                if (table != null && goodsReceivedNoteVm.Equipments?.Count > 0)
                {
                    var templateRow = table.Rows
                        .FirstOrDefault(r => r.Cells.Any(c => c.Paragraphs.Any(p => p.Text.Contains("{STT}"))));

                    if (templateRow == null)
                        throw new Exception("Không tìm thấy dòng template chứa {STT}");

                    foreach (var (eq, i) in goodsReceivedNoteVm.Equipments.Select((e, idx) => (e, idx)))
                    {
                        var newRow = table.InsertRow(templateRow, table.RowCount - 1);
                        var eqDb = equipmentVm.FirstOrDefault(x => x.Id == eq.EquipmentId);
           
                    
                        newRow.ReplaceText("{STT}", (i + 1).ToString());
                        newRow.ReplaceText("{CodeTSCD}", eqDb?.CodeTSCD ?? "");
                        newRow.ReplaceText("{EquipmentName}", eq?.EquipmentName ?? "");
                        newRow.ReplaceText("{Unit}", eqDb?.Unit ?? "");
                        Console.WriteLine("Content = " + goodsReceivedNoteVm.Content);
                        Console.WriteLine("Note = " + goodsReceivedNoteVm.Note);

                        newRow.ReplaceText("{ReturnReason}", goodsReceivedNoteVm?.Content ?? "");
                        newRow.ReplaceText("{Note}", goodsReceivedNoteVm?.Note ?? "");
                    }
          

                    templateRow.Remove();
                }

                using (var outStream = new MemoryStream())
                {
                    doc.SaveAs(outStream);
                    return outStream.ToArray();
                }
            }
        }
    
    }
}
