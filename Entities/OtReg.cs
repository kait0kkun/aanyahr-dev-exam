using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayregApi.Entities;

[Table("OTREG")]
public class OtReg
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Column("PAYROLL #")]
    public int PayrollNo { get; set; }
    [Column("PAY DATE")]
    public DateOnly PayDate { get; set; }
    [Column("PAY CODE")]
    public string? PayCode { get; set; }
    [Column("EMPLOYEE ID#")]
    public string? EmployeeIdNo { get; set; }
    [Column("LAST NAME")]
    public string? LastName { get; set; }
    [Column("FIRST NAME")]
    public string? FirstName { get; set; }
    [Column("FILE STATUS")]
    public string? FileStatus { get; set; }
    [Column("OT CODE")]
    public string? OtCode { get; set; }
    [Column("DATE")]
    public DateOnly Date { get; set; }
    [Column("COST CENTER")]
    public decimal CostCenter { get; set; }
    [Column("OT RATE")]
    public decimal OtRate { get; set; }
    [Column("OT HOURS")]
    public decimal OtHours { get; set; }
    [Column("OT MINUTES")]
    public decimal? OtMinutes { get; set; }
    [Column("OT AMOUNT")]
    public decimal OtAmount { get; set; }
    [Column("OT NP HOURS")]
    public decimal OtNpHours { get; set; }
    [Column("OT NP MINUTES")]
    public decimal? OtNpMinutes { get; set; }
    [Column("OT NP AMOUNT")]
    public decimal OtNpAmount { get; set; }
    [Column("OT NP2 HOURS")]
    public decimal OtNp2Hours { get; set; }
    [Column("OT NP2 MINUTES")]
    public decimal? OtNp2Minutes { get; set; }
    [Column("OT NP2 AMOUNT")]
    public decimal OtNp2Amount { get; set; }
    [Column("OT AND NP AMOUNT")]
    public decimal OtAndNpAmount { get; set; }
    [Column("RECUR START")]
    public DateOnly? RecurStart { get; set; }
    [Column("RECUR END")]
    public DateOnly? RecurEnd { get; set; }
    [Column("FREQ")]
    public string? Freq { get; set; }
    [Column("REMARKS")]
    public string? Remarks { get; set; }
    [Column("SYSTEM OT HOURS")]
    public decimal SystemOtHours { get; set; }
    [Column("SYSTEM OT TIME")]
    public string? SystemOtTime { get; set; }
    [Column("SYSTEM NP HOURS")]
    public decimal SystemNpHours { get; set; }
    [Column("SYSTEM NP TIME")]
    public string? SystemNpTime { get; set; }
    [Column("FROM")]
    public DateOnly From { get; set; }
    [Column("TO")]
    public DateOnly To { get; set; }
    [Column("JE COST CENTER")]
    public decimal JeCostCenter { get; set; }
}
