using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.Adjustments.Commands;

namespace payroll_system_backend_webapi.Controllers
{
    [Route("api/private/adjustment")]
    [ApiController]
    public class AdjustmentController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AdjustmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create-adjustment")]
        public async Task<IActionResult> CreateAdjustment([FromBody] CreateAdjustmentRequest request)
        {
            await _mediator.Send(request);

            return Ok();
        }
    }
}
