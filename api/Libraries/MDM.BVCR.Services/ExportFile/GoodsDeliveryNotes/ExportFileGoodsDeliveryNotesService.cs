using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using MDM.BVCR.Services.ExportWords;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Xceed.Words.NET;
using Xceed.Document.NET;

namespace MDM.BVCR.Services.ExportFile.GoodsDeliveryNotes
{
    public class ExportFileGoodsDeliveryNotesService : MDMBaseService, IExportFileGoodsDeliveryNotesService
    {
        private readonly IRepository<GoodsDeliveryNote> _goodsDeliveryNoteRepository;
        private readonly IRepository<Hospital> _hospitalRepository;
        private readonly IRepository<Staff> _staffRepository;
        private readonly IRepository<Equipment> _equipmentRepository;
        private readonly IRepository<Supplier> _supplierRepository;
        private readonly IRepository<BiddingPackage> _biddingPackageRepository;
        //private readonly IRepository<BiddingPackageItem> _biddingPackageItemRepository;
        private readonly ExportFileListService _exportFileListService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ExportFileGoodsDeliveryNotesService(
            ExportFileListService exportFileListService,
            IRepository<GoodsDeliveryNote> goodsDeliveryNoteRepository,
            IRepository<Equipment> equipmentRepository,
            IRepository<Hospital> hospitalRepository,
            IRepository<Staff> staffRepository,
            IRepository<Supplier> supplierRepository,
            IRepository<BiddingPackage> biddingPackageRepository,
            //IRepository<BiddingPackageItem> biddingPackageItemRepository,
            IMapper mapper,
            IWebHostEnvironment env)
        {
            _exportFileListService = exportFileListService;
            _goodsDeliveryNoteRepository = goodsDeliveryNoteRepository;
            _equipmentRepository = equipmentRepository;
            _hospitalRepository = hospitalRepository;
            _staffRepository = staffRepository;
            _supplierRepository = supplierRepository;
            _biddingPackageRepository = biddingPackageRepository;
            //_biddingPackageItemRepository = biddingPackageItemRepository;
            _mapper = mapper;
            _env = env;
        }

        public async Task<byte[]> ExportGoodsDeliveryNote(Guid id, Guid monitorId, Guid fileWordId)
        {
            // Lấy phiếu xuất kho
            var goodsDeliveryNoteVm = await _goodsDeliveryNoteRepository.Queryable()
                .Where(x => !x.Delete && x.Id == id)
                .ProjectTo<GoodsDeliveryNoteViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            if (goodsDeliveryNoteVm == null)
                throw new Exception($"Không tìm thấy phiếu xuất kho {id}");

            // Lấy file Word template
            var fileResult = await _exportFileListService.GetFileWordAsync(monitorId, fileWordId);
            if (fileResult == null)
                throw new Exception("Không tìm thấy file Word mẫu");

            // Lấy hospital
            var hospitalVm = await _hospitalRepository.Queryable()
                .Where(x => !x.Delete)
                .ProjectTo<HospitalViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            if (hospitalVm == null)
                throw new Exception("Thông tin bệnh viện không hợp lệ");

            // Lấy thông tin nhân viên
            var staffVm = await _staffRepository.Queryable()
                .Where(x => !x.Delete)
                .ProjectTo<StaffViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            if (staffVm == null)
                throw new Exception("Thông tin nhân viên không hợp lệ");

            // Lấy danh sách thiết bị
            var equipmentIds = goodsDeliveryNoteVm.Equipments.Select(e => e.EquipmentId).ToList();
            var equipmentVm = await _equipmentRepository.Queryable()
                .Where(x => equipmentIds.Contains(x.Id))
                .ToListAsync();

            var sumEquipment = goodsDeliveryNoteVm.Equipments.Count;
            var sumTotalOriginalPrice = equipmentVm.Sum(e => e.OriginalPrice);
            var sumTotalOriginalPriceText = NumberToWordsConverter.DocSoThanhChu(sumTotalOriginalPrice);

            // Lấy thông tin nhà cung cấp
            var supplierVm = await _supplierRepository.Queryable()
                .Where(x => !x.Delete)
                .ProjectTo<SupplierViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            // Lấy thông tin gói thầu
            var biddingPackageVm = await _biddingPackageRepository.Queryable()
                .Where(x => !x.Delete)
                .ProjectTo<BiddingPackageViewModel>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            //var biddingPackageItemVm = await _biddingPackageItemRepository.Queryable()
            //    .Where(x => !x.Delete)
            //    .ProjectTo<BiddingPackageItemViewModel>(_mapper.ConfigurationProvider)
            //    .FirstOrDefaultAsync();

            // Load Word template
            using (var ms = new MemoryStream(fileResult.FileContents))
            using (var doc = DocX.Load(ms))
            {
                // --- Replace placeholder chung ---
                doc.ReplaceText("{GovernedBy}", hospitalVm.GovernedBy ?? "");
                doc.ReplaceText("{HospitalName}", hospitalVm.Name ?? "");
                doc.ReplaceText("{CodeQHNS}", hospitalVm.CodeQHNS ?? "");
                doc.ReplaceText("{DepartmentName}", goodsDeliveryNoteVm.RequestDepartmentName ?? "");
                doc.ReplaceText("{TicketNumber}", goodsDeliveryNoteVm.Code ?? "");
                doc.ReplaceText("{RequestDepartmentName}", goodsDeliveryNoteVm.RequestDepartmentName ?? "");
                doc.ReplaceText("{DecisionNumber}", biddingPackageVm?.DecisionNumber ?? "");
                doc.ReplaceText("{DecisionDate}", biddingPackageVm?.DecisionDate?.ToString("'ngày' dd 'tháng' MM 'năm' yyyy") ?? "");
                doc.ReplaceText("{Approver}", biddingPackageVm?.Approver ?? "");
                doc.ReplaceText("{BiddingPackageName}", biddingPackageVm?.Name ?? "");
                doc.ReplaceText("{EstimateName}", biddingPackageVm?.EstimateName ?? "");
                doc.ReplaceText("{ContractNumber}", biddingPackageVm?.ContractNumber ?? "");
                doc.ReplaceText("{ContractDate}", biddingPackageVm?.ContractDate?.ToString("'ngày' dd 'tháng' MM 'năm' yyyy") ?? "");
                //doc.ReplaceText("{BiddingPackageItemInvoiceNumber}", biddingPackageItemVm?.InvoiceNumber != null ? $"Hóa đơn {biddingPackageItemVm.InvoiceNumber}" : "");
                //doc.ReplaceText("{BiddingPackageItemInvoiceDate}", biddingPackageItemVm?.InvoiceDate?.ToString("'ngày' dd 'tháng' MM 'năm' yyyy") ?? "");
                doc.ReplaceText("{SupplierName}", supplierVm?.Name ?? "");

                doc.ReplaceText("{HandoverStaffName}", goodsDeliveryNoteVm.HandoverStaffName ?? "");
                doc.ReplaceText("{AssigneeName}", goodsDeliveryNoteVm.AssigneeName ?? "");
                doc.ReplaceText("{HandoverDepartmentName}", goodsDeliveryNoteVm.HandoverDepartmentName ?? "");
                doc.ReplaceText("{StorageName}", goodsDeliveryNoteVm.StorageName ?? "");
                doc.ReplaceText("{PositionName}", staffVm.PositionName ?? "");
                doc.ReplaceText("{ReceiptNumber}", goodsDeliveryNoteVm.Code ?? "");


                if (goodsDeliveryNoteVm.ApprovalDate.HasValue)
                {
                    var d = goodsDeliveryNoteVm.ApprovalDate.Value;
                    doc.ReplaceText("{SigningDate}", $"Ngày {d:dd} tháng {d:MM} năm {d:yyyy}");
                }
                else doc.ReplaceText("{SigningDate}", "");

                // --- Table Equipments ---
                var table = doc.Tables.FirstOrDefault(t => t.Rows.Any(r => r.Cells.Any(c => c.Paragraphs.Any(p => p.Text.Contains("{STT}")))));
                if (table != null && goodsDeliveryNoteVm.Equipments?.Count > 0)
                {
                    var templateRow = table.Rows.First(r => r.Cells.Any(c => c.Paragraphs.Any(p => p.Text.Contains("{STT}"))));

                    foreach (var (eq, i) in goodsDeliveryNoteVm.Equipments.Select((e, idx) => (e, idx)))
                    {
                        var newRow = table.InsertRow(templateRow, table.RowCount - 1);
                        var eqDb = equipmentVm.FirstOrDefault(x => x.Id == eq.EquipmentId);

                        newRow.ReplaceText("{STT}", (i + 1).ToString());
                        newRow.ReplaceText("{EquipmentName}", eq.EquipmentName ?? "");
                        newRow.ReplaceText("{CodeTSCD}", eqDb?.CodeTSCD ?? "");
                        newRow.ReplaceText("{Unit}", eqDb?.Unit ?? "");
                        newRow.ReplaceText("{MadeIn}", eqDb?.Origin ?? "");
                        newRow.ReplaceText("{MadeYear}", eqDb?.CreateDate.ToString("yyyy") ?? "");
                        newRow.ReplaceText("{StartYear}", eqDb?.ExpiryDate?.ToString("yyyy") ?? "");
                        newRow.ReplaceText("{OriginalPrice}", eqDb?.OriginalPrice.ToString("N0") ?? "");
                        newRow.ReplaceText("{DepRate}", eqDb?.DepreciationRate.ToString() ?? "");
                    }

                    templateRow.Remove();
                }

                // --- Replace tổng số ---
                doc.ReplaceText("{SumTotalOriginalPrice}", sumTotalOriginalPrice.ToString("N0"));
                doc.ReplaceText("{AcceptedAmountInWords}", sumTotalOriginalPriceText);

                using (var outStream = new MemoryStream())
                {
                    doc.SaveAs(outStream);
                    return outStream.ToArray();
                }
            }
        }
    }
}
