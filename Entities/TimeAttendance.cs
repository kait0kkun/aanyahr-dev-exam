using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayregApi.Entities;

[Table("TimeAttendance")]
public class TimeAttendance
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Column("PAYROLL #")]
    public int PayrollNo { get; set; }
    [Column("EMP ID#")]
    public string? EmpIdNo { get; set; }
    [Column("LAST NAME")]
    public string? LastName { get; set; }
    [Column("FIRST NAME")]
    public string? FirstName { get; set; }
    [Column("REG DAYS WRK")]
    public decimal? RegDaysWrk { get; set; }
    [Column("TARDY HRS")]
    public decimal? TardyHrs { get; set; }
    [Column("UNDERTIME HRS")]
    public decimal? UndertimeHrs { get; set; }
    [Column("ABSENT DAYS")]
    public decimal? AbsentDays { get; set; }
    [Column("LWOP DAYS")]
    public decimal? LwopDays { get; set; }
    [Column("VL DAYS")]
    public decimal? VlDays { get; set; }
    [Column("SL DAYS")]
    public decimal? SlDays { get; set; }
    [Column("OTHER LV DAYS")]
    public decimal? OtherLvDays { get; set; }
    [Column("NITE-DIFF 10%")]
    public decimal? NiteDiff10Pct { get; set; }
    [Column("REGULAR-OT")]
    public decimal? RegularOt { get; set; }
    [Column("REG-OT (NP HRS 10%)")]
    public decimal? RegOtNpHrs10Pct { get; set; }
    [Column("LEGAL HOL OT")]
    public decimal? LegalHolOt { get; set; }
    [Column("LEGAL HOL OT (NP HRS 10%)")]
    public decimal? LegalHolOtNpHrs10Pct { get; set; }
    [Column("LEGAL HOL OT > 8HRS")]
    public decimal? LegalHolOtGt8hrs { get; set; }
    [Column("LEGAL HOL OT >8 (NP HRS 10%)")]
    public decimal? LegalHolOtGt8NpHrs10Pct { get; set; }
    [Column("LEGAL HOL RD")]
    public decimal? LegalHolRd { get; set; }
    [Column("LEGAL HOL RD (NP HRS 10%)")]
    public decimal? LegalHolRdNpHrs10Pct { get; set; }
    [Column("LEGAL HOL RD >8HRS")]
    public decimal? LegalHolRdGt8hrs { get; set; }
    [Column("LEGAL HOL RD >8 (NP HRS 10%)")]
    public decimal? LegalHolRdGt8NpHrs10Pct { get; set; }
    [Column("SPECL HOL OT")]
    public decimal? SpeclHolOt { get; set; }
    [Column("SPECL HOL OT (NP HRS 10%)")]
    public decimal? SpeclHolOtNpHrs10Pct { get; set; }
    [Column("SPECL HOLIDAY OT >8")]
    public decimal? SpeclHolidayOtGt8 { get; set; }
    [Column("SPECL HOL OT >8 (NP HRS 10%)")]
    public decimal? SpeclHolOtGt8NpHrs10Pct { get; set; }
    [Column("SPECIAL HOLIDAY RD")]
    public decimal? SpecialHolidayRd { get; set; }
    [Column("SPECIAL HOL RD (NP HRS 10%)")]
    public decimal? SpecialHolRdNpHrs10Pct { get; set; }
    [Column("SPECL HOLIDAY ON RD > 8HRS")]
    public decimal? SpeclHolidayOnRdGt8hrs { get; set; }
    [Column("SPECL HOL RD > 8 (NP HRS 10%)")]
    public decimal? SpeclHolRdGt8NpHrs10Pct { get; set; }
    [Column("REST DAY OT")]
    public decimal? RestDayOt { get; set; }
    [Column("REST DAY OT (NP HRS 10%)")]
    public decimal? RestDayOtNpHrs10Pct { get; set; }
    [Column("REST DAY OT > 8HRS")]
    public decimal? RestDayOtGt8hrs { get; set; }
    [Column("REST DAY OT > 8 (NP HRS 10%)")]
    public decimal? RestDayOtGt8NpHrs10Pct { get; set; }
    [Column("DOUBLE HOLIDAY OT")]
    public decimal? DoubleHolidayOt { get; set; }
    [Column("DOUBLE HOLIDAY OT (NP HRS 10%)")]
    public decimal? DoubleHolidayOtNpHrs10Pct { get; set; }
    [Column("DOUBLE HOLIDAY OT > 8HRS")]
    public decimal? DoubleHolidayOtGt8hrs { get; set; }
    [Column("DOUBLE HOLIDAY OT > 8 (NP HRS 10%)")]
    public decimal? DoubleHolidayOtGt8NpHrs10Pct { get; set; }
    [Column("DOUBLE HOLIDAY RD")]
    public decimal? DoubleHolidayRd { get; set; }
    [Column("DOUBLE HOL RD (NP HRS 10%)")]
    public decimal? DoubleHolRdNpHrs10Pct { get; set; }
    [Column("DOUBLE HOL ON RD > 8HRS")]
    public decimal? DoubleHolOnRdGt8hrs { get; set; }
    [Column("DOUBLE HOL RD > 8 (NP HRS 10%)")]
    public decimal? DoubleHolRdGt8NpHrs10Pct { get; set; }
    [Column("Remarks")]
    public decimal? Remarks { get; set; }
}
