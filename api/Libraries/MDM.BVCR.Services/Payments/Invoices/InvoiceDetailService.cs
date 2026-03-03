using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Payments.Invoices;
using MDM.BVCR.Domain.ViewModels.Payments.Invoices;
using MDM.BVCR.Services.Payments.Invoices;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Payments.Invoices;

public class InvoiceDetailService : MDMBaseService, IInvoiceDetailService
{
    private readonly IRepository<InvoiceDetail> _repository;
    private readonly IRepository<ContractDetail> _contractDetailRepository;
    private readonly IRepository<Invoice> _invoiceRepository;

    private readonly Guid _currentUserId;

    public InvoiceDetailService(
        IRepository<InvoiceDetail> repository,
        IRepository<ContractDetail> contractDetailRepository,
        IRepository<Invoice> invoiceRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractDetailRepository = contractDetailRepository;
        _invoiceRepository = invoiceRepository; 
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<InvoiceDetailViewModel>> GetAll()
    {
        var invoiceDetails = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.ContractDetail)
            .Include(x => x.Invoice)
            .Where(x => !x.Delete));
            
        return invoiceDetails.ProjectTo<InvoiceDetailViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<InvoiceDetail> Add(PostInvoiceDetailViewModel model)
    {
        try
        {
            var contractDetail = await _contractDetailRepository.FindAsync(model.ContractDetailId);
            if (contractDetail == null)
                throw new Exception("Chi tiết hợp đồng không tồn tại trong hệ thống.");

            //var invoice = await _invoiceRepository.FindAsync(model.InvoiceId);
            //if (invoice == null)
            //    throw new Exception("Hóa đơn không tồn tại trong hệ thống.");

            var data = _mapper.Map<InvoiceDetail>(model);
            data.CreateDate = DateTime.Now;

            await _repository.AddAsync(data);
            await _repository.SaveNowAsync();

            return data;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi lưu: " + ex.Message);
        }
    }
    public async Task<bool> Update(Guid id, PostInvoiceDetailViewModel model)
    {
        try
        {
            var data = await _repository.Queryable().FirstOrDefaultAsync(x => !x.Delete && x.Id.Equals(id));
            if (data == null)
            {
                throw new Exception($"Không tìm thấy Id {id} trong hệ thống");
            }

            data = _mapper.Map(model, data);
            data.UpdateDate = DateTime.Now;

            await _repository.UpdateAsync(data);
            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi cập nhật: " + ex.Message);
        }
    }

    public async Task<bool> Delete(Guid id)
    {
        try
        {
            var invoiceDetail = await _repository.FindAsync(id);
            if (invoiceDetail == null) return false;
            invoiceDetail.Delete = true;
            invoiceDetail.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}