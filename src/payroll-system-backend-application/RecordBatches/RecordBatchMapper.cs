using System;
using payroll_system_backend_application.RecordBatches.Commands.DeleteRecordBatch;
using payroll_system_backend_application.RecordBatches.Commands.UpdateRecordBatch;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_application.RecordBatches;

public static class RecordBatchMapper
{
  public static RecordBatch ToRecordBatch(this CreateRecordBatchRequest request)
  {
    RecordBatch recordBatch = new()
    {
      Name = request.Name,
      StartDate = DateOnly.FromDateTime(request.StartDate),
      EndDate = DateOnly.FromDateTime(request.EndDate),
      DateCreated = DateOnly.FromDateTime(DateTime.UtcNow),
      Status = RecordBatchStatusType.PROCESSING
    };

    return recordBatch;
  } 

  public static RecordBatch ToRecordBatch(this UpdateRecordBatchRequest request)
  {
    RecordBatch recordBatch = new()
    {
      Id = request.Id,
      Name = request.Name,
      StartDate = request.StartDate,
      EndDate = request.EndDate,
      Status = request.Status
    };

    return recordBatch;
  }

  public static RecordBatchDTO ToRecordBatchDTO(this RecordBatch recordBatch)
  {
    RecordBatchDTO recordBatchDTO = new()
    {
      Id = recordBatch.Id,
      Name = recordBatch.Name,
      StartDate = recordBatch.StartDate,
      EndDate = recordBatch.EndDate,
      DateCreated = recordBatch.DateCreated,
      Status = recordBatch.Status,
      RecordCount = recordBatch.Records.Count
    };

    return recordBatchDTO;
  }
}
