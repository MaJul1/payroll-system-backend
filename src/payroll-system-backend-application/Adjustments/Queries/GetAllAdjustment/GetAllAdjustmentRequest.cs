using System;
using Mediator;

namespace payroll_system_backend_application.Adjustments.Queries.GetAllAdjustment;

public class GetAllAdjustmentRequest : IRequest<GetAllAdjustmentResponse>
{
  public int? PageNumber { get; set; }
  public string? Search {get; set;} = null!;

}
