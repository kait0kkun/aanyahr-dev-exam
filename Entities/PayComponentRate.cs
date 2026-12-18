using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayregApi.Entities;

public enum PayCategory { Regular, Deduction, Leave, Overtime }

/// <summary>Hourly = monthly x 12 / 261 / 8.  Daily = monthly x 12 / 261 (no /8).</summary>
public enum RateUnit { Hourly, Daily }

/// <summary>
/// Replaces the hard-coded 'Premium Rate' row (row 6) and the per-column formulas of the Calculator sheet.
/// One row per TimeAttendance quantity column.
/// </summary>
[Table("PayComponentRate")]
public class PayComponentRate
{
    [Key]
    public long Id { get; set; }
    public int SortOrder { get; set; }

    /// <summary>Exact TimeAttendance header, e.g. 'REGULAR-OT'. Matched to the [Column] name of TimeAttendance.</summary>
    [Required] public string SourceColumn { get; set; } = default!;

    public PayCategory Category { get; set; }
    public RateUnit Unit { get; set; }
    public decimal PremiumRate { get; set; }
}
