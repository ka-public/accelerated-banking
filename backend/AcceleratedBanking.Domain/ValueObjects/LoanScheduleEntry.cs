namespace AcceleratedBanking.Domain.ValueObjects;

/// <summary>
/// Represents a single entry in a loan repayment schedule, detailing financial transactions and balances for a specific
/// date.
/// </summary>
/// <remarks>This record is used to track the financial details of a loan repayment schedule, including mortgage
/// payments,  interest accrued, overdraft balances, and income or expenses applied on a specific date.</remarks>
/// <param name="Date"></param>
/// <param name="MortgagePrincipal"></param>
/// <param name="MortgageInterestAccruedMonth"></param>
/// <param name="OverdraftBalance"></param>
/// <param name="OverdraftInterestAccrued"></param>
/// <param name="MortgagePayment"></param>
/// <param name="ExtraSweepToMortgage"></param>
/// <param name="IncomeApplied"></param>
/// <param name="ExpenseApplied"></param>
public record LoanScheduleEntry(
    DateOnly Date,
    decimal MortgagePrincipal,
    decimal MortgageInterestAccruedMonth,
    decimal OverdraftBalance,
    decimal OverdraftInterestAccrued,
    decimal MortgagePayment,
    decimal ExtraSweepToMortgage,
    decimal IncomeApplied,
    decimal ExpenseApplied
);