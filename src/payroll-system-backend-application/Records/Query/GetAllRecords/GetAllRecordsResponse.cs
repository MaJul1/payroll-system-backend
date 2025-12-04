using System;

namespace payroll_system_backend_application.Records.Query.GetAllRecords;

public class GetAllRecordsResponse
{
  public IEnumerable<RecordDTO> Records { get; set; } = null!;
  public int TotalPages { get; set; }
  public int CurrentPage { get; set; }
}
