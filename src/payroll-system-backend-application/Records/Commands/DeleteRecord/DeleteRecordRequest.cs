using System;
using Mediator;

namespace payroll_system_backend_application.Records.Commands.DeleteRecord;

public class DeleteRecordRequest : IRequest
{
  public int RecordId { get; set; }
}
