using AutoMapper;
using AutoMapper.QueryableExtensions;

using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Core.Models.Suppliers;

using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Suppliers;

using MDM.BVCR.Services.ExportWords;

using Xceed.Document.NET;
using Xceed.Words.NET;

namespace MDM.BVCR.Services.ExportFile.GoodsReviceNotes
{
    public class ExportFileGoodsReviceNotesService
        : MDMBaseService, IExportFileGoodsReviceNotesService
    {
        private readonly IRepository<GoodsReceivedNote> _goodsReceivedNoteResponse;
        private readonly IRepository<Hospital> _hospitalResponse;
        private readonly IRepository<Staff> _staffResponse;
        private readonly IRepository<Equipment> _equipmentResponse;
        private readonly IRepository<Supplier> _supplierResponse;
        private readonly IRepository<BiddingPackage> _biddingPackageResponse;

        private readonly ExportFileListService _exportFileListService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ExportFileGoodsReviceNotesService(
            ExportFileListService exportFileListService,
            IRepository<GoodsReceivedNote> goodsReceivedNoteResponse,
            IRepository<Equipment> equipmentResponse,
            IRepository<Hospital> hospitalResponse,
            IRepository<Staff> staffResponse,
            IRepository<Supplier> supplierResponse,
            IRepository<BiddingPackage> bidingPackageResponse,
            //IRepository<BiddingPackageItem> biddingPackageItemResponse,
            IMapper mapper,
            IWebHostEnvironment env)
        {
            _exportFileListService = exportFileListService;
            _goodsReceivedNoteResponse = goodsReceivedNoteResponse;
            _equipmentResponse = equipmentResponse;
            _hospitalResponse = hospitalResponse;
            _staffResponse = staffResponse;
            _supplierResponse = supplierResponse;
            _biddingPackageResponse = bidingPackageResponse;
            _mapper = mapper;
            _env = env;
        }

        public async Task<byte[]> ExportGoodsReviceNote(
            Guid id,
            Guid monitorId,
            Guid fileWordId)
        {
            var goodsReceivedNoteVm = await _goodsReceivedNoteResponse.Queryable()
                .Where(x => !x.Delete && x.Id == id)
                .ProjectTo<GoodsReceivedNoteViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (goodsReceivedNoteVm == null)
                throw new Exception($"Không tìm thấy phiếu nhập kho {id}");

            var fileResult = await _exportFileListService
                .GetFileWordAsync(monitorId, fileWordId);

            if (fileResult == null)
                throw new Exception("Không tìm thấy file Word mẫu");

            var hospitalVm = await _hospitalResponse.Queryable()
                .Where(x => !x.Delete)
                .ProjectTo<HospitalViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (hospitalVm == null)
                throw new Exception("Information Hospital Error");

            var staffVm = await _staffResponse.Queryable()
                .Where(x => !x.Delete)
                .ProjectTo<StaffViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (staffVm == null)
                throw new Exception("Staff Information Not Found");

            var equipmentIds = goodsReceivedNoteVm.Equipments
                .Select(e => e.EquipmentId)
                .ToList();

            var equipmentVm = await _equipmentResponse.Queryable()
                .Where(x => equipmentIds.Contains(x.Id))
                .ToListAsync();

            var sumEquipment = goodsReceivedNoteVm.Equipments.Count;
            var sumTotalOriginalPrice = equipmentVm.Sum(e => e.OriginalPrice);
            var sumTotalOriginalPriceText =
                NumberToWordsConverter.DocSoThanhChu(sumTotalOriginalPrice);

            var supplierVm = await _supplierResponse.Queryable()
                .Where(x => !x.Delete)
                .ProjectTo<SupplierViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (supplierVm == null)
                throw new Exception("Information Supplier Error");

            var biddingPackageVm = await _biddingPackageResponse.Queryable()
                .Where(x => !x.Delete)
                .ProjectTo<BiddingPackageViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            using var ms = new MemoryStream(fileResult.FileContents);
            using var doc = DocX.Load(ms);

            doc.ReplaceText("{GovernedBy}", hospitalVm.GovernedBy ?? "");
            doc.ReplaceText("{HospitalName}", hospitalVm.Name ?? "");
            doc.ReplaceText("{CodeQHNS}", hospitalVm.CodeQHNS ?? "");
            doc.ReplaceText("{DepartmentName}", goodsReceivedNoteVm.RequestDepartmentName ?? "");
            doc.ReplaceText("{TicketNumber}", goodsReceivedNoteVm.Code ?? "");
            doc.ReplaceText("{AssigneeName}", goodsReceivedNoteVm.AssigneeName ?? "");
            doc.ReplaceText("{HandoverStaffName}", goodsReceivedNoteVm.HandoverStaffName ?? "");
            doc.ReplaceText("{HandoverDepartmentName}", goodsReceivedNoteVm.HandoverDepartmentName ?? "");
            doc.ReplaceText("{StorageName}", goodsReceivedNoteVm.StorageName ?? "");
            doc.ReplaceText("{PositionName}", staffVm.PositionName ?? "");
            doc.ReplaceText("{Reason}", goodsReceivedNoteVm.Content ?? "");
            doc.ReplaceText("{SupplierName}", supplierVm.Name ?? "");
            doc.ReplaceText("{BiddingPackageName}", biddingPackageVm?.Name ?? "");
            doc.ReplaceText("{Approver}", biddingPackageVm?.Approver ?? "");
            doc.ReplaceText(
                "{DecisionDate}",
                biddingPackageVm?.DecisionDate?.ToString("'ngày' dd 'tháng' MM 'năm' yyyy") ?? "");
            doc.ReplaceText("{DecisionNumber}", biddingPackageVm?.DecisionNumber ?? "");
            doc.ReplaceText("{DecisionName}", biddingPackageVm?.Name ?? "");
            doc.ReplaceText("{ContractNumber}", biddingPackageVm?.ContractNumber ?? "");
            doc.ReplaceText(
                "{ContractDate}",
                biddingPackageVm?.ContractDate?.ToString("'ngày' dd 'tháng' MM 'năm' yyyy") ?? "");
            doc.ReplaceText("{EstimateName}", biddingPackageVm?.EstimateName ?? "");
            doc.ReplaceText("{ReceiptNumber}", goodsReceivedNoteVm.Code ?? "");
            doc.ReplaceText("{InvoiceNumber}", goodsReceivedNoteVm.Number ?? "");
            doc.ReplaceText(
                "{InvoiceDate}",
                goodsReceivedNoteVm.ReceivingDate?.ToString("'ngày' dd 'tháng' MM 'năm' yyyy") ?? "");

            doc.ReplaceText(
                "{SigningDate}",
                goodsReceivedNoteVm.ApprovalDate.HasValue
                    ? $"Ngày {goodsReceivedNoteVm.ApprovalDate:dd} tháng {goodsReceivedNoteVm.ApprovalDate:MM} năm {goodsReceivedNoteVm.ApprovalDate:yyyy}"
                    : "");

            var table = doc.Tables.FirstOrDefault(t =>
                t.Rows.Any(r =>
                    r.Cells.Any(c =>
                        c.Paragraphs.Any(p => p.Text.Contains("{STT}")))));

            if (table != null && goodsReceivedNoteVm.Equipments?.Any() == true)
            {
                var templateRow = table.Rows.First(r =>
                    r.Cells.Any(c =>
                        c.Paragraphs.Any(p => p.Text.Contains("{STT}"))));

                foreach (var (eq, index) in goodsReceivedNoteVm.Equipments.Select((e, i) => (e, i)))
                {
                    var newRow = table.InsertRow(templateRow, table.RowCount - 1);
                    var eqDb = equipmentVm.FirstOrDefault(x => x.Id == eq.EquipmentId);

                    newRow.ReplaceText("{STT}", (index + 1).ToString());
                    newRow.ReplaceText("{EquipmentName}", eq.EquipmentName ?? "");
                    newRow.ReplaceText("{CodeTSCD}", eqDb?.CodeTSCD ?? "");
                    newRow.ReplaceText("{MadeIn}", eqDb?.Origin ?? "");
                    newRow.ReplaceText("{Unit}", eqDb?.Unit ?? "");
                    newRow.ReplaceText("{MadeYear}", eqDb?.CreateDate.ToString("yyyy") ?? "");
                    newRow.ReplaceText("{StartYear}", eqDb?.ExpiryDate?.ToString("yyyy") ?? "");
                    newRow.ReplaceText("{OriginalPrice}", eqDb?.OriginalPrice.ToString("N0") ?? "");
                    newRow.ReplaceText("{DepRate}", eqDb?.DepreciationRate.ToString() ?? "");
                }

                templateRow.Remove();
            }

            doc.ReplaceText(
                "{SumEquipment}",
                $"({NumberToWordsConverter.DocSoThanhChu(sumEquipment)} khoản)");

            doc.ReplaceText(
                "{SumTotalOriginalPrice}",
                sumTotalOriginalPrice.ToString("N0"));

            doc.ReplaceText(
                "{AcceptedAmountInWords}",
                sumTotalOriginalPriceText);

            using var outStream = new MemoryStream();
            doc.SaveAs(outStream);

            return outStream.ToArray();
        }
    }
}
