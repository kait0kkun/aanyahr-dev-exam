using PayregApi.Entities;

namespace PayregApi.Data;

// One row per 'Amount' column of sheet Calculator (F..CD). PremiumRate = Calculator row 6, copied as-is.
// Unit follows the formula in Calculator row 9: Hourly = monthly*12/261/8, Daily = monthly*12/261.
public static class SeedPayComponentRates
{
    public static PayComponentRate[] Rows => new[]
    {
        new PayComponentRate { Id = 1, SortOrder = 1, SourceColumn = "REG DAYS WRK", Category = PayCategory.Regular, Unit = RateUnit.Hourly, PremiumRate = 1m },
        new PayComponentRate { Id = 2, SortOrder = 2, SourceColumn = "TARDY HRS", Category = PayCategory.Deduction, Unit = RateUnit.Hourly, PremiumRate = 1m },
        new PayComponentRate { Id = 3, SortOrder = 3, SourceColumn = "UNDERTIME HRS", Category = PayCategory.Deduction, Unit = RateUnit.Hourly, PremiumRate = 1m },
        new PayComponentRate { Id = 4, SortOrder = 4, SourceColumn = "ABSENT DAYS", Category = PayCategory.Deduction, Unit = RateUnit.Daily, PremiumRate = 1m },
        new PayComponentRate { Id = 5, SortOrder = 5, SourceColumn = "LWOP DAYS", Category = PayCategory.Deduction, Unit = RateUnit.Daily, PremiumRate = 1m },
        new PayComponentRate { Id = 6, SortOrder = 6, SourceColumn = "VL DAYS", Category = PayCategory.Leave, Unit = RateUnit.Daily, PremiumRate = 1m },
        new PayComponentRate { Id = 7, SortOrder = 7, SourceColumn = "SL DAYS", Category = PayCategory.Leave, Unit = RateUnit.Daily, PremiumRate = 1m },
        new PayComponentRate { Id = 8, SortOrder = 8, SourceColumn = "OTHER LV DAYS", Category = PayCategory.Leave, Unit = RateUnit.Daily, PremiumRate = 1m },
        new PayComponentRate { Id = 9, SortOrder = 9, SourceColumn = "NITE-DIFF 10%", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.15m },
        new PayComponentRate { Id = 10, SortOrder = 10, SourceColumn = "REGULAR-OT", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 1.25m },
        new PayComponentRate { Id = 11, SortOrder = 11, SourceColumn = "REG-OT (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.1875m },
        new PayComponentRate { Id = 12, SortOrder = 12, SourceColumn = "LEGAL HOL OT", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 1m },
        new PayComponentRate { Id = 13, SortOrder = 13, SourceColumn = "LEGAL HOL OT (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.2m },
        new PayComponentRate { Id = 14, SortOrder = 14, SourceColumn = "LEGAL HOL OT > 8HRS", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 2.6m },
        new PayComponentRate { Id = 15, SortOrder = 15, SourceColumn = "LEGAL HOL OT >8 (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 2.86m },
        new PayComponentRate { Id = 16, SortOrder = 16, SourceColumn = "LEGAL HOL RD", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 2.6m },
        new PayComponentRate { Id = 17, SortOrder = 17, SourceColumn = "LEGAL HOL RD (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.26m },
        new PayComponentRate { Id = 18, SortOrder = 18, SourceColumn = "LEGAL HOL RD >8HRS", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 3.38m },
        new PayComponentRate { Id = 19, SortOrder = 19, SourceColumn = "LEGAL HOL RD >8 (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 3.718m },
        new PayComponentRate { Id = 20, SortOrder = 20, SourceColumn = "SPECL HOL OT", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.3m },
        new PayComponentRate { Id = 21, SortOrder = 21, SourceColumn = "SPECL HOL OT (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.13m },
        new PayComponentRate { Id = 22, SortOrder = 22, SourceColumn = "SPECL HOLIDAY OT >8", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 1.69m },
        new PayComponentRate { Id = 23, SortOrder = 23, SourceColumn = "SPECL HOL OT >8 (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 185.9m },
        new PayComponentRate { Id = 24, SortOrder = 24, SourceColumn = "SPECIAL HOLIDAY RD", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 1.5m },
        new PayComponentRate { Id = 25, SortOrder = 25, SourceColumn = "SPECIAL HOL RD (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.15m },
        new PayComponentRate { Id = 26, SortOrder = 26, SourceColumn = "SPECL HOLIDAY ON RD > 8HRS", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 1.95m },
        new PayComponentRate { Id = 27, SortOrder = 27, SourceColumn = "SPECL HOL RD > 8 (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 2.145m },
        new PayComponentRate { Id = 28, SortOrder = 28, SourceColumn = "REST DAY OT", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 1.3m },
        new PayComponentRate { Id = 29, SortOrder = 29, SourceColumn = "REST DAY OT (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.13m },
        new PayComponentRate { Id = 30, SortOrder = 30, SourceColumn = "REST DAY OT > 8HRS", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 1.69m },
        new PayComponentRate { Id = 31, SortOrder = 31, SourceColumn = "REST DAY OT > 8 (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 1.859m },
        new PayComponentRate { Id = 32, SortOrder = 32, SourceColumn = "DOUBLE HOLIDAY OT", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 2m },
        new PayComponentRate { Id = 33, SortOrder = 33, SourceColumn = "DOUBLE HOLIDAY OT (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.3m },
        new PayComponentRate { Id = 34, SortOrder = 34, SourceColumn = "DOUBLE HOLIDAY OT > 8HRS", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 3.9m },
        new PayComponentRate { Id = 35, SortOrder = 35, SourceColumn = "DOUBLE HOLIDAY OT > 8 (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 4.29m },
        new PayComponentRate { Id = 36, SortOrder = 36, SourceColumn = "DOUBLE HOLIDAY RD", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 3.9m },
        new PayComponentRate { Id = 37, SortOrder = 37, SourceColumn = "DOUBLE HOL RD (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 0.39m },
        new PayComponentRate { Id = 38, SortOrder = 38, SourceColumn = "DOUBLE HOL ON RD > 8HRS", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 5.07m },
        new PayComponentRate { Id = 39, SortOrder = 39, SourceColumn = "DOUBLE HOL RD > 8 (NP HRS 10%)", Category = PayCategory.Overtime, Unit = RateUnit.Hourly, PremiumRate = 5.577m },
    };
}
