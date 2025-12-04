using System;
using Microsoft.EntityFrameworkCore;
using payroll_system_backend_domain.Entities;

namespace payroll_system_backend_infrastructure.Persistance;

public class ApplicationDbContext : DbContext
{
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
  {
  }

  public DbSet<Record> Records { get; set; } = null!;
  public DbSet<Adjustment> Adjustments { get; set; } = null!;
  public DbSet<RecordAdjustments> RecordAdjustments { get; set; } = null!;
  public DbSet<Ledger> Ledgers { get; set; } = null!;
  public DbSet<ImmutableAdjustment> ImmutableAdjustments {get; set;} = null!;

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Record>()
      .HasMany(r => r.Adjustments)
      .WithMany(r => r.Records)
      .UsingEntity<RecordAdjustments>();

    modelBuilder.Entity<Record>()
      .Property(r => r.EmployeeId)
      .IsRequired()
      .HasMaxLength(100);
  }
}
