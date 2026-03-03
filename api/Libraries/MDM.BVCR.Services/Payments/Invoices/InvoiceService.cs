using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Payments.Invoices;
using MDM.BVCR.Domain.ViewModels.Payments.Invoices;
using MDM.BVCR.Services.Payments.Invoices;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;

namespace MDM.BVCR.Services.Payments.Invoices;

public class InvoiceService : MDMBaseService, IInvoiceService
{
    private readonly IRepository<Invoice> _repository;
    private readonly IRepository<Contract> _contractRepository;
    private readonly IRepository<InvoiceDetail> _detailRepository;
    private readonly IRepository<ContractDetail> _contractDetailRepository;
    private readonly IWebHostEnvironment _env;

    private readonly Guid _currentUserId;

    public InvoiceService(
        IRepository<Invoice> repository,
        IRepository<Contract> contractRepository,
        IRepository<InvoiceDetail> detailRepository,
        IRepository<ContractDetail> contractDetailRepository,
        IWebHostEnvironment env,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractRepository = contractRepository;
        _detailRepository = detailRepository;
        _contractDetailRepository = contractDetailRepository;
        _env = env;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<InvoiceViewModel>> GetAll()
    {
        var invoices = await _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.Details)
                .ThenInclude(d => d.ContractDetail)
            .Where(x => !x.Delete)
            .ToListAsync();

        var viewModels = invoices.Select(invoice => _mapper.Map<InvoiceViewModel>(invoice)).ToList();

        return viewModels.AsQueryable();
    }

    public async Task<InvoiceViewModel> Add(PostInvoiceViewModel model)
    {
        if (model.ContractId.HasValue)
        {
            var contract = await _contractRepository.FindAsync(model.ContractId.Value);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");
        }

        var newData = _mapper.Map<PostInvoiceViewModel, Invoice>(model);
        newData.CreateDate = DateTime.Now;

        List<InvoiceDetail> details = null;
        if (model.Details != null && model.Details.Any())
        {
            details = new List<InvoiceDetail>();
            foreach (var item in model.Details)
            {
                var detail = _mapper.Map<PostInvoiceDetailViewModel, InvoiceDetail>(item);
                detail.Id = Guid.NewGuid();
                detail.InvoiceId = newData.Id;
                detail.CreateDate = DateTime.Now;


                // ContractDetailId là bắt buộc (non-nullable) theo migration
                if (!item.ContractDetailId.HasValue || item.ContractDetailId == Guid.Empty)
                {
                    if (!model.ContractId.HasValue)
                        throw new Exception("Không thể tạo InvoiceDetail khi không có ContractId.");

                    // Tìm ContractDetail đầu tiên của Contract
                    var contractDetail = await _contractDetailRepository.QueryableAsNoTracking()
                        .FirstOrDefaultAsync(x => x.ContractId == model.ContractId.Value && !x.Delete);

                    if (contractDetail != null)
                    {
                        detail.ContractDetailId = contractDetail.Id;
                    }
                    else
                    {
                        // Tạo ContractDetail mặc định nếu không tìm thấy
                        var defaultContractDetail = new ContractDetail
                        {
                            Id = Guid.NewGuid(),
                            ContractId = model.ContractId.Value,
                            TechnicalSpec = item.Name ?? "Không có thông số",
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            AmountAfterVAT = item.Amount,
                            Note = item.Note ?? "",
                            CreateDate = DateTime.Now
                        };
                        await _contractDetailRepository.AddAsync(defaultContractDetail);
                        await _contractDetailRepository.SaveNowAsync();
                        detail.ContractDetailId = defaultContractDetail.Id;
                    }
                }
                else
                {
                    // Validate ContractDetailId
                    var contractDetail = await _contractDetailRepository.FindAsync(item.ContractDetailId.Value);
                    if (contractDetail == null || contractDetail.Delete)
                        throw new Exception($"Không tìm thấy ContractDetail với Id {item.ContractDetailId.Value} trong hệ thống.");
                    
                    detail.ContractDetailId = contractDetail.Id;
                }

                details.Add(detail);
            }
        }

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();

        if (details != null && details.Any())
        {
            foreach (var detail in details)
            {
                await _detailRepository.AddAsync(detail);
            }
            await _detailRepository.SaveNowAsync();
        }


        var fullEntity = await _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.Details)
                .ThenInclude(d => d.ContractDetail)
            .FirstOrDefaultAsync(x => x.Id == newData.Id);

        var viewModel = _mapper.Map<InvoiceViewModel>(fullEntity);
        return viewModel;
    }

    public async Task<InvoiceViewModel> Update(Guid id, PostInvoiceViewModel model)
    {
        var invoice = await _repository.Queryable()
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (invoice == null)
            throw new Exception($"Không tìm thấy Invoice với Id {id} trong hệ thống!");


        if (model.ContractId.HasValue && model.ContractId.Value != invoice.ContractId)
        {
            var contract = await _contractRepository.FindAsync(model.ContractId.Value);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");
        }


        _mapper.Map(model, invoice);
        invoice.UpdateDate = DateTime.Now;


        if (model.Details != null)
        {
            // Xóa mềm tất cả details hiện có
            var existingDetails = invoice.Details.Where(d => !d.Delete).ToList();
            foreach (var oldDetail in existingDetails)
            {
                oldDetail.Delete = true;
                oldDetail.UpdateDate = DateTime.Now;
            }

            foreach (var item in model.Details)
            {
                var newDetail = _mapper.Map<PostInvoiceDetailViewModel, InvoiceDetail>(item);
                newDetail.Id = Guid.NewGuid();
                newDetail.InvoiceId = invoice.Id;
                newDetail.CreateDate = DateTime.Now;


                // ContractDetailId là bắt buộc (non-nullable) theo migration
                if (!item.ContractDetailId.HasValue || item.ContractDetailId == Guid.Empty)
                {
                    if (!model.ContractId.HasValue)
                        throw new Exception("Không thể tạo InvoiceDetail khi không có ContractId.");

                    // Tìm ContractDetail đầu tiên của Contract
                    var contractDetail = await _contractDetailRepository.QueryableAsNoTracking()
                        .FirstOrDefaultAsync(x => x.ContractId == model.ContractId.Value && !x.Delete);

                    if (contractDetail != null)
                    {
                        newDetail.ContractDetailId = contractDetail.Id;
                    }
                    else
                    {
                        // Tạo ContractDetail mặc định nếu không tìm thấy
                        var defaultContractDetail = new ContractDetail
                        {
                            Id = Guid.NewGuid(),
                            ContractId = model.ContractId.Value,
                            TechnicalSpec = item.Name ?? "Không có thông số",
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            AmountAfterVAT = item.Amount,
                            Note = item.Note ?? "",
                            CreateDate = DateTime.Now
                        };
                        await _contractDetailRepository.AddAsync(defaultContractDetail);
                        await _contractDetailRepository.SaveNowAsync();
                        newDetail.ContractDetailId = defaultContractDetail.Id;
                    }
                }
                else
                {
                    // Validate ContractDetailId
                    var contractDetail = await _contractDetailRepository.FindAsync(item.ContractDetailId.Value);
                    if (contractDetail == null || contractDetail.Delete)
                        throw new Exception($"Không tìm thấy ContractDetail với Id {item.ContractDetailId.Value} trong hệ thống.");
                    
                    newDetail.ContractDetailId = contractDetail.Id;
                }

                await _detailRepository.AddAsync(newDetail);
            }
        }

        await _repository.UpdateAsync(invoice);
        await _repository.SaveNowAsync();


        var fullEntity = await _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.Details)
                .ThenInclude(d => d.ContractDetail)
            .FirstOrDefaultAsync(x => x.Id == id);

        var viewModel = _mapper.Map<InvoiceViewModel>(fullEntity);
        return viewModel;
    }

    public async Task<bool> Delete(Guid id)
    {
        var invoice = await _repository.FindAsync(id);
        if (invoice == null || invoice.Delete)
            return false;

        invoice.Delete = true;
        invoice.UpdateDate = DateTime.Now;

        await _repository.UpdateAsync(invoice);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<InvoiceViewModel> UploadXml(Guid id, IFormFile file)
    {
        return await UploadInvoiceFileInternal(id, file, isXml: true);
    }

    public async Task<InvoiceViewModel> UploadPdf(Guid id, IFormFile file)
    {
        return await UploadInvoiceFileInternal(id, file, isXml: false);
    }

    private async Task<InvoiceViewModel> UploadInvoiceFileInternal(Guid id, IFormFile file, bool isXml)
    {
        if (file == null || file.Length == 0)
        {
            throw new Exception("File upload không hợp lệ!");
        }

        var invoice = await _repository.Queryable()
            .Include(x => x.Details)
            .Include(x => x.Contract)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (invoice == null)
        {
            throw new Exception($"Không tìm thấy Invoice với Id {id} trong hệ thống!");
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = isXml ? ".xml" : ".pdf";
        }

        var uploadDirectory = Path.Combine("uploads", "invoices", DateTime.Now.ToString("yy"), DateTime.Now.ToString("MM"), DateTime.Now.ToString("dd"));
        var uploadPath = Path.Combine(_env.WebRootPath, uploadDirectory);

        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        var oldPath = isXml ? invoice.XmlFilePath : invoice.PdfFilePath;
        if (!string.IsNullOrWhiteSpace(oldPath))
        {
            var fullOldPath = Path.Combine(_env.WebRootPath, oldPath);
            if (File.Exists(fullOldPath))
            {
                File.Delete(fullOldPath);
            }
        }

        var fileName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(uploadPath, fileName);

        await using (var stream = File.Create(fullPath))
        {
            await file.CopyToAsync(stream);
        }

        var relativePath = Path.Combine(uploadDirectory, fileName).Replace("\\", "/");

        if (isXml)
        {
            invoice.XmlFilePath = relativePath;
        }
        else
        {
            invoice.PdfFilePath = relativePath;
        }

        invoice.UpdateDate = DateTime.Now;

        await _repository.UpdateAsync(invoice);
        await _repository.SaveNowAsync();

        var fullEntity = await _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.Details)
                .ThenInclude(d => d.ContractDetail)
            .FirstOrDefaultAsync(x => x.Id == id);

        var viewModel = _mapper.Map<InvoiceViewModel>(fullEntity);
        return viewModel;
    }
}
