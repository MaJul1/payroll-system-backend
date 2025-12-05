using System.Diagnostics;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.Records;
using payroll_system_backend_application.Records.Commands.AddRecord;
using payroll_system_backend_application.Records.Commands.CreateRecord;
using payroll_system_backend_application.Records.Commands.DeleteRecord;
using payroll_system_backend_application.Records.Commands.ProcessRecords;
using payroll_system_backend_application.Records.Commands.UpdateRecord;
using payroll_system_backend_application.Records.Query.GetAllRecords;

namespace payroll_system_backend_webapi.Controllers.Private
{
    [Route("api/private/record")]
    [ApiController]
    [EndpointGroupName("private")]
    [Authorize]

    public class RecordController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RecordController(IMediator mediator)
        {
            _mediator = mediator;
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

        [HttpPost("add-record")]
        public async Task<IActionResult> AddRecord([FromBody] AddRecordRequest request)
        {
            await _mediator.Send(request);

            return Ok();
        }

        [HttpPost("process-records")]
        public async Task<IActionResult> ProcessRecords()
        {
            var request = new ProcessRecordsRequest();
            await _mediator.Send(request);

            return Ok();
        }

        [HttpGet("get-all-records")]
        public async Task<ActionResult<IEnumerable<RecordDTO>>> GetAllRecords([FromQuery] GetAllRecordsRequest request)
        {
            var response = await _mediator.Send(request);

            return Ok(response);
        }
    }
}
