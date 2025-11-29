using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.RecordBatches.Commands.DeleteRecordBatch;
using payroll_system_backend_application.RecordBatches.Commands.UpdateRecordBatch;

namespace payroll_system_backend_webapi.Controllers
{
    [Route("api/private/record-batch")]
    [ApiController]
    public class RecordBatchController : ControllerBase
  {
    private readonly IMediator _mediator;
    
    public RecordBatchController(IMediator mediator)
    {
      _mediator = mediator;
    }

    [HttpPost("create-record-batch")]
    public async Task<IActionResult> CreateRecordBatch([FromBody] CreateRecordBatchRequest request)
    {
      await _mediator.Send(request);

      return Ok();
    }

    [HttpPost("update-record-batch")]
    public async Task<IActionResult> UpdateRecordBatch([FromBody] UpdateRecordBatchRequest request)
    {
      await _mediator.Send(request);

      return Ok();
    }

    [HttpPost("delete-record-batch")]
    public async Task<IActionResult> DeleteRecordBatch([FromBody] DeleteRecordBatchRequest request)
    {
      await _mediator.Send(request);

      return Ok();
    }
  }
}
