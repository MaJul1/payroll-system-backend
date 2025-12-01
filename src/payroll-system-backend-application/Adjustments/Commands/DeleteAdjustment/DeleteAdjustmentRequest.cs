using System;
using Mediator;

namespace payroll_system_backend_application.Adjustments.Commands.DeleteAdjustment;

public class DeleteAdjustmentRequest : IRequest
{
  public int Id {get; set;}
}
