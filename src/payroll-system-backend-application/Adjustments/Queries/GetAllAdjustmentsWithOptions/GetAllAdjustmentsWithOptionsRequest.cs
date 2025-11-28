using System;
using Mediator;

namespace payroll_system_backend_application.Adjustments.Queries.GetAllAdjustmentsWithOptions;

public class GetAllAdjustmentsWithOptionsRequest : IRequest<GetAllAdjustmentsWithOptionsResponse>
{
  public int? PageNumber { get; set; }
  public string? Search {get; set;} = null!;

}
