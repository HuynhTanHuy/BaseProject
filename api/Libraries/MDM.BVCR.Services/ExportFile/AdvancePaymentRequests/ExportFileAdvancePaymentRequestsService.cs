using AutoMapper;
using Azure.Core;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.ViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments.AdvancePayments;
using MDM.BVCR.Services.ExportWords;
using MDM.BVCR.Services.Lifecycles;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Xceed.Words.NET;
using Xceed.Workbooks.NET;

namespace MDM.BVCR.Services.ExportFile.AdvancePaymentRequests
{
    public class ExportFileAdvancePaymentRequestsService : MDMBaseService, IExportFileAdvancePaymentRequestsService
    {
        private readonly IRepository<AdvancePaymentRequest> _repository;
        private readonly IRepository<Contract> _contractRepository;
        private readonly IRepository<SupplierBankAccount> _supplierBankAccountRepository;

        private readonly ExportFileListService _exportFileListService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ExportFileAdvancePaymentRequestsService(
            IRepository<AdvancePaymentRequest> repository,
            IRepository<Contract> contractRepository,
            IRepository<SupplierBankAccount> supplierBankAccountRepository,
            ExportFileListService exportFileListService,
            IMapper mapper,
            IWebHostEnvironment env) 
        {
            _repository = repository;
            _contractRepository = contractRepository;
            _supplierBankAccountRepository = supplierBankAccountRepository;

            _exportFileListService = exportFileListService;
            _mapper = mapper;
            _env = env;


        }
        public async Task<byte[]> ExportAdvancePaymentRequest(Guid id, Guid monitorId, Guid fileWordId)
        {
            try
            {
                var AdvancePaymentRequest = await _repository.QueryableAsNoTracking()
                    .Where(x=> x.Id == id)
                    .Include(x => x.Contract)
                    .Include(x => x.SupplierBankAccount)
                    .Include(x => x.Requester)
                        .ThenInclude(d => d.Department)
                            .ThenInclude(h => h.Hospital)
                    .FirstOrDefaultAsync();

                if (AdvancePaymentRequest == null)
                    throw new Exception($"Không tìm thấy biên bản tạm ứng '{id}'");

                var AdvancePaymentRequestVm = _mapper.Map<AdvancePaymentRequestViewModel>(AdvancePaymentRequest);

                // Lấy file Word template từ DB / Storage
                var fileResult = await _exportFileListService.GetFileWordAsync(monitorId, fileWordId);
                if (fileResult == null)
                    throw new Exception("Không tìm thấy file Word mẫu");

                using (var ms = new MemoryStream(fileResult.FileContents))
                using (var doc = DocX.Load(ms))
                {
                    doc.ReplaceText("{HospitalName}", AdvancePaymentRequest.Requester?.Department?.Hospital?.Name ?? "");
                    doc.ReplaceText("{DepartmentName}", AdvancePaymentRequest.Requester?.Department?.Name ?? "");
                    doc.ReplaceText("{CodeQHNS}", AdvancePaymentRequest.Requester?.Department?.Hospital?.CodeQHNS ?? "");
                    doc.ReplaceText("{RequestDate}", AdvancePaymentRequestVm.RequestDate.ToString("dd/MM/yyyy") ?? "");
                    doc.ReplaceText("{No}", AdvancePaymentRequestVm.No ?? "");
                    doc.ReplaceText("{RequesterName}", AdvancePaymentRequestVm.RequesterName ?? "");
                    doc.ReplaceText("{AdvanceAmount}", AdvancePaymentRequestVm.AdvanceAmount.ToString("N0", new CultureInfo("vi-VN")) ?? "");
                    doc.ReplaceText("{AmountWord}", NumberToWordsConverter.ReadMoneyToVietnamese((long)AdvancePaymentRequestVm.AdvanceAmount) ?? "");
                    doc.ReplaceText("{AmountRate}", AdvancePaymentRequestVm.AdvanceRate.ToString() ?? "");
                    doc.ReplaceText("{ContractName}", AdvancePaymentRequestVm.ContractNo ?? "");
                    doc.ReplaceText("{CompanyName}", AdvancePaymentRequestVm.SupplierBankAccountName ?? "");
                    doc.ReplaceText("{Address}", "");
                    doc.ReplaceText("{AccountInfo}", NumberToWordsConverter.BuildAccountDisplay(AdvancePaymentRequestVm.SupplierBankAccountNumber, AdvancePaymentRequestVm.SupplierBankAccountName, "") ?? "");
                    doc.ReplaceText("{SolveTime}", AdvancePaymentRequestVm.DueDate.ToString("dd/MM/yyyy") ?? "");

                    doc.ReplaceText("{SignDate}", ( AdvancePaymentRequestVm.SignDate != null 
                                                    ? AdvancePaymentRequestVm.SignDate?.ToString("dd/MM/yyyy") 
                                                    : DateTime.Now.ToString("dd/MM/yyyy")) 
                                                    ?? "");


                    doc.ReplaceText("{R01}", "");
                    doc.ReplaceText("{R02}", "");
                    doc.ReplaceText("{R03}", "");
                    doc.ReplaceText("{R04}", "");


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
    }
}
