namespace AcceleratedBanking.Services.Interfaces;

using AcceleratedBanking.Domain.Entities;

/// <summary>
/// Interface for mortgage calculation services.
/// </summary>
public interface IMortgageCalculatorService
{
    /// <summary>
    /// Computes the monthly payment for a given mortgage.    
    /// </summary>
    /// <param name="mortgage"></param>
    /// <returns></returns>
    decimal ComputeMonthlyPayment(Mortgage mortgage);

    /// <summary>
    /// Daily rate based on the annual percentage rate (APR).
    /// </summary>
    /// <param name="aprPercent"></param>
    /// <returns></returns>
    double DailyRate(double aprPercent);
}