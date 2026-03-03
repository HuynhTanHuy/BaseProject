using AutoMapper;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Services.Lifecycles;
using Microsoft.AspNetCore.Hosting;
using Xceed.Words.NET;
using Xceed.Workbooks.NET;

namespace MDM.BVCR.Services.ExportFile.RepairsNotes
{
    public class ExportFileRepairsNotesService : MDMBaseService, IExportFileRepairsNotesService
    {
        private readonly ILifecycleService _lifecycleService;
        private readonly ExportFileListService _exportFileListService;
        private readonly IRepository<Staff> _staffResponse;
        private readonly IRepository<Hospital> _hospitalResponse;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ExportFileRepairsNotesService(ExportFileListService exportFileListService, ILifecycleService lifecycleService, IRepository<Staff> staffResponse, IRepository<Hospital> hospitalResponse, IMapper mapper, IWebHostEnvironment env)
        {
            _exportFileListService = exportFileListService;
            _lifecycleService = lifecycleService;
            _exportFileListService = exportFileListService;
            _staffResponse = staffResponse;
            _hospitalResponse = hospitalResponse;
            _mapper = mapper;
            _env = env;


        }
        public async Task<byte[]> ExportRepairNote(Guid id, Guid monitorId, Guid fileWordId)
        {
            // Lấy biên bản sửa chữa
            var repairNoteVm = (await _lifecycleService.GetRepair(id)).FirstOrDefault();
            if (repairNoteVm == null)
                throw new Exception($"Không tìm thấy biên bản sửa chữa {id}");
            // Lấy file Word template từ DB / Storage
            var fileResult = await _exportFileListService.GetFileWordAsync(monitorId, fileWordId);
            if (fileResult == null)
                throw new Exception("Không tìm thấy file Word mẫu");

            using (var ms = new MemoryStream(fileResult.FileContents))
            using (var doc = DocX.Load(ms))
            {
                doc.ReplaceText("{EquipmentName}", repairNoteVm.RepairRequest.EquipmentName ?? "");
                doc.ReplaceText("{DepartmentName}", repairNoteVm.RepairRequest.CreationDepartment ?? "");
                doc.ReplaceText("{ProducingCountry}", repairNoteVm.RepairRequest.EquipmentCountry ?? "");
                var serial = repairNoteVm.RepairRequest.EquipmentCode;
                var lastPart = serial?.Split('.').Last() ?? "";
                doc.ReplaceText("{SerialNumber}", lastPart);
                doc.ReplaceText("{Brand}", repairNoteVm.RepairRequest.EquipmentManufacture ?? "");
                doc.ReplaceText("{Model}", repairNoteVm.RepairRequest.EquipmentBrand ?? "");
                doc.ReplaceText("{SurveyContent}", repairNoteVm.RepairRequest.SurveyContent ?? "");
                doc.ReplaceText("{UseDate}", repairNoteVm.RepairRequest.UseDate ?? "");
                doc.ReplaceText("{SurveyEngineerName}", repairNoteVm.RepairRequest.SurveyEngineerName ?? "");
                var received = repairNoteVm.RepairRequest.ReceivedDate;

                string formattedDate = $"Vào lúc {received:HH} giờ {received:mm} phút. Ngày {received:dd/MM/yyyy}.";
                doc.ReplaceText("{ReceivedDate}", formattedDate);

                using (var outStream = new MemoryStream())
                {
                    doc.SaveAs(outStream);
                    return outStream.ToArray();
                }   

            }


        }
    }
}
