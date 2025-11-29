using System;

namespace payroll_system_backend_application.Records.Query.GetRecordsByBatchId;

public class GetRecordsByBatchIdResponse
{
  public IEnumerable<RecordDTO> Records {get; set;} = null!;
  public int TotalPages { get; set; }
  public int CurrentPage {get; set;}
}
