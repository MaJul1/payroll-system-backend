using System;
using payroll_system_backend_application.RecordBatches.Commands.CreateRecordBatch;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches;

public static class RecordBatchMapper
{
  public static RecordBatch ToRecordBatch(this CreateRecordBatchRequest request)
  {
    RecordBatch recordBatch = new()
    {
      Name = request.Name,
      StartDate = request.StartDate,
      EndDate = request.EndDate
    };

    return recordBatch;
  } 
}
