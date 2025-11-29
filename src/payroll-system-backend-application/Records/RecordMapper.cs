using System;
using payroll_system_backend_application.Records.Query;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records;

public static class RecordMapper
{
  public static RecordDTO ToRecordDTO(this Record record)
  {
    RecordDTO dto = new()
    {
      Id = record.Id,
      EmployeeId = record.EmployeeId,
      FullName = record.FullName,
      HoursGarnered = record.HoursGarnered,
      Late = record.Late,
      Overtime = record.Overtime,
      HourlyRate = record.HourlyRate
    };
    
    return dto;
  }

}
