using System;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.RecordBatches.Queries.GetAllRecordBatch;

public class GetAllRecordBatchResponse
{
  // earliestYear: number;
  // oldestYear: number;
  // currentPage: number;
  // maximumPage: number;
  // record: RecordBatch[];

  public int EarliestYear { get; set; }
  public int OldestYear { get; set; }
  public int CurrentPage { get; set; }
  public int MaximumPage { get; set; }
  public IEnumerable<RecordBatchDTO> Record { get; set; } = null!;
}
