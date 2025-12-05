using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.Adjustments.Commands;
using payroll_system_backend_application.Adjustments.Commands.DeleteAdjustment;
using payroll_system_backend_application.Adjustments.Commands.EditAdjustment;
using payroll_system_backend_application.Adjustments.Queries.GetAllAdjustments;
using payroll_system_backend_application.Adjustments.Queries.GetAllAdjustmentsWithOptions;

namespace payroll_system_backend_webapi.Controllers.Private
{
    [Route("api/private/adjustment")]
    [ApiController]
    [EndpointGroupName("private")]
    [Authorize]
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

        [HttpGet("get-all-adjustments-with-options")]
        public async Task<IActionResult> GetAllAdjustmentWithOptions([FromQuery] GetAllAdjustmentsWithOptionsRequest request)
        {
            var response =  await _mediator.Send(request);

            return Ok(response);
        }

        [HttpGet("get-all-adjustments")]
        public async Task<IActionResult> GetAllAdjustments()
        {
            var request = new GetAllAdjustmentsRequest();

            var response = await _mediator.Send(request);

            return Ok(response);
        }

        [HttpPost("edit-adjustment")]
        public async Task<IActionResult> EditAdjustment([FromBody] EditAdjustmentRequest request)
        {
            await _mediator.Send(request);

            return Ok();
        }

        [HttpPost("delete-adjustment")]
        public async Task<IActionResult> DeleteAdjustment([FromQuery] DeleteAdjustmentRequest request)
        {
            await _mediator.Send(request);

            return Ok();
        }
    }
}
