using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PayregApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmpMaster",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EMPLOYEEID = table.Column<string>(name: "EMPLOYEE ID#", type: "text", nullable: false),
                    LASTNAME = table.Column<string>(name: "LAST NAME", type: "text", nullable: false),
                    FIRSTNAME = table.Column<string>(name: "FIRST NAME", type: "text", nullable: false),
                    FILESTATUS = table.Column<string>(name: "FILE STATUS", type: "text", nullable: true),
                    TAXSTATUS = table.Column<string>(name: "TAX STATUS", type: "text", nullable: true),
                    MONTHLYSALARY = table.Column<decimal>(name: "MONTHLY SALARY", type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmpMaster", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OTREG",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PAYROLL = table.Column<int>(name: "PAYROLL #", type: "integer", nullable: false),
                    PAYDATE = table.Column<DateOnly>(name: "PAY DATE", type: "date", nullable: false),
                    PAYCODE = table.Column<string>(name: "PAY CODE", type: "text", nullable: true),
                    EMPLOYEEID = table.Column<string>(name: "EMPLOYEE ID#", type: "text", nullable: true),
                    LASTNAME = table.Column<string>(name: "LAST NAME", type: "text", nullable: true),
                    FIRSTNAME = table.Column<string>(name: "FIRST NAME", type: "text", nullable: true),
                    FILESTATUS = table.Column<string>(name: "FILE STATUS", type: "text", nullable: true),
                    OTCODE = table.Column<string>(name: "OT CODE", type: "text", nullable: true),
                    DATE = table.Column<DateOnly>(type: "date", nullable: false),
                    COSTCENTER = table.Column<decimal>(name: "COST CENTER", type: "numeric", nullable: false),
                    OTRATE = table.Column<decimal>(name: "OT RATE", type: "numeric", nullable: false),
                    OTHOURS = table.Column<decimal>(name: "OT HOURS", type: "numeric", nullable: false),
                    OTMINUTES = table.Column<decimal>(name: "OT MINUTES", type: "numeric", nullable: true),
                    OTAMOUNT = table.Column<decimal>(name: "OT AMOUNT", type: "numeric", nullable: false),
                    OTNPHOURS = table.Column<decimal>(name: "OT NP HOURS", type: "numeric", nullable: false),
                    OTNPMINUTES = table.Column<decimal>(name: "OT NP MINUTES", type: "numeric", nullable: true),
                    OTNPAMOUNT = table.Column<decimal>(name: "OT NP AMOUNT", type: "numeric", nullable: false),
                    OTNP2HOURS = table.Column<decimal>(name: "OT NP2 HOURS", type: "numeric", nullable: false),
                    OTNP2MINUTES = table.Column<decimal>(name: "OT NP2 MINUTES", type: "numeric", nullable: true),
                    OTNP2AMOUNT = table.Column<decimal>(name: "OT NP2 AMOUNT", type: "numeric", nullable: false),
                    OTANDNPAMOUNT = table.Column<decimal>(name: "OT AND NP AMOUNT", type: "numeric", nullable: false),
                    RECURSTART = table.Column<DateOnly>(name: "RECUR START", type: "date", nullable: true),
                    RECUREND = table.Column<DateOnly>(name: "RECUR END", type: "date", nullable: true),
                    FREQ = table.Column<string>(type: "text", nullable: true),
                    REMARKS = table.Column<string>(type: "text", nullable: true),
                    SYSTEMOTHOURS = table.Column<decimal>(name: "SYSTEM OT HOURS", type: "numeric", nullable: false),
                    SYSTEMOTTIME = table.Column<string>(name: "SYSTEM OT TIME", type: "text", nullable: true),
                    SYSTEMNPHOURS = table.Column<decimal>(name: "SYSTEM NP HOURS", type: "numeric", nullable: false),
                    SYSTEMNPTIME = table.Column<string>(name: "SYSTEM NP TIME", type: "text", nullable: true),
                    FROM = table.Column<DateOnly>(type: "date", nullable: false),
                    TO = table.Column<DateOnly>(type: "date", nullable: false),
                    JECOSTCENTER = table.Column<decimal>(name: "JE COST CENTER", type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OTREG", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PayComponentRate",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    SourceColumn = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    Unit = table.Column<string>(type: "text", nullable: false),
                    PremiumRate = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayComponentRate", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PAYREG",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PAYROLL = table.Column<int>(name: "PAYROLL #", type: "integer", nullable: false),
                    PAYDATE = table.Column<DateOnly>(name: "PAY DATE", type: "date", nullable: false),
                    PAYCODE = table.Column<string>(name: "PAY CODE", type: "text", nullable: true),
                    EMPLOYEEID = table.Column<string>(name: "EMPLOYEE ID#", type: "text", nullable: true),
                    LASTNAME = table.Column<string>(name: "LAST NAME", type: "text", nullable: true),
                    FIRSTNAME = table.Column<string>(name: "FIRST NAME", type: "text", nullable: true),
                    FILESTATUS = table.Column<string>(name: "FILE STATUS", type: "text", nullable: true),
                    TAXSTATUS = table.Column<string>(name: "TAX STATUS", type: "text", nullable: true),
                    MONTHLYSALARYRATE = table.Column<decimal>(name: "MONTHLY SALARY RATE", type: "numeric", nullable: false),
                    BASICSALARY = table.Column<decimal>(name: "BASIC SALARY", type: "numeric", nullable: false),
                    DAILYRATE = table.Column<decimal>(name: "DAILY RATE", type: "numeric", nullable: false),
                    SALARYRATETYPE = table.Column<string>(name: "SALARY RATE TYPE", type: "text", nullable: true),
                    ATTDEDUCTION = table.Column<decimal>(name: "ATT DEDUCTION", type: "numeric", nullable: false),
                    OVERTIME = table.Column<decimal>(type: "numeric", nullable: false),
                    OTHERTXINCOME = table.Column<decimal>(name: "OTHER TX INCOME", type: "numeric", nullable: false),
                    ADJUSTMENTS = table.Column<decimal>(type: "numeric", nullable: false),
                    GROSSINCOME = table.Column<decimal>(name: "GROSS INCOME", type: "numeric", nullable: false),
                    EMPLOYEESSS = table.Column<decimal>(name: "EMPLOYEE SSS", type: "numeric", nullable: false),
                    EMPLOYEEMCR = table.Column<decimal>(name: "EMPLOYEE MCR", type: "numeric", nullable: false),
                    EMPLOYEEPAGIBIG = table.Column<decimal>(name: "EMPLOYEE PAG-IBIG", type: "numeric", nullable: false),
                    TAXABLEINCOME = table.Column<decimal>(name: "TAXABLE INCOME", type: "numeric", nullable: true),
                    WITHOLDINGTAX = table.Column<decimal>(name: "WITHOLDING TAX", type: "numeric", nullable: false),
                    NETSALARYAFTERTAX = table.Column<decimal>(name: "NET SALARY AFTER TAX", type: "numeric", nullable: false),
                    OTHERNTXINCOME = table.Column<decimal>(name: "OTHER NTX INCOME", type: "numeric", nullable: false),
                    LOANPAYMENTS = table.Column<decimal>(name: "LOAN PAYMENTS", type: "numeric", nullable: false),
                    DEDUCTIONS = table.Column<decimal>(type: "numeric", nullable: false),
                    NETSALARY = table.Column<decimal>(name: "NET SALARY", type: "numeric", nullable: false),
                    EMPLOYERSSS = table.Column<decimal>(name: "EMPLOYER SSS", type: "numeric", nullable: false),
                    EMPLOYERMCR = table.Column<decimal>(name: "EMPLOYER MCR", type: "numeric", nullable: false),
                    EMPLOYEREC = table.Column<decimal>(name: "EMPLOYER EC", type: "numeric", nullable: false),
                    EMPLOYERPAGIBIG = table.Column<decimal>(name: "EMPLOYER PAG-IBIG", type: "numeric", nullable: false),
                    PAYROLLCOST = table.Column<decimal>(name: "PAYROLL COST", type: "numeric", nullable: false),
                    PREVIOUSYTDGROSS = table.Column<decimal>(name: "PREVIOUS YTD GROSS", type: "numeric", nullable: false),
                    PREVIOUSYTDWITHOLDING = table.Column<decimal>(name: "PREVIOUS YTD WITHOLDING", type: "numeric", nullable: false),
                    PREVIOUSYTDSSS = table.Column<decimal>(name: "PREVIOUS YTD SSS", type: "numeric", nullable: false),
                    PREVIOUSYTDMCR = table.Column<decimal>(name: "PREVIOUS YTD MCR", type: "numeric", nullable: false),
                    PREVIOUSYTDPAGIBIG = table.Column<decimal>(name: "PREVIOUS YTD PAG-IBIG", type: "numeric", nullable: false),
                    PREVIOUSYTDBON13THNT = table.Column<decimal>(name: "PREVIOUS YTD BON/13TH NT", type: "numeric", nullable: false),
                    PREVIOUSYTDBON13THTX = table.Column<decimal>(name: "PREVIOUS YTD BON/13TH TX", type: "numeric", nullable: false),
                    PAYMENTTYPE = table.Column<string>(name: "PAYMENT TYPE", type: "text", nullable: true),
                    BANKACCT = table.Column<string>(name: "BANK ACCT#", type: "text", nullable: true),
                    BANKNAME = table.Column<string>(name: "BANK NAME", type: "text", nullable: true),
                    COMMENTFIELD = table.Column<string>(name: "COMMENT FIELD", type: "text", nullable: true),
                    ERRORFIELD = table.Column<string>(name: "ERROR FIELD", type: "text", nullable: true),
                    DATEEMPLOYED = table.Column<DateOnly>(name: "DATE EMPLOYED", type: "date", nullable: false),
                    DATETERMINATED = table.Column<DateOnly>(name: "DATE TERMINATED", type: "date", nullable: true),
                    COSTCENTER = table.Column<decimal>(name: "COST CENTER", type: "numeric", nullable: false),
                    CURRENCY = table.Column<string>(type: "text", nullable: true),
                    EXCHANGERATE = table.Column<decimal>(name: "EXCHANGE RATE", type: "numeric", nullable: false),
                    TAXTABLE = table.Column<string>(name: "TAX TABLE", type: "text", nullable: true),
                    PAYMENTFREQ = table.Column<string>(name: "PAYMENT FREQ", type: "text", nullable: true),
                    MTDGROSS = table.Column<decimal>(name: "MTD GROSS", type: "numeric", nullable: false),
                    MTDBASIC = table.Column<decimal>(name: "MTD BASIC", type: "numeric", nullable: false),
                    MTDSSSEMPLOYEE = table.Column<decimal>(name: "MTD SSS EMPLOYEE", type: "numeric", nullable: false),
                    MTDMCREMPLOYEE = table.Column<decimal>(name: "MTD MCR EMPLOYEE", type: "numeric", nullable: false),
                    MTDPAGIBIGEMPLOYEE = table.Column<decimal>(name: "MTD PAG-IBIG EMPLOYEE", type: "numeric", nullable: false),
                    MTDSSSEMPLOYER = table.Column<decimal>(name: "MTD SSS EMPLOYER", type: "numeric", nullable: false),
                    MTDMCREMPLOYER = table.Column<decimal>(name: "MTD MCR EMPLOYER", type: "numeric", nullable: false),
                    MTDECEMPLOYER = table.Column<decimal>(name: "MTD EC EMPLOYER", type: "numeric", nullable: false),
                    MTDPAGIBIGEMPLOYER = table.Column<decimal>(name: "MTD PAG-IBIG EMPLOYER", type: "numeric", nullable: false),
                    MTDWHTAX = table.Column<decimal>(name: "MTD WH TAX", type: "numeric", nullable: false),
                    MONTHLYSALARYRATE2 = table.Column<decimal>(name: "MONTHLY SALARY RATE 2", type: "numeric", nullable: false),
                    MONTHLYALLOW = table.Column<decimal>(name: "MONTHLY ALLOW", type: "numeric", nullable: false),
                    MTDNTX = table.Column<decimal>(name: "MTD NTX", type: "numeric", nullable: false),
                    FROM = table.Column<DateOnly>(type: "date", nullable: false),
                    TO = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PAYREG", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TimeAttendance",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PAYROLL = table.Column<int>(name: "PAYROLL #", type: "integer", nullable: false),
                    EMPID = table.Column<string>(name: "EMP ID#", type: "text", nullable: true),
                    LASTNAME = table.Column<string>(name: "LAST NAME", type: "text", nullable: true),
                    FIRSTNAME = table.Column<string>(name: "FIRST NAME", type: "text", nullable: true),
                    REGDAYSWRK = table.Column<decimal>(name: "REG DAYS WRK", type: "numeric", nullable: true),
                    TARDYHRS = table.Column<decimal>(name: "TARDY HRS", type: "numeric", nullable: true),
                    UNDERTIMEHRS = table.Column<decimal>(name: "UNDERTIME HRS", type: "numeric", nullable: true),
                    ABSENTDAYS = table.Column<decimal>(name: "ABSENT DAYS", type: "numeric", nullable: true),
                    LWOPDAYS = table.Column<decimal>(name: "LWOP DAYS", type: "numeric", nullable: true),
                    VLDAYS = table.Column<decimal>(name: "VL DAYS", type: "numeric", nullable: true),
                    SLDAYS = table.Column<decimal>(name: "SL DAYS", type: "numeric", nullable: true),
                    OTHERLVDAYS = table.Column<decimal>(name: "OTHER LV DAYS", type: "numeric", nullable: true),
                    NITEDIFF10 = table.Column<decimal>(name: "NITE-DIFF 10%", type: "numeric", nullable: true),
                    REGULAROT = table.Column<decimal>(name: "REGULAR-OT", type: "numeric", nullable: true),
                    REGOTNPHRS10 = table.Column<decimal>(name: "REG-OT (NP HRS 10%)", type: "numeric", nullable: true),
                    LEGALHOLOT = table.Column<decimal>(name: "LEGAL HOL OT", type: "numeric", nullable: true),
                    LEGALHOLOTNPHRS10 = table.Column<decimal>(name: "LEGAL HOL OT (NP HRS 10%)", type: "numeric", nullable: true),
                    LEGALHOLOT8HRS = table.Column<decimal>(name: "LEGAL HOL OT > 8HRS", type: "numeric", nullable: true),
                    LEGALHOLOT8NPHRS10 = table.Column<decimal>(name: "LEGAL HOL OT >8 (NP HRS 10%)", type: "numeric", nullable: true),
                    LEGALHOLRD = table.Column<decimal>(name: "LEGAL HOL RD", type: "numeric", nullable: true),
                    LEGALHOLRDNPHRS10 = table.Column<decimal>(name: "LEGAL HOL RD (NP HRS 10%)", type: "numeric", nullable: true),
                    LEGALHOLRD8HRS = table.Column<decimal>(name: "LEGAL HOL RD >8HRS", type: "numeric", nullable: true),
                    LEGALHOLRD8NPHRS10 = table.Column<decimal>(name: "LEGAL HOL RD >8 (NP HRS 10%)", type: "numeric", nullable: true),
                    SPECLHOLOT = table.Column<decimal>(name: "SPECL HOL OT", type: "numeric", nullable: true),
                    SPECLHOLOTNPHRS10 = table.Column<decimal>(name: "SPECL HOL OT (NP HRS 10%)", type: "numeric", nullable: true),
                    SPECLHOLIDAYOT8 = table.Column<decimal>(name: "SPECL HOLIDAY OT >8", type: "numeric", nullable: true),
                    SPECLHOLOT8NPHRS10 = table.Column<decimal>(name: "SPECL HOL OT >8 (NP HRS 10%)", type: "numeric", nullable: true),
                    SPECIALHOLIDAYRD = table.Column<decimal>(name: "SPECIAL HOLIDAY RD", type: "numeric", nullable: true),
                    SPECIALHOLRDNPHRS10 = table.Column<decimal>(name: "SPECIAL HOL RD (NP HRS 10%)", type: "numeric", nullable: true),
                    SPECLHOLIDAYONRD8HRS = table.Column<decimal>(name: "SPECL HOLIDAY ON RD > 8HRS", type: "numeric", nullable: true),
                    SPECLHOLRD8NPHRS10 = table.Column<decimal>(name: "SPECL HOL RD > 8 (NP HRS 10%)", type: "numeric", nullable: true),
                    RESTDAYOT = table.Column<decimal>(name: "REST DAY OT", type: "numeric", nullable: true),
                    RESTDAYOTNPHRS10 = table.Column<decimal>(name: "REST DAY OT (NP HRS 10%)", type: "numeric", nullable: true),
                    RESTDAYOT8HRS = table.Column<decimal>(name: "REST DAY OT > 8HRS", type: "numeric", nullable: true),
                    RESTDAYOT8NPHRS10 = table.Column<decimal>(name: "REST DAY OT > 8 (NP HRS 10%)", type: "numeric", nullable: true),
                    DOUBLEHOLIDAYOT = table.Column<decimal>(name: "DOUBLE HOLIDAY OT", type: "numeric", nullable: true),
                    DOUBLEHOLIDAYOTNPHRS10 = table.Column<decimal>(name: "DOUBLE HOLIDAY OT (NP HRS 10%)", type: "numeric", nullable: true),
                    DOUBLEHOLIDAYOT8HRS = table.Column<decimal>(name: "DOUBLE HOLIDAY OT > 8HRS", type: "numeric", nullable: true),
                    DOUBLEHOLIDAYOT8NPHRS10 = table.Column<decimal>(name: "DOUBLE HOLIDAY OT > 8 (NP HRS 10%)", type: "numeric", nullable: true),
                    DOUBLEHOLIDAYRD = table.Column<decimal>(name: "DOUBLE HOLIDAY RD", type: "numeric", nullable: true),
                    DOUBLEHOLRDNPHRS10 = table.Column<decimal>(name: "DOUBLE HOL RD (NP HRS 10%)", type: "numeric", nullable: true),
                    DOUBLEHOLONRD8HRS = table.Column<decimal>(name: "DOUBLE HOL ON RD > 8HRS", type: "numeric", nullable: true),
                    DOUBLEHOLRD8NPHRS10 = table.Column<decimal>(name: "DOUBLE HOL RD > 8 (NP HRS 10%)", type: "numeric", nullable: true),
                    Remarks = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeAttendance", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "EmpMaster",
                columns: new[] { "Id", "EMPLOYEE ID#", "FILE STATUS", "FIRST NAME", "LAST NAME", "MONTHLY SALARY", "TAX STATUS" },
                values: new object[,]
                {
                    { 1L, "85403", "EMPLOYEE", "EMPLOYEE", "SAMPLE001", 21292m, "S" },
                    { 2L, "85230", "EMPLOYEE", "EMPLOYEE", "SAMPLE002", 40000m, "S" },
                    { 3L, "84024", "EMPLOYEE", "EMPLOYEE", "SAMPLE003", 28159m, "ME1" },
                    { 4L, "84047", "EMPLOYEE", "EMPLOYEE", "SAMPLE004", 20783.47m, "ME1" },
                    { 5L, "85442", "EMPLOYEE", "EMPLOYEE", "SAMPLE005", 37240m, "S" },
                    { 6L, "84347", "EMPLOYEE", "EMPLOYEE", "SAMPLE006", 49250m, "S" },
                    { 7L, "85438", "EMPLOYEE", "EMPLOYEE", "SAMPLE007", 21292m, "ME2" },
                    { 8L, "84426", "EMPLOYEE", "EMPLOYEE", "SAMPLE008", 25298.01m, "S" },
                    { 9L, "85242", "EMPLOYEE", "EMPLOYEE", "SAMPLE009", 23500m, "S1" },
                    { 10L, "84058", "EMPLOYEE", "EMPLOYEE", "SAMPLE010", 21255.7m, "S" },
                    { 11L, "85416", "EMPLOYEE", "EMPLOYEE", "SAMPLE011", 25500m, "S" },
                    { 12L, "85228", "EMPLOYEE", "EMPLOYEE", "SAMPLE012", 26500m, "S" },
                    { 13L, "85294", "EMPLOYEE", "EMPLOYEE", "SAMPLE013", 14000m, "S" },
                    { 14L, "85437", "EMPLOYEE", "EMPLOYEE", "SAMPLE014", 51500m, "S" },
                    { 15L, "84349", "EMPLOYEE", "EMPLOYEE", "SAMPLE015", 26750m, "S" },
                    { 16L, "84390", "EMPLOYEE", "EMPLOYEE", "SAMPLE016", 27202.79m, "S" },
                    { 17L, "84122", "EMPLOYEE", "EMPLOYEE", "SAMPLE017", 49634.7m, "S2" },
                    { 18L, "84344", "EMPLOYEE", "EMPLOYEE", "SAMPLE018", 34649.63m, "S" },
                    { 19L, "84275", "EMPLOYEE", "EMPLOYEE", "SAMPLE019", 33977.7m, "S" },
                    { 20L, "84713", "EMPLOYEE", "EMPLOYEE", "SAMPLE020", 28890m, "ME" },
                    { 21L, "84290", "EMPLOYEE", "EMPLOYEE", "SAMPLE021", 29953.15m, "S1" },
                    { 22L, "84668", "EMPLOYEE", "EMPLOYEE", "SAMPLE022", 23112m, "S2" },
                    { 23L, "85548", "EMPLOYEE", "EMPLOYEE", "SAMPLE023", 46550m, "S" },
                    { 24L, "84457", "EMPLOYEE", "EMPLOYEE", "SAMPLE024", 28159m, "S" },
                    { 25L, "84354", "EMPLOYEE", "EMPLOYEE", "SAMPLE025", 31417.5m, "S" },
                    { 26L, "84746", "EMPLOYEE", "EMPLOYEE", "SAMPLE026", 28159m, "S" },
                    { 27L, "84514", "EMPLOYEE", "EMPLOYEE", "SAMPLE027", 26209.01m, "S2" },
                    { 28L, "84414", "EMPLOYEE", "EMPLOYEE", "SAMPLE028", 35198m, "S" },
                    { 29L, "85065", "EMPLOYEE", "EMPLOYEE", "SAMPLE029", 28862.98m, "ME4" },
                    { 30L, "84392", "EMPLOYEE", "EMPLOYEE", "SAMPLE030", 40219.47m, "S" },
                    { 31L, "85252", "EMPLOYEE", "EMPLOYEE", "SAMPLE031", 46500m, "S" },
                    { 32L, "85092", "EMPLOYEE", "EMPLOYEE", "SAMPLE032", 14000m, "S" },
                    { 33L, "85207", "EMPLOYEE", "EMPLOYEE", "SAMPLE033", 18500m, "S" },
                    { 34L, "84654", "EMPLOYEE", "EMPLOYEE", "SAMPLE034", 28159m, "S" },
                    { 35L, "84429", "EMPLOYEE", "EMPLOYEE", "SAMPLE035", 31201.2m, "S" },
                    { 36L, "85017", "EMPLOYEE", "EMPLOYEE", "SAMPLE036", 35360m, "S" },
                    { 37L, "85066", "EMPLOYEE", "EMPLOYEE", "SAMPLE037", 28769.11m, "S" },
                    { 38L, "84206", "EMPLOYEE", "EMPLOYEE", "SAMPLE038", 26694.36m, "S1" },
                    { 39L, "84434", "EMPLOYEE", "EMPLOYEE", "SAMPLE039", 25465.44m, "ME3" },
                    { 40L, "85123", "EMPLOYEE", "EMPLOYEE", "SAMPLE040", 28159m, "ME" },
                    { 41L, "67016", "EMPLOYEE", "EMPLOYEE", "SAMPLE041", 73882.82m, "S" },
                    { 42L, "84456", "EMPLOYEE", "EMPLOYEE", "SAMPLE042", 30411.72m, "S" },
                    { 43L, "67008", "EMPLOYEE", "EMPLOYEE", "SAMPLE043", 49687.17m, "S" },
                    { 44L, "84205", "EMPLOYEE", "EMPLOYEE", "SAMPLE044", 37240.28m, "S" },
                    { 45L, "84383", "EMPLOYEE", "EMPLOYEE", "SAMPLE045", 34649.63m, "ME1" },
                    { 46L, "85377", "EMPLOYEE", "EMPLOYEE", "SAMPLE046", 46500m, "ME3" },
                    { 47L, "84577", "EMPLOYEE", "EMPLOYEE", "SAMPLE047", 18515m, "S" },
                    { 48L, "84143", "EMPLOYEE", "EMPLOYEE", "SAMPLE048", 29848.54m, "S1" },
                    { 49L, "84431", "EMPLOYEE", "EMPLOYEE", "SAMPLE049", 49250m, "ME3" },
                    { 50L, "84427", "EMPLOYEE", "EMPLOYEE", "SAMPLE050", 35198m, "S2" },
                    { 51L, "84400", "EMPLOYEE", "EMPLOYEE", "SAMPLE051", 32617.76m, "S1" },
                    { 52L, "85460", "EMPLOYEE", "EMPLOYEE", "SAMPLE052", 21500m, "S" },
                    { 53L, "85205", "EMPLOYEE", "EMPLOYEE", "SAMPLE053", 16100m, "S" },
                    { 54L, "85166", "EMPLOYEE", "EMPLOYEE", "SAMPLE054", 40000m, "S" },
                    { 55L, "85206", "EMPLOYEE", "EMPLOYEE", "SAMPLE055", 22000m, "S" },
                    { 56L, "84419", "EMPLOYEE", "EMPLOYEE", "SAMPLE056", 31201.2m, "S" },
                    { 57L, "85067", "EMPLOYEE", "EMPLOYEE", "SAMPLE057", 37240.28m, "S" },
                    { 58L, "84247", "EMPLOYEE", "EMPLOYEE", "SAMPLE058", 26077.59m, "ME" },
                    { 59L, "85401", "EMPLOYEE", "EMPLOYEE", "SAMPLE059", 16100m, "S" },
                    { 60L, "84531", "EMPLOYEE", "EMPLOYEE", "SAMPLE060", 34325.8m, "S" },
                    { 61L, "85086", "EMPLOYEE", "EMPLOYEE", "SAMPLE061", 28581.39m, "S" },
                    { 62L, "85378", "EMPLOYEE", "EMPLOYEE", "SAMPLE062", 51500m, "S" },
                    { 63L, "84627", "EMPLOYEE", "EMPLOYEE", "SAMPLE063", 23704m, "S" },
                    { 64L, "67022", "EMPLOYEE", "EMPLOYEE", "SAMPLE064", 55860.42m, "S" },
                    { 65L, "67012", "EMPLOYEE", "EMPLOYEE", "SAMPLE065", 65565.26m, "S" },
                    { 66L, "84064", "EMPLOYEE", "EMPLOYEE", "SAMPLE066", 30411.72m, "S1" },
                    { 67L, "84068", "EMPLOYEE", "EMPLOYEE", "SAMPLE067", 28159m, "S" },
                    { 68L, "85360", "EMPLOYEE", "EMPLOYEE", "SAMPLE068", 16100m, "S" },
                    { 69L, "84649", "EMPLOYEE", "EMPLOYEE", "SAMPLE069", 22669.02m, "S1" },
                    { 70L, "85069", "EMPLOYEE", "EMPLOYEE", "SAMPLE070", 16346.67m, "S" },
                    { 71L, "84283", "EMPLOYEE", "EMPLOYEE", "SAMPLE071", 22850m, "S" },
                    { 72L, "85402", "EMPLOYEE", "EMPLOYEE", "SAMPLE072", 16100m, "S" },
                    { 73L, "84272", "EMPLOYEE", "EMPLOYEE", "SAMPLE073", 34716.15m, "ME1" },
                    { 74L, "84438", "EMPLOYEE", "EMPLOYEE", "SAMPLE074", 29775.44m, "S" },
                    { 75L, "84057", "EMPLOYEE", "EMPLOYEE", "SAMPLE075", 20783.47m, "S1" },
                    { 76L, "84458", "EMPLOYEE", "EMPLOYEE", "SAMPLE076", 22773.96m, "ME" },
                    { 77L, "84279", "EMPLOYEE", "EMPLOYEE", "SAMPLE077", 25173.24m, "S" },
                    { 78L, "67065", "EMPLOYEE", "EMPLOYEE", "SAMPLE078", 22642.79m, "ME2" },
                    { 79L, "84711", "EMPLOYEE", "EMPLOYEE", "SAMPLE079", 34649.63m, "ME" },
                    { 80L, "85042", "EMPLOYEE", "EMPLOYEE", "SAMPLE080", 50762m, "S" },
                    { 81L, "84821", "EMPLOYEE", "EMPLOYEE", "SAMPLE081", 47700m, "S" },
                    { 82L, "84666", "EMPLOYEE", "EMPLOYEE", "SAMPLE082", 17412.75m, "S" },
                    { 83L, "85429", "EMPLOYEE", "EMPLOYEE", "SAMPLE083", 16100m, "S" },
                    { 84L, "84714", "EMPLOYEE", "EMPLOYEE", "SAMPLE084", 34325.8m, "ME" },
                    { 85L, "84613", "EMPLOYEE", "EMPLOYEE", "SAMPLE085", 28159m, "S1" },
                    { 86L, "84345", "EMPLOYEE", "EMPLOYEE", "SAMPLE086", 30411.72m, "ME1" },
                    { 87L, "84040", "EMPLOYEE", "EMPLOYEE", "SAMPLE087", 20405.58m, "S" },
                    { 88L, "85399", "EMPLOYEE", "EMPLOYEE", "SAMPLE088", 26500m, "S1" },
                    { 89L, "84638", "EMPLOYEE", "EMPLOYEE", "SAMPLE089", 22572m, "ME1" },
                    { 90L, "85143", "EMPLOYEE", "EMPLOYEE", "SAMPLE090", 21000m, "S" },
                    { 91L, "84195", "EMPLOYEE", "EMPLOYEE", "SAMPLE091", 22578.47m, "S" }
                });

            migrationBuilder.InsertData(
                table: "OTREG",
                columns: new[] { "Id", "COST CENTER", "DATE", "EMPLOYEE ID#", "FILE STATUS", "FIRST NAME", "FREQ", "FROM", "JE COST CENTER", "LAST NAME", "OT AMOUNT", "OT AND NP AMOUNT", "OT CODE", "OT HOURS", "OT MINUTES", "OT NP2 AMOUNT", "OT NP2 HOURS", "OT NP2 MINUTES", "OT NP AMOUNT", "OT NP HOURS", "OT NP MINUTES", "OT RATE", "PAY CODE", "PAY DATE", "PAYROLL #", "RECUR END", "RECUR START", "REMARKS", "SYSTEM NP HOURS", "SYSTEM NP TIME", "SYSTEM OT HOURS", "SYSTEM OT TIME", "TO" },
                values: new object[,]
                {
                    { 1L, 5035m, new DateOnly(2020, 3, 24), "67008", "EMPLOYEE", "EMPLOYEE", null, new DateOnly(2020, 3, 16), 5035m, "SAMPLE043", 3426.7m, 3426.7m, "NITE-DIFF", 80m, null, 0m, 0m, null, 0m, 0m, null, 0.15m, "BROADSPIRE-SEMI", new DateOnly(2020, 3, 31), 61, null, null, "UPLOADED FROM EXCEL", 0m, "00000:00000", 80m, "00080:00000", new DateOnly(2020, 3, 31) },
                    { 2L, 5035m, new DateOnly(2020, 3, 24), "67008", "EMPLOYEE", "EMPLOYEE", null, new DateOnly(2020, 3, 16), 5035m, "SAMPLE043", 1427.79m, 1427.79m, "REG-OT", 4m, null, 0m, 0m, null, 0m, 0m, null, 1.25m, "BROADSPIRE-SEMI", new DateOnly(2020, 3, 31), 61, null, null, "UPLOADED FROM EXCEL", 0m, "00000:00000", 4m, "00004:00000", new DateOnly(2020, 3, 31) }
                });

            migrationBuilder.InsertData(
                table: "PAYREG",
                columns: new[] { "Id", "ADJUSTMENTS", "ATT DEDUCTION", "BANK ACCT#", "BANK NAME", "BASIC SALARY", "COMMENT FIELD", "COST CENTER", "CURRENCY", "DAILY RATE", "DATE EMPLOYED", "DATE TERMINATED", "DEDUCTIONS", "EMPLOYEE ID#", "EMPLOYEE MCR", "EMPLOYEE PAG-IBIG", "EMPLOYEE SSS", "EMPLOYER EC", "EMPLOYER MCR", "EMPLOYER PAG-IBIG", "EMPLOYER SSS", "ERROR FIELD", "EXCHANGE RATE", "FILE STATUS", "FIRST NAME", "FROM", "GROSS INCOME", "LAST NAME", "LOAN PAYMENTS", "MONTHLY ALLOW", "MONTHLY SALARY RATE", "MONTHLY SALARY RATE 2", "MTD BASIC", "MTD EC EMPLOYER", "MTD GROSS", "MTD MCR EMPLOYEE", "MTD MCR EMPLOYER", "MTD NTX", "MTD PAG-IBIG EMPLOYEE", "MTD PAG-IBIG EMPLOYER", "MTD SSS EMPLOYEE", "MTD SSS EMPLOYER", "MTD WH TAX", "NET SALARY", "NET SALARY AFTER TAX", "OTHER NTX INCOME", "OTHER TX INCOME", "OVERTIME", "PAY CODE", "PAY DATE", "PAYMENT FREQ", "PAYMENT TYPE", "PAYROLL COST", "PAYROLL #", "PREVIOUS YTD BON/13TH NT", "PREVIOUS YTD BON/13TH TX", "PREVIOUS YTD GROSS", "PREVIOUS YTD MCR", "PREVIOUS YTD PAG-IBIG", "PREVIOUS YTD SSS", "PREVIOUS YTD WITHOLDING", "SALARY RATE TYPE", "TAX STATUS", "TAX TABLE", "TAXABLE INCOME", "TO", "WITHOLDING TAX" },
                values: new object[,]
                {
                    { 1L, 0m, 0m, "0000000000001", "SBC", 49687.17m, "4", 5035m, "PESO", 2284.47m, new DateOnly(2018, 11, 1), null, 0m, "67008", 372.66m, 0m, 0m, 0m, 372.66m, 0m, 0m, null, 1m, "EMPLOYEE", "EMPLOYEE", new DateOnly(2020, 3, 16), 30287.25m, "SAMPLE043", 2312.07m, 0m, 49687.17m, 49687.17m, 24843.59m, 30m, 36299.79m, 372.65m, 372.65m, 2000m, 100m, 100m, 800m, 1600m, 5924.91m, 25040.62m, 25725.35m, 2000m, 375m, 5068.66m, "BROADSPIRE-SEMI", new DateOnly(2020, 3, 31), "SEMI-MONTHLY", "BANK", 32659.91m, 61, 12421.79m, 0m, 154464.3m, 1863.27m, 300m, 2400m, 24143.02m, "PER MONTH", "S", "SEMI-MONTHLY", null, new DateOnly(2020, 3, 31), 4561.9m },
                    { 2L, 0m, -56.52m, "0000000000002", "SBC", 65565.26m, "10", 5037m, "PESO", 3014.49m, new DateOnly(2018, 11, 1), null, 0m, "67012", 408.26m, 0m, 0m, 0m, 408.26m, 0m, 0m, null, 1m, "EMPLOYEE", "EMPLOYEE", new DateOnly(2020, 3, 16), 37335.03m, "SAMPLE065", 0m, 0m, 65565.26m, 65565.26m, 32782.63m, 30m, 40700.9m, 491.74m, 491.74m, 2000m, 100m, 100m, 800m, 1600m, 7209.52m, 32431.97m, 30840.23m, 2000m, 1000m, 3608.92m, "BROADSPIRE-SEMI", new DateOnly(2020, 3, 31), "SEMI-MONTHLY", "BANK", 39743.29m, 61, 16391.32m, 0m, 189458.51m, 2291.74m, 300m, 2400m, 33921.4m, "PER MONTH", "S", "SEMI-MONTHLY", null, new DateOnly(2020, 3, 31), 6494.8m }
                });

            migrationBuilder.InsertData(
                table: "PayComponentRate",
                columns: new[] { "Id", "Category", "PremiumRate", "SortOrder", "SourceColumn", "Unit" },
                values: new object[,]
                {
                    { 1L, "Regular", 1m, 1, "REG DAYS WRK", "Hourly" },
                    { 2L, "Deduction", 1m, 2, "TARDY HRS", "Hourly" },
                    { 3L, "Deduction", 1m, 3, "UNDERTIME HRS", "Hourly" },
                    { 4L, "Deduction", 1m, 4, "ABSENT DAYS", "Daily" },
                    { 5L, "Deduction", 1m, 5, "LWOP DAYS", "Daily" },
                    { 6L, "Leave", 1m, 6, "VL DAYS", "Daily" },
                    { 7L, "Leave", 1m, 7, "SL DAYS", "Daily" },
                    { 8L, "Leave", 1m, 8, "OTHER LV DAYS", "Daily" },
                    { 9L, "Overtime", 0.15m, 9, "NITE-DIFF 10%", "Hourly" },
                    { 10L, "Overtime", 1.25m, 10, "REGULAR-OT", "Hourly" },
                    { 11L, "Overtime", 0.1875m, 11, "REG-OT (NP HRS 10%)", "Hourly" },
                    { 12L, "Overtime", 1m, 12, "LEGAL HOL OT", "Hourly" },
                    { 13L, "Overtime", 0.2m, 13, "LEGAL HOL OT (NP HRS 10%)", "Hourly" },
                    { 14L, "Overtime", 2.6m, 14, "LEGAL HOL OT > 8HRS", "Hourly" },
                    { 15L, "Overtime", 2.86m, 15, "LEGAL HOL OT >8 (NP HRS 10%)", "Hourly" },
                    { 16L, "Overtime", 2.6m, 16, "LEGAL HOL RD", "Hourly" },
                    { 17L, "Overtime", 0.26m, 17, "LEGAL HOL RD (NP HRS 10%)", "Hourly" },
                    { 18L, "Overtime", 3.38m, 18, "LEGAL HOL RD >8HRS", "Hourly" },
                    { 19L, "Overtime", 3.718m, 19, "LEGAL HOL RD >8 (NP HRS 10%)", "Hourly" },
                    { 20L, "Overtime", 0.3m, 20, "SPECL HOL OT", "Hourly" },
                    { 21L, "Overtime", 0.13m, 21, "SPECL HOL OT (NP HRS 10%)", "Hourly" },
                    { 22L, "Overtime", 1.69m, 22, "SPECL HOLIDAY OT >8", "Hourly" },
                    { 23L, "Overtime", 185.9m, 23, "SPECL HOL OT >8 (NP HRS 10%)", "Hourly" },
                    { 24L, "Overtime", 1.5m, 24, "SPECIAL HOLIDAY RD", "Hourly" },
                    { 25L, "Overtime", 0.15m, 25, "SPECIAL HOL RD (NP HRS 10%)", "Hourly" },
                    { 26L, "Overtime", 1.95m, 26, "SPECL HOLIDAY ON RD > 8HRS", "Hourly" },
                    { 27L, "Overtime", 2.145m, 27, "SPECL HOL RD > 8 (NP HRS 10%)", "Hourly" },
                    { 28L, "Overtime", 1.3m, 28, "REST DAY OT", "Hourly" },
                    { 29L, "Overtime", 0.13m, 29, "REST DAY OT (NP HRS 10%)", "Hourly" },
                    { 30L, "Overtime", 1.69m, 30, "REST DAY OT > 8HRS", "Hourly" },
                    { 31L, "Overtime", 1.859m, 31, "REST DAY OT > 8 (NP HRS 10%)", "Hourly" },
                    { 32L, "Overtime", 2m, 32, "DOUBLE HOLIDAY OT", "Hourly" },
                    { 33L, "Overtime", 0.3m, 33, "DOUBLE HOLIDAY OT (NP HRS 10%)", "Hourly" },
                    { 34L, "Overtime", 3.9m, 34, "DOUBLE HOLIDAY OT > 8HRS", "Hourly" },
                    { 35L, "Overtime", 4.29m, 35, "DOUBLE HOLIDAY OT > 8 (NP HRS 10%)", "Hourly" },
                    { 36L, "Overtime", 3.9m, 36, "DOUBLE HOLIDAY RD", "Hourly" },
                    { 37L, "Overtime", 0.39m, 37, "DOUBLE HOL RD (NP HRS 10%)", "Hourly" },
                    { 38L, "Overtime", 5.07m, 38, "DOUBLE HOL ON RD > 8HRS", "Hourly" },
                    { 39L, "Overtime", 5.577m, 39, "DOUBLE HOL RD > 8 (NP HRS 10%)", "Hourly" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmpMaster_EMPLOYEE ID#",
                table: "EmpMaster",
                column: "EMPLOYEE ID#",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OTREG_PAYROLL #",
                table: "OTREG",
                column: "PAYROLL #");

            migrationBuilder.CreateIndex(
                name: "IX_PayComponentRate_SourceColumn",
                table: "PayComponentRate",
                column: "SourceColumn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PAYREG_PAYROLL #",
                table: "PAYREG",
                column: "PAYROLL #");

            migrationBuilder.CreateIndex(
                name: "IX_TimeAttendance_PAYROLL #",
                table: "TimeAttendance",
                column: "PAYROLL #");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmpMaster");

            migrationBuilder.DropTable(
                name: "OTREG");

            migrationBuilder.DropTable(
                name: "PayComponentRate");

            migrationBuilder.DropTable(
                name: "PAYREG");

            migrationBuilder.DropTable(
                name: "TimeAttendance");
        }
    }
}
