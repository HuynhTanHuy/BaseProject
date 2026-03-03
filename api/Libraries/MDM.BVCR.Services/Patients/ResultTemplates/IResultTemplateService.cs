using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.ResultTemplates
{
    public interface IResultTemplateService
    {
        Task<IQueryable<ResultTemplateViewModel>> GetAll();
    }
}
