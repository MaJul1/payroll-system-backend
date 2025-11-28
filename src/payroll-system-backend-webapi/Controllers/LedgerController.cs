using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.Ledgers.Queries.GetAllLedger;

namespace payroll_system_backend_webapi.Controllers
{
    [Route("api/private/[controller]")]
    [ApiController]
    public class LedgerController : ControllerBase
    {
        private readonly ILogger<LedgerController> _logger;
        private readonly IMediator _mediator;

        public LedgerController(ILogger<LedgerController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpGet("get-all-ledgers")]
        public async Task<ActionResult<GetAllLedgerResponse>> GetAllLedgers([FromQuery] GetAllLedgerRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }
    }
}
