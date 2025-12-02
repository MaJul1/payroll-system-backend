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
  private readonly ILedgerService _ledgerService;

  public ProcessRecordBatchToLedgerHandler
  (
    IRepository<RecordBatch> recordBatchRepository,
    ILedgerService ledgerService
    )
  {
    _recordBatchRepository = recordBatchRepository;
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

    recordBatch.Status = RecordBatchStatusType.ADDED;

    await _recordBatchRepository.UpdateAsync(recordBatch);

    return Unit.Value;
  }

  private List<Ledger> ProcessRecords(ICollection<Record> records, RecordBatch batch)
  {
    List<Ledger> ledgers = [];

    foreach (var record in records)
    {
      List<ImmutableAdjustment> immutableAdjustments = [];

      double basePay = CalculateBasePay(record);
      double overtimePay = CalculateOvertimePay(record);
      double holidayPay = CalculateHolidayPay(record);
      double lateDeduction = CalculateLateDeduction(record);
      double additions = CalculateAdditions(record, basePay);
      double deductions = CalculateDeductions(record, basePay);
      double totalDeduction = lateDeduction + deductions;
      double totalAddition = overtimePay + holidayPay + additions;
      double grossPay = basePay + totalAddition;
      double netPay = grossPay - totalDeduction;

      foreach(var adjustment in record.Adjustments)
      {
        double amount = CalculateIndividualAdjustment(adjustment, basePay);
        immutableAdjustments.Add(
          new ImmutableAdjustment()
          {
            Name = adjustment.Name,
            Amount = amount,
            AdjustmentType = adjustment.Type
          }
        );
      }

      immutableAdjustments.Add(new ImmutableAdjustment()
      {
        Name = "Overtime Pay",
        Amount = overtimePay,
        AdjustmentType = AdjustmentType.ADDITIONS
      });

      immutableAdjustments.Add(new ImmutableAdjustment()
      {
        Name = "Late Deduction",
        Amount = lateDeduction,
        AdjustmentType = AdjustmentType.DEDUCTIONS
      });

      immutableAdjustments.Add(new ImmutableAdjustment()
      {
        Name = "Holiday Pay",
        Amount = holidayPay,
        AdjustmentType = AdjustmentType.ADDITIONS
      });


      ledgers.Add(new Ledger
      {
        EmployeeId = record.EmployeeId,
        FullName = record.FullName,
        StartDate = batch.StartDate,
        EndDate = batch.EndDate,
        CreationDate = DateTime.UtcNow,
        BasePay = basePay,
        GrossPay = grossPay,
        NetPay = netPay,
        IsArchived = false,
        ImmutableAdjustments = immutableAdjustments
      });
    }

    return ledgers;
  }

  private double CalculateHolidayPay(Record record)
  {
    return record.Holiday * record.HourlyRate;
  }

  private static double CalculateIndividualAdjustment(Adjustment adjustment, double basePay)
  {
    double totalPercentage = adjustment.PercentageByBasePay * basePay / 100;

    return totalPercentage + adjustment.Amount;
  }

  private static double CalculateLateDeduction(Record record)
  {
    return record.Late * record.HourlyRate;
  }

  private static double CalculateOvertimePay(Record record)
  {
    return record.Overtime * record.HourlyRate * 1.5;
  }

  private static double CalculateAdditions(Record record, double basePay)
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

  private static double CalculateDeductions(Record record, double basePay)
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
