using System;
using payroll_system_backend_application.Records;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_infrastructure.Services;

public class RecordService : IRecordService
{
  public async Task DeleteRecordRangeAsync(IEnumerable<Record> records)
  {
    
  }
}
