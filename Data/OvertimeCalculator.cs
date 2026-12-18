using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using PayregApi.Entities;

namespace PayregApi.Data;

public record OvertimeResult(string EmployeeIdNo, string LastName, string FirstName, decimal AttDeduction, decimal Overtime);

/// <summary>
/// C# / LINQ version of the workbook's PAYREG!M (ATT DEDUCTION) and PAYREG!N (OVERTIME).
///
/// Excel:  Calculator row = TimeAttendance row, priced from EmpMaster.
///   monthly  = EmpMaster salary                       (Calculator!D)
///   daily    = monthly x 12 / 261
///   hourly   = daily / 8
///   amount   = ROUND(base x PremiumRate x quantity, 2)       (each Calculator 'Amount' column)
///   PAYREG!M = -SUM(Calculator H, J, L, N)            tardy + undertime + absent + LWOP  (negative)
///   PAYREG!N =  SUM(Calculator V, X, Z ... CD)        31 'Amount' columns, NITE-DIFF 10% through the last one
/// </summary>
public class OvertimeCalculator
{
    private readonly AppDbContext _db;
    public OvertimeCalculator(AppDbContext db) => _db = db;

    // TimeAttendance header -> property (e.g. "REGULAR-OT" -> RegularOt)
    private static readonly Dictionary<string, PropertyInfo> Quantity = typeof(TimeAttendance).GetProperties()
        .Where(p => p.GetCustomAttribute<ColumnAttribute>() != null && (p.PropertyType == typeof(decimal?)))
        .ToDictionary(p => p.GetCustomAttribute<ColumnAttribute>()!.Name!, StringComparer.OrdinalIgnoreCase);

    // Excel ROUND = half away from zero (C# default is banker's rounding, which would be wrong).
    public static decimal Round2(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

    public async Task<List<OvertimeResult>> CalculateAsync(int payrollNo)
    {
        var rules = await _db.PayComponentRates.AsNoTracking().OrderBy(r => r.SortOrder).ToListAsync();

        // TimeAttendance LEFT JOIN EmpMaster. Employee id is text in one table and numeric in the other
        // (the workbook needs VLOOKUP + IFERROR(VALUE()) for that), here both sides are strings.
        var rows = await (
            from t in _db.TimeAttendances.AsNoTracking()
            where t.PayrollNo == payrollNo
            join e in _db.EmpMasters.AsNoTracking() on t.EmpIdNo equals e.EmployeeIdNo into emp
            from e in emp.DefaultIfEmpty()
            orderby t.Id
            select new { t, e }).ToListAsync();

        return rows.Select(x =>
        {
            var monthly = x.e?.MonthlySalary ?? 0m;          // unknown employee -> 0, same as IFERROR(...,0)
            var daily = monthly * 12m / 261m;
            var hourly = daily / 8m;

            // amount of one rule for this employee
            decimal Amount(PayComponentRate r)
            {
                var qty = (decimal?)Quantity[r.SourceColumn].GetValue(x.t) ?? 0m;
                if (qty == 0m) return 0m;                      // IF(OR(x="",x=0),0, ...)
                var basis = r.Unit == RateUnit.Hourly ? hourly : daily;
                return Round2(basis * r.PremiumRate * qty);
            }

            var attDeduction = -rules.Where(r => r.Category == PayCategory.Deduction).Sum(Amount);   // x -1
            var overtime     =  rules.Where(r => r.Category == PayCategory.Overtime).Sum(Amount);    // Total OvertimeAmount

            return new OvertimeResult(
                x.t.EmpIdNo ?? "",
                x.e?.LastName ?? x.t.LastName ?? "",
                x.e?.FirstName ?? x.t.FirstName ?? "",
                attDeduction, overtime);
        }).ToList();
    }
}
