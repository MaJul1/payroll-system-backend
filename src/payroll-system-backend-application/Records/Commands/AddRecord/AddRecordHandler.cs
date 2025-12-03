using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records.Commands.AddRecord;

public class AddRecordHandler : IRequestHandler<AddRecordRequest>
{
  private IRepository<Record> _recordRepository;

  public AddRecordHandler(IRepository<Record> recordRepository)
  {
    _recordRepository = recordRepository;
  }
  
  public async ValueTask<Unit> Handle(AddRecordRequest request, CancellationToken cancellationToken)
  {
    if (request.Attendance == null || request.Attendance.Length == 0)
    {
      throw new ArgumentException("Attendance data is required to add a record.");
    }
    
    var record = request.ToRecord();

    await _recordRepository.AddAsync(record);

    return Unit.Value;
  }
}
