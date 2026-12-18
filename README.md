# PayregApi

.NET 7 / EF Core 7 / PostgreSQL solution for the Easy Level tests, based on `_XLS_POSTED_PAYREG_FORMULA v1.0`.

| Test | What | Where |
|------|------|-------|
| 1 | Code-first tables `PAYREG`, `OTREG`, `TimeAttendance` (+ `PAYROLL #`) | `Entities/`, `Migrations/` |
| 2 | Seed data (2 rows each from PAYREG and OTREG) | `Data/SeedData.cs` |
| 3 | Upload to `TimeAttendance` (ClosedXML + EFCore.BulkExtensions) | `POST /timeattendance/upload` |
| 4 | Export one workbook, sheets `PAYREG` and `OTR`, filtered by Payroll # | `GET /export` |

## Prerequisites

- .NET SDK 7 or newer. The project targets `net7.0` and has `RollForward=Major`, so a newer runtime also works.
- PostgreSQL 12+ running locally (or reachable from your machine).
- Optional: the EF CLI, `dotnet tool install --global dotnet-ef`.

## Setup

1. **Configure the connection string** in `appsettings.json`:

   ```json
   "ConnectionStrings": {
     "Default": "Host=localhost;Port=5432;Database=payreg;Username=postgres;Password=postgres"
   }
   ```

   The database is created automatically if the user has the `CREATEDB` privilege.

2. **Restore and build**

   ```bash
   dotnet restore
   dotnet build
   ```

3. **Create the tables and seed data.** The app runs `Database.Migrate()` on startup, so just run it (step 4). To apply the migration manually instead:

   ```bash
   dotnet ef database update
   ```

   Result: 3 tables (`PAYREG`, `OTREG`, `TimeAttendance`) plus `__EFMigrationsHistory`, with 2 seeded rows in `PAYREG` and 2 in `OTREG`.

4. **Run**

   ```bash
   dotnet run
   ```

   Open the URL shown in the console and go to `/swagger`.

## Using the endpoints

### Upload time attendance (Test 3)

```bash
curl -X POST "http://localhost:5000/timeattendance/upload?payrollNo=61" \
     -F "file=@TimeAttendance.xlsx"
```

- Send an .xlsx whose `TimeAttendance` sheet (or its first sheet) has the same Row 1 headers as the workbook.
- `payrollNo` is written to the `PAYROLL #` column of every uploaded row.
- Returns `{ "payrollNo": 61, "inserted": N }`.
- To build a test file, decrypt the original workbook (password `In1`) and save its `TimeAttendance` sheet by itself.

### Export (Test 4)

```bash
curl -o payreg_61.xlsx "http://localhost:5000/export?payrollNo=61"
```

Returns one workbook: sheet 1 `PAYREG` and sheet 2 `OTR`, each with only the rows where `Payroll #` = `payrollNo`.
The seed data is Payroll # 61, so `payrollNo=61` returns 2 rows on each sheet before any other data is added.

The port may differ. Check the `Now listening on:` line printed by `dotnet run`.

## Intermediate level: overtime calculation

`GET /overtime/export?payrollNo=61` returns a workbook with sheet `OTREG` and columns `EMPLOYEE ID #`, `LAST NAME`, `FIRST NAME`, `ATT DEDUCTION`, `OVERTIME`.
It is calculated from `TimeAttendance` (filtered by Payroll #) and the new `EmpMaster` and `PayComponentRate` tables, and it reproduces PAYREG columns M and N of the workbook.

How the workbook calculates it (PAYREG!M and PAYREG!N, fed by the Calculator sheet):

| Step | Rule |
|------|------|
| Rates | `daily = monthly x 12 / 261`, `hourly = daily / 8` |
| Each amount | `ROUND(basis x premium rate x quantity, 2)`, half away from zero |
| `ATT DEDUCTION` | `-(tardy + undertime + absent + LWOP amounts)`, negative |
| `OVERTIME` | sum of the 31 amount columns from NITE-DIFF 10% to the last column |

Code: `Data/OvertimeCalculator.cs`. Rates live in the `PayComponentRate` table (seeded from Calculator row 6), not in code.

Things in the workbook worth knowing:
- `EmpMaster` calls its salary column `DAILY RATE`, but the Calculator treats it as the monthly salary.
- Employee id is text in EmpMaster and a number in TimeAttendance, so the calculation compares them as strings.
- Tardy and undertime are hourly (divide by 8). Absent, LWOP and leave are daily (no divisor).
- Calculator `Z7` (1.375) is never used. `AX6` (185.9) looks like a typo for 1.859 and is copied as-is. No data uses that column.
- The `OTREG` sheet in the workbook is a separate upload and does not match the calculation for 19 employees, so it is not used.
- Duplicate TimeAttendance rows for one payroll produce duplicate output rows.

## Notes

- **Sample data:** employee names and bank account numbers in the seed data are fake. Employee IDs, salaries and pay amounts come from the exam workbook.
- **Duplicate header:** PAYREG has `MONTHLY SALARY RATE` twice in Row 1. PostgreSQL needs unique column names, so the second one is the column `MONTHLY SALARY RATE 2`. The export writes the original header back.
- **Primary key:** every table has an extra identity `Id` column.
- **Dates:** date columns are `DateOnly`, stored as `date`.
- **No controllers:** the endpoints are minimal APIs in `Program.cs`. The Excel logic is in `Excel.cs`.
- **Regenerating the migration:** if you change the entities, run `dotnet ef migrations add <Name>`.

## Layout

```
PayregApi/
├─ Program.cs            minimal API endpoints, migrate on startup
├─ Excel.cs              upload (bulk insert) and export (2-sheet workbook)
├─ Data/
│  ├─ AppDbContext.cs
│  └─ SeedData.cs
├─ Entities/             PayReg, OtReg, TimeAttendance
└─ Migrations/
```
