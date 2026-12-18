using Microsoft.EntityFrameworkCore;
using PayregApi;
using PayregApi.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<OvertimeCalculator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => o.OperationFilter<PayregApi.UploadFileOperationFilter>());

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

// Apply migrations on startup -> creates the 3 tables and inserts the seed rows (Tests 1 and 2).
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();

// No controllers: minimal API endpoints only.

// Test 3: POST /timeattendance/upload?payrollNo=61   (multipart form, field "file")
// The file is read from the request (not an IFormFile parameter) so it behaves the same on .NET 7 and newer runtimes.
app.MapPost("/timeattendance/upload", async (HttpRequest request, int payrollNo, AppDbContext db) =>
{
    if (!request.HasFormContentType) return Results.BadRequest("Send multipart/form-data with a 'file' field.");
    var file = (await request.ReadFormAsync()).Files["file"];
    if (file is null || file.Length == 0) return Results.BadRequest("Missing or empty 'file'.");
    await using var s = file.OpenReadStream();
    try
    {
        var n = await Excel.UploadTimeAttendanceAsync(db, s, payrollNo);
        return Results.Ok(new { payrollNo, inserted = n });
    }
    catch (InvalidOperationException ex) { return Results.BadRequest(ex.Message); }
});

// Test 4: GET /export?payrollNo=61  -> one workbook, sheets PAYREG and OTR
app.MapGet("/export", async (int payrollNo, AppDbContext db) =>
{
    var bytes = await Excel.ExportAsync(db, payrollNo);
    return Results.File(bytes,
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"PAYREG_OTR_{payrollNo}.xlsx");
});

// Intermediate Test 1: GET /overtime/export?payrollNo=61 -> Excel 'OTREG' with
// EMPLOYEE ID #, LAST NAME, FIRST NAME, ATT DEDUCTION, OVERTIME (calculated from TimeAttendance + EmpMaster).
app.MapGet("/overtime/export", async (int payrollNo, OvertimeCalculator calc) =>
{
    var rows = await calc.CalculateAsync(payrollNo);
    return Results.File(Excel.ExportOvertime(rows),
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"OTREG_{payrollNo}.xlsx");
});

app.Run();
