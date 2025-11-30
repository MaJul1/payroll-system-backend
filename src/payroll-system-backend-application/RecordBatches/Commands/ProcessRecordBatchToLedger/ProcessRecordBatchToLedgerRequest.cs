using System;
using Mediator;

namespace payroll_system_backend_application.RecordBatches.Commands.ProcessRecordBatchToLedger;

public class ProcessRecordBatchToLedgerRequest : IRequest
{
  public int RecordBatchId {get; set;}
}
