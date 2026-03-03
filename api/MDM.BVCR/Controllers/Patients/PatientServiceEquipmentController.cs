using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Services.Patients.PatientServiceEquipments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Patients
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/PatientServiceEquipments")]
    [ApiController]
    [Authorize]
    public class PatientServiceEquipmentController(IPatientServiceEquipmentService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<PatientServiceEquipmentViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
