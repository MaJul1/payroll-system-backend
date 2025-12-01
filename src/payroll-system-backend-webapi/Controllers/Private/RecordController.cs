using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.Records.Commands.CreateRecord;
using payroll_system_backend_application.Records.Commands.DeleteRecord;
using payroll_system_backend_application.Records.Commands.UpdateRecord;
using payroll_system_backend_application.Records.Query.GetRecordsByBatchId;

namespace payroll_system_backend_webapi.Controllers.Private
{
    [Route("api/private/record")]
    [ApiController]
    [Authorize]
    [EndpointGroupName("private")]
    public class RecordController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RecordController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get-records-by-batch-id")]
        public async Task<ActionResult<GetRecordsByBatchIdResponse>> GetRecordsByBatchId([FromQuery] GetRecordsByBatchIdRequest request)
        {
            var response = await _mediator.Send(request);

            return Ok(response);
        }

        [HttpPost("create-record")]
        public async Task<IActionResult> CreateRecord([FromBody] CreateRecordRequest request)
        {
            await _mediator.Send(request);

            return Ok();
        }

        [HttpPost("update-record")]
        public async Task<IActionResult> UpdateRecord([FromBody] UpdateRecordRequest request)
        {
            await _mediator.Send(request);

            return Ok();
        }

        [HttpPost("delete-record")]
        public async Task<IActionResult> DeleteRecord([FromBody] DeleteRecordRequest request)
        {
            await _mediator.Send(request);

            return Ok();
        }
    }
}
