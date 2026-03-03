using AutoMapper;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.ViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Domain.ViewModels.Payments;
using MDM.BVCR.Services.ExportWords;
using MDM.BVCR.Services.Lifecycles;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Xceed.Document.NET;
using Xceed.Words.NET;
using Xceed.Workbooks.NET;

namespace MDM.BVCR.Services.ExportFile.LiquidationContracts
{
    public class ExportFileLiquidationContractsService : MDMBaseService, IExportFileLiquidationContractsService
    {
        private readonly IRepository<LiquidationContract> _repository;
        private readonly IRepository<Contract> _contractRepository;
        private readonly IRepository<LiquidationContractDetail> _liquidationContractDetailRepository;

        private readonly ExportFileListService _exportFileListService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ExportFileLiquidationContractsService(
            IRepository<LiquidationContract> repository,
            IRepository<Contract> contractRepository,
            IRepository<LiquidationContractDetail> liquidationContractDetailRepository,
            ExportFileListService exportFileListService,
            IMapper mapper,
            IWebHostEnvironment env) 
        {
            _repository = repository;
            _contractRepository = contractRepository;
            _liquidationContractDetailRepository = liquidationContractDetailRepository;

            _exportFileListService = exportFileListService;
            _mapper = mapper;
            _env = env;


        }
        public async Task<byte[]> ExportLiquidationContract(Guid id, Guid monitorId, Guid fileWordId)
        {
            try
            {
                var LiquidationContract = await _repository.QueryableAsNoTracking()
                    .Where(x=> x.Id == id)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.Suppliers)
                    .Include(x => x.Contract)
                        .ThenInclude(x => x.SupplierBankAccount)
                            .ThenInclude(b => b.Bank)
                    .Include(x => x.Contract)
                        .ThenInclude(c => c.SupplierBankAccount)
                            .ThenInclude(sba => sba.Supplier)
                    .FirstOrDefaultAsync();

                if (LiquidationContract == null)
                    throw new Exception($"Không tìm thấy biên bản thanh lý hợp đồng '{id}'");

                var LiquidationContractVm = _mapper.Map<LiquidationContractViewModel>(LiquidationContract);

                // Lấy file Word template từ DB / Storage
                var fileResult = await _exportFileListService.GetFileWordAsync(monitorId, fileWordId);
                if (fileResult == null)
                    throw new Exception("Không tìm thấy file Word mẫu");

                using (var ms = new MemoryStream(fileResult.FileContents))
                using (var doc = DocX.Load(ms))
                {
                    doc.ReplaceText("{Date}", DateTime.Now.ToString("dd/MM/yyyy") ?? "");
                    BuildSupplierSection(
                        doc,
                        "{Oppositer}",
                        LiquidationContract.Contract?.Suppliers?.ToList() ?? new List<ContractSupplier>(),
                        LiquidationContract.Contract?.PartnerDisplayName
                    );


                    doc.ReplaceText("{CompanyName}", LiquidationContract.Contract?.SupplierBankAccount.AccountHolderName ?? "");
                   
                    doc.ReplaceText("{TotalAmount}", LiquidationContract.Contract?.TotalAmount.ToString("N0", new CultureInfo("vi-VN")) ?? "");
                    doc.ReplaceText("{WordAmount}", NumberToWordsConverter.ReadMoneyToVietnamese((long)LiquidationContract.Contract.TotalAmount) ?? "");

                    doc.ReplaceText("{RepDepartmentName}", "");
                    doc.ReplaceText("{RepName}", "");

                    var supplier = LiquidationContract.Contract?.Suppliers?.Where(x => x.IsLead).FirstOrDefault();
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
            if (contractSuppliers == null || contractSuppliers.Count == 0)
                return;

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
    }
}
