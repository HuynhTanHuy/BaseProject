using MDM.BVCR.Domain.PostViewModels.Payments.Invoices;
using MDM.BVCR.Domain.ViewModels.Payments.Invoices;
using Microsoft.AspNetCore.Http;

namespace MDM.BVCR.Services.Payments.Invoices
{
    public interface IInvoiceService
    {
        public Task<IQueryable<InvoiceViewModel>> GetAll();
        public Task<InvoiceViewModel> Add(PostInvoiceViewModel model);
        public Task<InvoiceViewModel> Update(Guid id, PostInvoiceViewModel model);
        public Task<bool> Delete(Guid id);

        Task<InvoiceViewModel> UploadXml(Guid id, IFormFile file);

        Task<InvoiceViewModel> UploadPdf(Guid id, IFormFile file);
    }
}
