using System;
using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_domain.Entities;

public class RecordBatch
{
  public int Id { get; set; }
  public string Name { get; set; } = null!;
  public DateTime StartDate { get; set; }
  public DateTime EndDate { get; set; }
  public DateTime DateCreated {get; set;}
  public RecordBatchStatusType Status {get; set;}

  public ICollection<Record> Records { get; set; } = null!;
}
