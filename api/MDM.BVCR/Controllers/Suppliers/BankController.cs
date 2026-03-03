using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Core.Models.Suppliers.ViewModels;
using MDM.BVCR.Services.Suppliers.Banks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Linq;
using System.Threading.Tasks;

namespace MDM.BVCR.Controllers.Suppliers
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Banks")]
    [ApiController]
    [Authorize]
    public class BankController(IBankService service) : OdataBaseController
    {
        // GET: odata/Banks
        [HttpGet]
        [EnableQuery]
        public async Task<IActionResult> Get()
        {
            var result = await service.GetAll();
            return Ok(result);
        }

   
    }
}
