using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using payroll_system_backend_application.RecordBatches.Commands.CreateRecordBatch;

namespace payroll_system_backend_webapi.Controllers
{
    [Route("api/private/record-batch")]
    [ApiController]
    public class CreateRecordBatchController : ControllerBase
  {
    private readonly IMediator _mediator;
    
    public CreateRecordBatchController(IMediator mediator)
    {
      _mediator = mediator;
    }

    [HttpPost("create-record-batch")]
    public async Task<IActionResult> CreateRecordBatch([FromBody] CreateRecordBatchRequest request)
    {
      await _mediator.Send(request);

      return Ok();
    }
  }
}
