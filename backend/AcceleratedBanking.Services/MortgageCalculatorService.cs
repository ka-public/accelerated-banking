namespace AcceleratedBanking.Services;

using AcceleratedBanking.Domain.Entities;
using AcceleratedBanking.Services.Interfaces;

/// <summary>
/// MortgageCalculatorService provides methods to calculate mortgage payments.
/// </summary>
public class MortgageCalculatorService : IMortgageCalculatorService
{
    /// <summary>
    /// Computes the monthly payment for a mortgage.
    /// </summary>
    /// <param name="mortgage"></param>
    /// <returns></returns>
    public decimal ComputeMonthlyPayment(Mortgage mortgage) => mortgage.MonthlyPayment();

    /// <summary>
    /// Determines the total payment over the life of the mortgage.
    /// </summary>
    /// <param name="aprPercent"></param>
    /// <returns></returns>
    public double DailyRate(double aprPercent) => aprPercent / 100.0 / 365.0;
}