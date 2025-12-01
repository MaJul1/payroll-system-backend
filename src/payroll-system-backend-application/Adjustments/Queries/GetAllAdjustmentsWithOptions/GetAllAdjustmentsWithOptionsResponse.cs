using System;

namespace payroll_system_backend_application.Adjustments.Queries.GetAllAdjustmentsWithOptions;

public class GetAllAdjustmentsWithOptionsResponse
{
  public int TotalPage {get; set;}
  public int PageNumber {get; set;}
  public IEnumerable<AdjustmentDTO> Adjustments {get; set;} = null!;
}
