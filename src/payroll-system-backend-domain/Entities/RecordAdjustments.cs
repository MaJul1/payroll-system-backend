using System;

namespace payroll_system_backend_domain.Entities;

public class RecordAdjustments
{
  public int RecordId {get; set;}
  public int AdjustmentId {get; set;}

  public Record Record {get; set;} = null!;
  public Adjustment Adjustment {get; set;} = null!;
}
