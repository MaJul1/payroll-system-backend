using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_webapi.Filters;

namespace payroll_system_backend_webapi.Controllers.Public
{
    [Route("api/public/ledger")]
    [ApiController]
    [EndpointGroupName("public")]
    [TypeFilter(typeof(PublicAuthorization))]
    public class LedgerController : ControllerBase
  {
    [HttpGet("get-all-ledgers")]
    public IActionResult GetAllLedgers()
    {
        return Ok("This is a public endpoint for getting all ledgers.");
    }
  }
}
