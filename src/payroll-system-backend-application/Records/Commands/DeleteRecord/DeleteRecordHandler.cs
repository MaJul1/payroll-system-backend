using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_application.Records.Commands.DeleteRecord;

public class DeleteRecordHandler : IRequestHandler<DeleteRecordRequest>
{
  private readonly IRepository<Record> _repository;

  public DeleteRecordHandler(IRepository<Record> repository)
  {
    _repository = repository;
  }

  public async ValueTask<Unit> Handle(DeleteRecordRequest request, CancellationToken cancellationToken)
  {
    await _repository.DeleteAsync(request.RecordId);

    return Unit.Value;
  }
}
