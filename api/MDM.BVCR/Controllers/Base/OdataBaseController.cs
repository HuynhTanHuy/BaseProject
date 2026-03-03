using MDM.BVCR.Dto.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace MDM.BVCR.Controllers.Base
{
    public class OdataBaseController : ODataController
    {
        protected JsonResult ErrosResponse(string errorMessage)
        {
            var error = new JsonResult(new Response
            {
                Success = false,
                Errors = [errorMessage]
            })
            { StatusCode = 400 };
            return error;
        }
    }
}
