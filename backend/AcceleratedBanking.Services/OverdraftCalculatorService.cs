namespace AcceleratedBanking.Services;

using AcceleratedBanking.Services.Interfaces;

/// <summary>
/// OverdraftCalculatorService implements the IOverdraftCalculatorService interface.
/// </summary>
public class OverdraftCalculatorService : IOverdraftCalculatorService
{
    /// <summary>
    /// DailyRate calculates the daily interest rate from an annual percentage rate (APR).
    /// </summary>
    /// <param name="aprPercent"></param>
    /// <returns></returns>
    public double DailyRate(double aprPercent) => aprPercent / 100.0 / 365.0;

    /// <summary>
    /// DailyCompound calculates the daily compound interest for an overdraft balance.
    /// </summary>
    /// <param name="balance"></param>
    /// <param name="dailyRate"></param>
    /// <returns></returns>
    public decimal DailyCompound(decimal balance, double dailyRate)
    {
        // Overdraft: interest compounds daily on negative balances
        if (balance >= 0) return balance;
        decimal interest = balance * (decimal)dailyRate; // balance is negative; interest adds more negative
        return balance + interest;
    }
}