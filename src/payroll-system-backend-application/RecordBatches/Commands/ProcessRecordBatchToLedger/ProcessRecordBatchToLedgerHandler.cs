using System;
using Mediator;
using payroll_system_backend_application.Interfaces;
using payroll_system_backend_application.Ledgers;
using payroll_system_backend_domain.Entities;
using payroll_system_backend_domain.Enums;

namespace payroll_system_backend_application.RecordBatches.Commands.ProcessRecordBatchToLedger;

public class ProcessRecordBatchToLedgerHandler : IRequestHandler<ProcessRecordBatchToLedgerRequest>
{
  private readonly IRepository<RecordBatch> _recordBatchRepository;
  private readonly IRepository<Ledger> _ledgerRepository;
  private readonly ILedgerService _ledgerService;

  public ProcessRecordBatchToLedgerHandler
  (
    IRepository<RecordBatch> recordBatchRepository,
    IRepository<Ledger> ledgerRepository,
    ILedgerService ledgerService
    )
  {
    _recordBatchRepository = recordBatchRepository;
    _ledgerRepository = ledgerRepository;
    _ledgerService = ledgerService;
  }

  public async ValueTask<Unit> Handle(ProcessRecordBatchToLedgerRequest request, CancellationToken cancellationToken)
  {
    var recordBatch = await _recordBatchRepository.GetByIdAsync(request.RecordBatchId)
      ?? throw new ArgumentNullException($"Unable to find record batch with an ID of {request.RecordBatchId}");

    var records = recordBatch.Records;

    if (records.Count == 0)
    {
      throw new ArgumentNullException("Record batch contains no records to process.");
    }

    List<Ledger> processedLedgers = ProcessRecords(records, recordBatch);

    await _ledgerService.AddLedgersAsync(processedLedgers);

    return Unit.Value;
  }

  private List<Ledger> ProcessRecords(ICollection<Record> records, RecordBatch batch)
  {
    List<Ledger> ledgers = [];

    foreach (var record in records)
    {
      double basePay = CalculateBasePay(record);
      double overtimePay = CalculateOvertimePay(record);
      double lateDeduction = CalculateLateDeduction(record);
      double additions = CalculateAdditions(record, basePay);
      double deductions = CalculateDeductions(record, basePay);
      double totalDeduction = lateDeduction + deductions;
      double totalAddition = overtimePay + additions;
      double grossPay = basePay + totalAddition;
      double netPay = grossPay - totalDeduction;

      ledgers.Add(new Ledger
      {
        EmployeeId = record.EmployeeId,
        FullName = record.FullName,
        StartDate = batch.StartDate,
        EndDate = batch.EndDate,
        CreationDate = DateTime.UtcNow, // prefer UTC
        Additions = totalAddition,
        Deductions = totalDeduction,
        GrossPay = grossPay,
        NetPay = netPay,
        IsArchived = false
      });
    }

    return ledgers;
  }

  private double CalculateLateDeduction(Record record)
  {
    return record.Late * record.HourlyRate;
  }

  private double CalculateOvertimePay(Record record)
  {
    return record.Overtime * record.HourlyRate * 1.5;
  }

  private double CalculateAdditions(Record record, double basePay)
  {
    double totalFixed = record.Adjustments
        .Where(a => a.Type == AdjustmentType.ADDITIONS)
        .Sum(a => a.Amount);

    double totalPercentage = record.Adjustments
        .Where(a => a.Type == AdjustmentType.ADDITIONS)
        .Sum(a => a.PercentageByBasePay * basePay / 100);

    return totalFixed + totalPercentage;
  }

  private static double CalculateBasePay(Record record)
  {
    return record.HoursGarnered * record.HourlyRate;
  }

  private double CalculateDeductions(Record record, double basePay)
  {
    double totalFixed = record.Adjustments
        .Where(a => a.Type == AdjustmentType.DEDUCTIONS)
        .Sum(a => a.Amount);

    double totalPercentage = record.Adjustments
        .Where(a => a.Type == AdjustmentType.DEDUCTIONS)
        .Sum(a => a.PercentageByBasePay * basePay / 100);

    return totalFixed + totalPercentage;
  }
}
