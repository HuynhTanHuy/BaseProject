using AutoMapper;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.ViewModels.Payments;
using MDM.BVCR.Services.ExportWords;
using MDM.BVCR.Services.Lifecycles;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Xceed.Words.NET;
using Xceed.Workbooks.NET;

namespace MDM.BVCR.Services.ExportFile.PaymentRequests
{
    public class ExportFilePaymentRequestsService : MDMBaseService, IExportFilePaymentRequestsService
    {
        private readonly IRepository<PaymentRequest> _repository;
        private readonly IRepository<PaymentMethod> _paymentMethodRepository;
        private readonly IRepository<Contract> _contractRepository;
        private readonly IRepository<Department> _departmentRepository;
        private readonly IRepository<PaymentRequestInvoice> _paymentRequestInvoiceRepository;
        private readonly IRepository<SupplierBankAccount> _supplierBankAccountRepository;
        private readonly IRepository<Staff> _staffRepository;

        private readonly ExportFileListService _exportFileListService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public ExportFilePaymentRequestsService(
            IRepository<PaymentRequest> repository,
            IRepository<PaymentMethod> paymentMethodRepository,
            IRepository<Contract> contractRepository,
            IRepository<Department> departmentRepository,
            IRepository<PaymentRequestInvoice> paymentRequestInvoiceRepository,
            IRepository<SupplierBankAccount> supplierBankAccountRepository,
            IRepository<Staff> staffRepository,
            ExportFileListService exportFileListService,
            IMapper mapper,
            IWebHostEnvironment env) 
        {
            _repository = repository;
            _paymentMethodRepository = paymentMethodRepository;
            _contractRepository = contractRepository;
            _departmentRepository = departmentRepository;
            _paymentRequestInvoiceRepository = paymentRequestInvoiceRepository;
            _supplierBankAccountRepository = supplierBankAccountRepository;
            _staffRepository = staffRepository;

            _exportFileListService = exportFileListService;
            _mapper = mapper;
            _env = env;


        }
        public async Task<byte[]> ExportPaymentRequest(Guid id, Guid monitorId, Guid fileWordId)
        {
            try
            {
                var paymentRequest = await _repository.QueryableAsNoTracking()
                    .Where(x=> x.Id == id)
                    .Include(x => x.PaymentMethod)
                    .Include(x => x.SupplierBankAccount)
                    .Include(x => x.Requester)
                    .Include(x => x.Department)
                        .ThenInclude(h => h.Hospital)
                    .FirstOrDefaultAsync();
                if (paymentRequest == null)
                    throw new Exception($"Không tìm thấy biên bản đề nghị thanh toán '{id}'");

                var paymentRequestVm = _mapper.Map<PaymentRequestViewModel>(paymentRequest);

                // Lấy file Word template từ DB / Storage
                var fileResult = await _exportFileListService.GetFileWordAsync(monitorId, fileWordId);
                if (fileResult == null)
                    throw new Exception("Không tìm thấy file Word mẫu");

                using (var ms = new MemoryStream(fileResult.FileContents))
                using (var doc = DocX.Load(ms))
                {
                    doc.ReplaceText("{HospitalName}", paymentRequest.Department?.Hospital?.Name ?? "");
                    doc.ReplaceText("{DepartmentName}", paymentRequestVm.DepartmentName ?? "");
                    doc.ReplaceText("{CodeQHNS}", paymentRequest.Department?.Hospital?.CodeQHNS ?? "");
                    doc.ReplaceText("{RequestDate}", paymentRequestVm.RequestDate?.ToString("dd/MM/yyyy") ?? "");
                    doc.ReplaceText("{No}", paymentRequestVm.No ?? "");
                    doc.ReplaceText("{RequesterName}", paymentRequestVm.RequesterName ?? "");
                    doc.ReplaceText("{Description}", "");
                    doc.ReplaceText("{Location}", "");
                    doc.ReplaceText("{DurationTime}", "");
                    doc.ReplaceText("{PaymentMethod}", paymentRequestVm.PaymentMethodName ?? "");
                    doc.ReplaceText("{CompanyName}", paymentRequestVm.AccountHolderName ?? "");
                    doc.ReplaceText("{Address}", "");
                    doc.ReplaceText("{AccountInfo}", NumberToWordsConverter.BuildAccountDisplay(paymentRequestVm.SupplierBankAccountNumber, paymentRequestVm.AccountHolderName, "") ?? "");
                    doc.ReplaceText("{Content}", paymentRequestVm.Content ?? "");
                    doc.ReplaceText("{Quantity}", "");
                    doc.ReplaceText("{Note}", paymentRequestVm.Note ?? "");
                    doc.ReplaceText("{AdvanceDeductedAmount}", paymentRequestVm.AdvanceDeductedAmount.ToString("N0", new CultureInfo("vi-VN")) ?? "");
                    doc.ReplaceText("{ActualPaymentAmount}", paymentRequestVm.ActualPaymentAmount.ToString("N0", new CultureInfo("vi-VN")) ?? "");
                    doc.ReplaceText("{TotalQuantity}", "");
                    doc.ReplaceText("{TotalAmount}", paymentRequestVm.TotalAmount.ToString("N0", new CultureInfo("vi-VN")) ?? "");
                    doc.ReplaceText("{PriceText}", NumberToWordsConverter.ReadMoneyToVietnamese((long)paymentRequestVm.TotalAmount) ?? "");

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
