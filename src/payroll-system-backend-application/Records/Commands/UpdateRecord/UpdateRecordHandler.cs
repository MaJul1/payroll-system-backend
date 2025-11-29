using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records.Commands.UpdateRecord;

public class UpdateRecordHandler : IRequestHandler<UpdateRecordRequest>
{
  private IRepository<Record> _repository;

  public UpdateRecordHandler(IRepository<Record> repository)
  {
    _repository = repository;
  }

  public async ValueTask<Unit> Handle(UpdateRecordRequest request, CancellationToken cancellationToken)
  {
    var record = request.ToRecord();

    await _repository.UpdateAsync(record);

    return Unit.Value;
  }
}
