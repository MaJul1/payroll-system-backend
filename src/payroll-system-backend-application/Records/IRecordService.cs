using System;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records;

public interface IRecordService
{
  public Task DeleteRecordRangeAsync(IEnumerable<Record> records);
}
