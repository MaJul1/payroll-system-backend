using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.Ledgers.Queries.GetAllLedgersNoOption;
using payroll_system_backend_webapi.Filters;

namespace payroll_system_backend_webapi.Controllers.Public
{
  [Route("api/public/ledger")]
  [ApiController]
  [EndpointGroupName("public")]
  [TypeFilter(typeof(PublicAuthorization))]
  public class LedgerController : ControllerBase
  {
    private IMediator _mediator;
    public LedgerController(IMediator mediator)
    {
      _mediator = mediator;
    }
    [HttpGet("get-all-ledgers")]
    public async Task<ActionResult<GetAllLedgersNoOptionResponse>> GetAllLedgers()
    {
      var response = await _mediator.Send(new GetAllLedgersNoOptionRequest());
      
      return Ok(response);
    }
  }
}
