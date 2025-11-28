using System;
using Mediator;

namespace payroll_system_backend_application.Ledgers.Commands;

public class ArchiveRecordRequest : IRequest
{
  public int LedgerId { get; set; }
}
