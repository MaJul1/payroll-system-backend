using System;
using payroll_system_backend_application.Records.Commands.AddRecord;
using payroll_system_backend_application.Records.Commands.CreateRecord;
using payroll_system_backend_application.Records.Commands.UpdateRecord;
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
      Holiday = record.Holiday,
      HourlyRate = record.HourlyRate,
      AdjustmentsId = [.. record.Adjustments.Select(s => s.Id)]
    };
    
    return dto;
  }

  public static Record ToRecord(this CreateRecordRequest request)
  {
    Record record = new()
    {
      EmployeeId = request.EmployeeId,
      FullName = request.FullName,
      HoursGarnered = request.HoursGarnered,
      Late = request.Late,
      Overtime = request.Overtime,
      HourlyRate = request.HourlyRate,
    };
    
    return record;
  }

  public static Record ToRecord(this UpdateRecordRequest request)
  {
    Record record = new ()
    {
      Id = request.Id,
      EmployeeId = request.EmployeeId,
      FullName = request.FullName,
      HoursGarnered = request.HoursGarnered,
      Late = request.Late,
      Overtime = request.Overtime,
      HourlyRate = request.HourlyRate,
    };

    return record;
  }

  public static Record ToRecord(this AddRecordRequest request)
  {
    Record record = new ()
    {
      EmployeeId = request.EmployeeId,
      FullName = request.FullName,
      HoursGarnered = request.Attendance.Sum(a => a.HoursGarnered),
      Late = request.Attendance.Sum(a => a.Late),
      Overtime = request.Attendance.Sum(a => a.Overtime),
      HourlyRate = request.HourlyRate,
    };

    return record;
  }

}
