namespace AcceleratedBanking.Domain.Entities;

/// <summary>
/// Represents an overdraft account with a balance and an annual interest rate.
/// </summary>
/// <remarks>This class provides functionality to calculate the daily interest based on the current balance and
/// annual interest rate. The annual interest rate is expressed as a percentage.</remarks>
public class Overdraft
{
    /// <summary>
    /// Gets or sets the current balance of the account.
    /// </summary>
    public decimal Balance { get; set; }

    /// <summary>
    /// Gets or sets the annual interest rate as a percentage.
    /// </summary>
    public double AnnualInterestRatePercent { get; set; }
}