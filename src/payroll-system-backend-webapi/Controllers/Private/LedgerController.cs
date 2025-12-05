using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.Ledgers.Commands;
using payroll_system_backend_application.Ledgers.Commands.UnarchiveRecord;
using payroll_system_backend_application.Ledgers.Queries.GetAllLedgers;

namespace payroll_system_backend_webapi.Controllers.Private
{
    [Route("api/private/ledger")]
    [ApiController]
    [EndpointGroupName("private")]
    [Authorize]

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
        public async Task<ActionResult<GetAllLedgersResponse>> GetAllLedgers([FromQuery] GetAllLedgersRequest request)
        {
            var result = await _mediator.Send(request);
            return Ok(result);
        }

        [HttpPost("archive-ledger")]
        public async Task<IActionResult> ArchiveLedger([FromBody] ArchiveRecordRequest request)
        {
            await _mediator.Send(request);
            return Ok();
        }

        [HttpPost("unarchive-ledger")]
        public async Task<IActionResult> UnarchiveLedger([FromBody] UnarchiveLedgerRequest request)
        {
            await _mediator.Send(request);
            return Ok();
        }
    }
}
