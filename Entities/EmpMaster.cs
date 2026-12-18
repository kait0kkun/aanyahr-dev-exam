using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayregApi.Entities;

/// <summary>Sheet EmpMaster. Needed to price time-attendance quantities.</summary>
[Table("EmpMaster")]
public class EmpMaster
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>Stored as text in EmpMaster but as a number in TimeAttendance - always compare as string.</summary>
    [Column("EMPLOYEE ID#")]
    public string EmployeeIdNo { get; set; } = default!;

    [Column("LAST NAME")] public string LastName { get; set; } = default!;
    [Column("FIRST NAME")] public string FirstName { get; set; } = default!;
    [Column("FILE STATUS")] public string? FileStatus { get; set; }
    [Column("TAX STATUS")] public string? TaxStatus { get; set; }

    /// <summary>
    /// Source header in EmpMaster is 'DAILY RATE', but the Calculator uses it as the MONTHLY salary
    /// (Calculator!D = 'Monthly Salary', then x12/261 to get the real daily rate). Named for what it holds.
    /// </summary>
    [Column("MONTHLY SALARY")]
    public decimal MonthlySalary { get; set; }
}
