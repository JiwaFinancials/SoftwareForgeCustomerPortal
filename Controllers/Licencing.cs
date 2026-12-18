using JiwaFinancials.Jiwa.JiwaServiceModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using ServiceStack;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;

namespace JiwaCustomerPortal.Controllers
{
    [ApiController]
    public class Licencing : ControllerBase
    {
        [HttpGet("/downloadlicences")]
        public async Task<IActionResult> Getdownloadlicences(string CompanyName, string? Version = null)
        {
            LicenceRenewGETRequest licenceRenewGETRequest = new LicenceRenewGETRequest() { CompanyName = CompanyName, Version = Version };
            List<JiwaFinancials.Jiwa.JiwaServiceModel.Licencing.Licence> licences = await JiwaAPI.GetAsync(licenceRenewGETRequest, jiwaAPIKey: Config.JiwaAPIKey);

            return Ok(licences);
        }


        [HttpPost("/licenceaudit")]
        public async Task<IActionResult> LicenceAudit([FromBody] LicenceAuditPOSTRequest request)
        {
            request.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            await JiwaAPI.PostAsync<IReturnVoid>(request, jiwaAPIKey: Config.JiwaAPIKey);

            return Ok();
        }
    }
}
