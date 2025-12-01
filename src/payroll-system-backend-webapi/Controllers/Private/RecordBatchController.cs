using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.RecordBatches;
using payroll_system_backend_application.RecordBatches.Commands.DeleteRecordBatch;
using payroll_system_backend_application.RecordBatches.Commands.ProcessRecordBatchToLedger;
using payroll_system_backend_application.RecordBatches.Commands.UpdateRecordBatch;
using payroll_system_backend_application.RecordBatches.Queries.GetAllRecordBatch;
using payroll_system_backend_application.RecordBatches.Queries.GetRecordBatchById;

namespace payroll_system_backend_webapi.Controllers.Private
{
    [Route("api/private/record-batch")]
    [ApiController]
    [Authorize]
    [EndpointGroupName("private")]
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

    [HttpGet("get-all-record-batch")]
    public async Task<ActionResult<GetAllRecordBatchResponse>> GetAllRecordBatch([FromQuery] GetAllRecordBatchRequest request)
    {
      var response = await _mediator.Send(request);

      return Ok(response);
    }

    [HttpGet("get-record-batch-by-id")]
    public async Task<ActionResult<RecordBatchDTO>> GetRecordBatchById([FromQuery] GetRecordBatchByIdRequest request)
    {
      var response = await _mediator.Send(request);

      return Ok(response);
    }

    [HttpPost("process-record-batch-to-ledger")]
    public async Task<IActionResult> ProcessRecordBatchToLedger([FromBody] ProcessRecordBatchToLedgerRequest request)
    {
      await _mediator.Send(request);

      return Ok();
    }
  }
}
