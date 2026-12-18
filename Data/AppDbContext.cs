using Microsoft.EntityFrameworkCore;
using PayregApi.Entities;

namespace PayregApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PayReg> PayRegs => Set<PayReg>();
    public DbSet<OtReg> OtRegs => Set<OtReg>();
    public DbSet<TimeAttendance> TimeAttendances => Set<TimeAttendance>();
    public DbSet<EmpMaster> EmpMasters => Set<EmpMaster>();
    public DbSet<PayComponentRate> PayComponentRates => Set<PayComponentRate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Test 2: default seed data, inserted by the migration.
        modelBuilder.Entity<PayReg>().HasData(SeedData.PayRegs);
        modelBuilder.Entity<OtReg>().HasData(SeedData.OtRegs);

        // Intermediate level: employee pay rates and the premium-rate table behind the Calculator sheet.
        modelBuilder.Entity<EmpMaster>().HasIndex(x => x.EmployeeIdNo).IsUnique();
        modelBuilder.Entity<EmpMaster>().HasData(SeedEmpMaster.Rows);
        modelBuilder.Entity<PayComponentRate>().Property(x => x.Category).HasConversion<string>();
        modelBuilder.Entity<PayComponentRate>().Property(x => x.Unit).HasConversion<string>();
        modelBuilder.Entity<PayComponentRate>().HasIndex(x => x.SourceColumn).IsUnique();
        modelBuilder.Entity<PayComponentRate>().HasData(SeedPayComponentRates.Rows);

        // Export filters by 'Payroll #'.
        modelBuilder.Entity<PayReg>().HasIndex(x => x.PayrollNo);
        modelBuilder.Entity<OtReg>().HasIndex(x => x.PayrollNo);
        modelBuilder.Entity<TimeAttendance>().HasIndex(x => x.PayrollNo);
    }
}
