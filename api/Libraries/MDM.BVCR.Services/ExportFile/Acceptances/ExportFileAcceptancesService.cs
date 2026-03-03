using AutoMapper;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.ViewModels.Contracts.Acceptances;
using MDM.BVCR.Domain.ViewModels.Payments;
using MDM.BVCR.Services.ExportWords;
using MDM.BVCR.Services.Lifecycles;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Xceed.Document.NET;
using Xceed.Words.NET;
using Xceed.Workbooks.NET;

namespace MDM.BVCR.Services.ExportFile.Acceptances
{
    public class ExportFileAcceptancesService : MDMBaseService, IExportFileAcceptancesService
    {
        private readonly IRepository<Acceptance> _repository;
        private readonly IRepository<AcceptanceDetail> _acceptanceDetailrepository;
        private readonly IRepository<Contract> _contractRepository;

        private readonly ExportFileListService _exportFileListService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ExportFileAcceptancesService(
            IRepository<Acceptance> repository,
            IRepository<AcceptanceDetail> acceptanceDetailrepository,
            IRepository<Contract> contractRepository,
            ExportFileListService exportFileListService,
            IMapper mapper,
            IWebHostEnvironment env) 
        {
            _repository = repository;
            _contractRepository = contractRepository;
            _acceptanceDetailrepository = acceptanceDetailrepository;

            _exportFileListService = exportFileListService;
            _mapper = mapper;
            _env = env;


        }
        public async Task<byte[]> ExportAcceptance(Guid id, Guid monitorId, Guid fileWordId)
        {
            try
            {
                var Acceptance = await _repository.QueryableAsNoTracking()
                    .Where(x=> x.Id == id)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.Suppliers)
                    .Include(x => x.Contract)
                        .ThenInclude(x => x.SupplierBankAccount)
                            .ThenInclude(b => b.Bank)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.SupplierBankAccount)
                            .ThenInclude(sba => sba.Supplier)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.Details)
                        .ThenInclude(c => c.BiddingPackageDetail)
                        .ThenInclude(c => c.BiddingPackage)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.Details)
                        .ThenInclude(c => c.BiddingPackageDetail)
                        .ThenInclude(c => c.EquipmentGroup)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.Details)
                        .ThenInclude(c => c.BiddingPackageDetail)
                        .ThenInclude(c => c.MaterialGroup)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.Details)
                        .ThenInclude(c => c.BiddingPackageDetail)
                        .ThenInclude(c => c.ConsumableMaterialGroup)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.Details)
                        .ThenInclude(c => c.BiddingPackageDetail)
                        .ThenInclude(c => c.ExpenseGroup)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.Rep)
                        .ThenInclude(c => c.Department)
                        .ThenInclude(c => c.Hospital)

                .FirstOrDefaultAsync();
                if (Acceptance == null)
                    throw new Exception($"Không tìm thấy biên bản nghiệm thu trước lắp đặt '{id}'");

                var AcceptanceVm = _mapper.Map<AcceptanceViewModel>(Acceptance);

                // Lấy file Word template từ DB / Storage
                var fileResult = await _exportFileListService.GetFileWordAsync(monitorId, fileWordId);
                if (fileResult == null)
                    throw new Exception("Không tìm thấy file Word mẫu");

                using (var ms = new MemoryStream(fileResult.FileContents))
                using (var doc = DocX.Load(ms))
                {
                    doc.ReplaceText("{ContractNo}", Acceptance.Contract?.No ?? "");
                    doc.ReplaceText("{SignedDate}", Acceptance.Contract?.SignedDate?.ToString("dd/MM/yyyy") ?? "");
                    doc.ReplaceText("{BiddingPackageName}", Acceptance.Contract?.Details.FirstOrDefault()?.BiddingPackageDetail?.BiddingPackage?.Name ?? "");
                    doc.ReplaceText("{EstimateName}", Acceptance.Contract?.Details.FirstOrDefault()?.BiddingPackageDetail?.BiddingPackage?.EstimateName ?? "");
                    doc.ReplaceText("{HospitalName}", Acceptance.Contract?.Rep?.Department?.Hospital?.Name ?? "");
                    doc.ReplaceText("{Phone}", Acceptance.Contract?.Rep?.Department?.Hospital?.Phone ?? "");
                    doc.ReplaceText("{TaxCode}", Acceptance.Contract?.Rep?.Department?.Hospital?.TaxCode ?? "");
                    doc.ReplaceText("{AccountInfo}", Acceptance.Contract?.Rep?.Department?.Hospital?.BankAccount ?? "");
                    doc.ReplaceText("{RepName}", Acceptance.Contract?.Rep?.Name ?? "");
                    doc.ReplaceText("{RepDepartmentName}", Acceptance.Contract?.Rep?.Position?.Name ?? "");

                    doc.ReplaceText("{Date}", DateTime.Now.ToString("dd/MM/yyyy") ?? "");
                    BuildSupplierSection(
                        doc,
                        "{Oppositer}",
                        Acceptance.Contract?.Suppliers?.ToList() ?? new List<ContractSupplier>(),
                        Acceptance.Contract?.PartnerDisplayName
                    );
                    
                    var p = doc.Paragraphs.First(x => x.Text.Contains("{CompanyName}"));

                    var table = BuildContractDetailTable(doc, Acceptance.Details?.ToList());

                    if(table != null)
                    {
                        p.InsertTableAfterSelf(table);
                    }
                    p.ReplaceText("{CompanyName}", "");

                    var supplier = Acceptance.Contract?.Suppliers?.Where(x => x.IsLead).FirstOrDefault();
                    doc.ReplaceText("{Position}", supplier?.Supplier?.Position ?? "");
                    doc.ReplaceText("{Representative}", supplier?.Supplier?.Representative ?? "");
                    using (var outStream = new MemoryStream())
                    {
                        doc.SaveAs(outStream);
                        return outStream.ToArray();
                    }
                }
            }
            catch (Exception ex) 
            {
                throw new Exception("Lỗi khi export: " + ex.Message);
            }                               
        }

        public static void BuildSupplierSection(
            DocX doc,
            string placeholder,
            List<ContractSupplier> contractSuppliers,
            string partnerDisplayName = null
        )
        {
            Paragraph p =
                   doc.Paragraphs.FirstOrDefault(x => x.Text.Contains(placeholder)) ??
                   doc.Tables
                       .SelectMany(t => t.Rows)
                       .SelectMany(r => r.Cells)
                       .SelectMany(c => c.Paragraphs)
                       .FirstOrDefault(x => x.Text.Contains(placeholder));

            if (p == null)
                throw new Exception($"Không tìm thấy placeholder {placeholder} trong file Word");

            p.ReplaceText(placeholder, "");

            if (contractSuppliers == null || contractSuppliers.Count == 0)
                return;
        
            const double fontSize = 13;
            const float lineSpacing = 16f;
            const float spaceAfter = 4f;

            Paragraph current = p;

            Paragraph AddLine(string text, bool bold = false)
            {
                current = current.InsertParagraphAfterSelf(text)
                                 .FontSize(fontSize)
                                 .SpacingBefore(0)
                                 .SpacingAfter(spaceAfter);

                current.LineSpacing = lineSpacing;

                if (bold)
                    current.Bold();

                return current;
            }

            if (contractSuppliers.Count == 1)
            {
                var s = contractSuppliers[0];
                var bankAcc = s.Contract?.SupplierBankAccount;
                var supplier = bankAcc?.Supplier;
                var legal = supplier?.SupplierLegal;

                AddLine($"BÊN BÁN (Bên B): {bankAcc?.AccountHolderName ?? ""}", bold: true);
                AddLine($"Địa chỉ: {bankAcc?.Bank?.HeadOffice ?? ""}");
                AddLine($"Điện thoại: {supplier?.Phone ?? ""}");
                AddLine($"Tài khoản: {NumberToWordsConverter.BuildAccountDisplay(
                    bankAcc?.AccountNumber,
                    bankAcc?.AccountHolderName,
                    bankAcc?.BranchName) ?? ""}");
                AddLine($"Mã số thuế: {legal?.TaxCode ?? ""}");
                AddLine($"Đại diện: {supplier?.Representative ?? ""}    Chức vụ: {supplier?.Position ?? ""}");
            }
            else
            {
                AddLine($"BÊN BÁN (Bên B): {partnerDisplayName ?? ""}", bold: true);

                foreach (var s in contractSuppliers)
                {
                    var bankAcc = s.Contract?.SupplierBankAccount;
                    var supplier = bankAcc?.Supplier;
                    var legal = supplier?.SupplierLegal;

                    AddLine(string.Empty);

                    AddLine($"Tên công ty: {bankAcc?.AccountHolderName ?? ""}", bold: true);
                    AddLine($"Địa chỉ: {bankAcc?.Bank?.HeadOffice ?? ""}");
                    AddLine($"Điện thoại: {supplier?.Phone ?? ""}");
                    AddLine($"Tài khoản: {NumberToWordsConverter.BuildAccountDisplay(
                        bankAcc?.AccountNumber,
                        bankAcc?.AccountHolderName,
                        bankAcc?.BranchName) ?? ""}");
                    AddLine($"Mã số thuế: {legal?.TaxCode ?? ""}");
                    AddLine($"Đại diện: {supplier?.Representative ?? ""}    Chức vụ: {supplier?.Position ?? ""}");
                }
            }
            p.Remove(false);
        }

        public static Xceed.Document.NET.Table BuildContractDetailTable(
            DocX doc,
            List<AcceptanceDetail> acceptanceDetails)
        {
            if (acceptanceDetails == null || acceptanceDetails.Count == 0)
                return null;

            const double fontSize = 13;

            var table = doc.AddTable(acceptanceDetails.Count + 1, 4);
            table.Alignment = Xceed.Document.NET.Alignment.center;
            table.Design = TableDesign.TableGrid;

            SetCell(table, 0, 0, "STT", true, fontSize);
            SetCell(table, 0, 1, "Danh mục hàng hóa", true, fontSize);
            SetCell(table, 0, 2, "ĐVT", true, fontSize);
            SetCell(table, 0, 3, "Số lượng", true, fontSize);

            for (int i = 0; i < acceptanceDetails.Count; i++)
            {
                var bidding = acceptanceDetails[i]?.ContractDetail?.BiddingPackageDetail;

                var item = new object[]
                {
            bidding?.EquipmentGroup,
            bidding?.MaterialGroup,
            bidding?.ConsumableMaterialGroup,
            bidding?.ExpenseGroup
                }.FirstOrDefault(x => x != null);

                if (item == null)
                    continue;

                dynamic d = item;
                int row = i + 1;

                SetCell(table, row, 0, (i + 1).ToString(), false, fontSize);
                SetCell(table, row, 1, d.Name, false, fontSize);
                SetCell(table, row, 2, d.Unit, false, fontSize);
                SetCell(table, row, 3, d.Quantity?.ToString(), false, fontSize);
            }

            return table;
        }

        private static void SetCell(
            Xceed.Document.NET.Table table,
            int row,
            int col,
            string text,
            bool bold,
            double fontSize)
        {
            var p = table.Rows[row].Cells[col].Paragraphs[0];
            p.RemoveText(0);
            p.Append(text)
                .FontSize(fontSize)
                .Bold(bold);
            p.Alignment = Xceed.Document.NET.Alignment.center;
        }
    }
}
