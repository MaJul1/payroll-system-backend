using System;

namespace payroll_system_backend_application.Adjustments.Queries.GetAllAdjustments;

public class GetAllAdjustmentsResponse
{
  public IEnumerable<AdjustmentDTO> Adjustments { get; set; } = null!;
}
