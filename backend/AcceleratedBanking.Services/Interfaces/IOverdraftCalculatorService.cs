namespace AcceleratedBanking.Services.Interfaces;

/// <summary>
/// Interface for Overdraft Calculator Service
/// </summary>
public interface IOverdraftCalculatorService
{
    /// <summary>
    /// Daily Rate Calculation
    /// </summary>
    /// <param name="aprPercent"></param>
    /// <returns></returns>
    public double DailyRate(double aprPercent);

    /// <summary>
    /// Daily Compound Calculation
    /// </summary>
    /// <param name="balance"></param>
    /// <param name="dailyRate"></param>
    /// <returns></returns>
    public decimal DailyCompound(decimal balance, double dailyRate);
}