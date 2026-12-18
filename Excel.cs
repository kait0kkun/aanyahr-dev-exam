using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using ClosedXML.Excel;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using PayregApi.Data;
using PayregApi.Entities;

namespace PayregApi;

public static class Excel
{
    private record Col(PropertyInfo Prop, string Header);

    // The PAYREG sheet has 'MONTHLY SALARY RATE' twice; PostgreSQL needs unique names, so the table
    // column is 'MONTHLY SALARY RATE 2'. The export puts the original header back.
    private static string SheetHeader(string col) => col == "MONTHLY SALARY RATE 2" ? "MONTHLY SALARY RATE" : col;

    private static List<Col> Columns<T>() => typeof(T).GetProperties()
        .Select(p => new { p, a = p.GetCustomAttribute<ColumnAttribute>() })
        .Where(x => x.a?.Name != null)
        .Select(x => new Col(x.p, x.a!.Name!))
        .ToList();

    // ---- Test 3: upload to TimeAttendance (read with ClosedXML/OpenXML, insert with BulkExtensions) ----
    public static async Task<int> UploadTimeAttendanceAsync(AppDbContext db, Stream xlsx, int payrollNo)
    {
        using var wb = new XLWorkbook(xlsx);
        var ws = wb.Worksheets.FirstOrDefault(w => w.Name.Equals("TimeAttendance", StringComparison.OrdinalIgnoreCase))
                 ?? wb.Worksheet(1);

        var cols = Columns<TimeAttendance>().ToDictionary(c => c.Header.Trim().ToUpperInvariant());
        var headerRow = ws.Row(1);
        var lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;
        var map = new Dictionary<int, Col>();
        for (var c = 1; c <= lastCol; c++)
        {
            var h = headerRow.Cell(c).GetString().Trim().ToUpperInvariant();
            if (h != "PAYROLL #" && cols.TryGetValue(h, out var col)) map[c] = col;
        }
        if (!map.Values.Any(m => m.Header == "EMP ID#"))
            throw new InvalidOperationException("Header 'EMP ID#' not found in row 1.");

        var list = new List<TimeAttendance>();
        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;
        for (var r = 2; r <= lastRow; r++)
        {
            var row = ws.Row(r);
            if (row.IsEmpty()) continue;
            var e = new TimeAttendance { PayrollNo = payrollNo };
            foreach (var (c, col) in map)
            {
                var cell = row.Cell(c);
                if (cell.IsEmpty()) continue;
                var type = Nullable.GetUnderlyingType(col.Prop.PropertyType) ?? col.Prop.PropertyType;
                object? v = type == typeof(string) ? cell.GetString().Trim()
                          : type == typeof(decimal) ? cell.GetValue<decimal>()
                          : type == typeof(int) ? cell.GetValue<int>()
                          : null;
                col.Prop.SetValue(e, v);
            }
            list.Add(e);
        }

        await db.BulkInsertAsync(list);
        return list.Count;
    }

    // ---- Test 4: 1 workbook, 2 sheets (PAYREG, OTR) filtered by Payroll # ----
    public static async Task<byte[]> ExportAsync(AppDbContext db, int payrollNo)
    {
        var pay = await db.PayRegs.AsNoTracking().Where(x => x.PayrollNo == payrollNo).OrderBy(x => x.Id).ToListAsync();
        var ot = await db.OtRegs.AsNoTracking().Where(x => x.PayrollNo == payrollNo).OrderBy(x => x.Id).ToListAsync();

        using var wb = new XLWorkbook();
        Fill(wb.Worksheets.Add("PAYREG"), pay);
        Fill(wb.Worksheets.Add("OTR"), ot);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    // ---- Intermediate Test 1: calculated ATT DEDUCTION and OVERTIME per employee -> workbook with sheet OTREG ----
    public static byte[] ExportOvertime(IEnumerable<OvertimeResult> rows)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("OTREG");
        string[] headers = { "EMPLOYEE ID #", "LAST NAME", "FIRST NAME", "ATT DEDUCTION", "OVERTIME" };
        for (var c = 0; c < headers.Length; c++)
        {
            ws.Cell(1, c + 1).Value = headers[c];
            ws.Cell(1, c + 1).Style.Font.Bold = true;
        }
        var r = 2;
        foreach (var x in rows)
        {
            ws.Cell(r, 1).Value = x.EmployeeIdNo;
            ws.Cell(r, 2).Value = x.LastName;
            ws.Cell(r, 3).Value = x.FirstName;
            ws.Cell(r, 4).Value = x.AttDeduction;
            ws.Cell(r, 5).Value = x.Overtime;
            r++;
        }
        ws.Range(2, 4, Math.Max(r - 1, 2), 5).Style.NumberFormat.Format = "#,##0.00";
        ws.SheetView.FreezeRows(1);
        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private static void Fill<T>(IXLWorksheet ws, List<T> rows)
    {
        var cols = Columns<T>();
        for (var c = 0; c < cols.Count; c++)
        {
            var h = ws.Cell(1, c + 1);
            h.Value = SheetHeader(cols[c].Header);
            h.Style.Font.Bold = true;
        }
        for (var r = 0; r < rows.Count; r++)
            for (var c = 0; c < cols.Count; c++)
            {
                var v = cols[c].Prop.GetValue(rows[r]);
                var cell = ws.Cell(r + 2, c + 1);
                switch (v)
                {
                    case null: break;
                    case DateOnly d: cell.Value = d.ToDateTime(TimeOnly.MinValue); cell.Style.DateFormat.Format = "yyyy-mm-dd"; break;
                    case decimal m: cell.Value = m; break;
                    case int i: cell.Value = i; break;
                    default: cell.Value = v.ToString(); break;
                }
            }
        ws.SheetView.FreezeRows(1);
        ws.Columns().AdjustToContents();
    }
}
