using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayregApi.Entities;

[Table("PAYREG")]
public class PayReg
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
    [Column("TAX STATUS")]
    public string? TaxStatus { get; set; }
    [Column("MONTHLY SALARY RATE")]
    public decimal MonthlySalaryRate { get; set; }
    [Column("BASIC SALARY")]
    public decimal BasicSalary { get; set; }
    [Column("DAILY RATE")]
    public decimal DailyRate { get; set; }
    [Column("SALARY RATE TYPE")]
    public string? SalaryRateType { get; set; }
    [Column("ATT DEDUCTION")]
    public decimal AttDeduction { get; set; }
    [Column("OVERTIME")]
    public decimal Overtime { get; set; }
    [Column("OTHER TX INCOME")]
    public decimal OtherTxIncome { get; set; }
    [Column("ADJUSTMENTS")]
    public decimal Adjustments { get; set; }
    [Column("GROSS INCOME")]
    public decimal GrossIncome { get; set; }
    [Column("EMPLOYEE SSS")]
    public decimal EmployeeSss { get; set; }
    [Column("EMPLOYEE MCR")]
    public decimal EmployeeMcr { get; set; }
    [Column("EMPLOYEE PAG-IBIG")]
    public decimal EmployeePagIbig { get; set; }
    [Column("TAXABLE INCOME")]
    public decimal? TaxableIncome { get; set; }
    [Column("WITHOLDING TAX")]
    public decimal WitholdingTax { get; set; }
    [Column("NET SALARY AFTER TAX")]
    public decimal NetSalaryAfterTax { get; set; }
    [Column("OTHER NTX INCOME")]
    public decimal OtherNtxIncome { get; set; }
    [Column("LOAN PAYMENTS")]
    public decimal LoanPayments { get; set; }
    [Column("DEDUCTIONS")]
    public decimal Deductions { get; set; }
    [Column("NET SALARY")]
    public decimal NetSalary { get; set; }
    [Column("EMPLOYER SSS")]
    public decimal EmployerSss { get; set; }
    [Column("EMPLOYER MCR")]
    public decimal EmployerMcr { get; set; }
    [Column("EMPLOYER EC")]
    public decimal EmployerEc { get; set; }
    [Column("EMPLOYER PAG-IBIG")]
    public decimal EmployerPagIbig { get; set; }
    [Column("PAYROLL COST")]
    public decimal PayrollCost { get; set; }
    [Column("PREVIOUS YTD GROSS")]
    public decimal PreviousYtdGross { get; set; }
    [Column("PREVIOUS YTD WITHOLDING")]
    public decimal PreviousYtdWitholding { get; set; }
    [Column("PREVIOUS YTD SSS")]
    public decimal PreviousYtdSss { get; set; }
    [Column("PREVIOUS YTD MCR")]
    public decimal PreviousYtdMcr { get; set; }
    [Column("PREVIOUS YTD PAG-IBIG")]
    public decimal PreviousYtdPagIbig { get; set; }
    [Column("PREVIOUS YTD BON/13TH NT")]
    public decimal PreviousYtdBon13thNt { get; set; }
    [Column("PREVIOUS YTD BON/13TH TX")]
    public decimal PreviousYtdBon13thTx { get; set; }
    [Column("PAYMENT TYPE")]
    public string? PaymentType { get; set; }
    [Column("BANK ACCT#")]
    public string? BankAcctNo { get; set; }
    [Column("BANK NAME")]
    public string? BankName { get; set; }
    [Column("COMMENT FIELD")]
    public string? CommentField { get; set; }
    [Column("ERROR FIELD")]
    public string? ErrorField { get; set; }
    [Column("DATE EMPLOYED")]
    public DateOnly DateEmployed { get; set; }
    [Column("DATE TERMINATED")]
    public DateOnly? DateTerminated { get; set; }
    [Column("COST CENTER")]
    public decimal CostCenter { get; set; }
    [Column("CURRENCY")]
    public string? Currency { get; set; }
    [Column("EXCHANGE RATE")]
    public decimal ExchangeRate { get; set; }
    [Column("TAX TABLE")]
    public string? TaxTable { get; set; }
    [Column("PAYMENT FREQ")]
    public string? PaymentFreq { get; set; }
    [Column("MTD GROSS")]
    public decimal MtdGross { get; set; }
    [Column("MTD BASIC")]
    public decimal MtdBasic { get; set; }
    [Column("MTD SSS EMPLOYEE")]
    public decimal MtdSssEmployee { get; set; }
    [Column("MTD MCR EMPLOYEE")]
    public decimal MtdMcrEmployee { get; set; }
    [Column("MTD PAG-IBIG EMPLOYEE")]
    public decimal MtdPagIbigEmployee { get; set; }
    [Column("MTD SSS EMPLOYER")]
    public decimal MtdSssEmployer { get; set; }
    [Column("MTD MCR EMPLOYER")]
    public decimal MtdMcrEmployer { get; set; }
    [Column("MTD EC EMPLOYER")]
    public decimal MtdEcEmployer { get; set; }
    [Column("MTD PAG-IBIG EMPLOYER")]
    public decimal MtdPagIbigEmployer { get; set; }
    [Column("MTD WH TAX")]
    public decimal MtdWhTax { get; set; }
    [Column("MONTHLY SALARY RATE 2")]
    public decimal MonthlySalaryRate2 { get; set; }
    [Column("MONTHLY ALLOW")]
    public decimal MonthlyAllow { get; set; }
    [Column("MTD NTX")]
    public decimal MtdNtx { get; set; }
    [Column("FROM")]
    public DateOnly From { get; set; }
    [Column("TO")]
    public DateOnly To { get; set; }
}
