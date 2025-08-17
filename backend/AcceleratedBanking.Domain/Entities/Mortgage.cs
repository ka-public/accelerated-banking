namespace AcceleratedBanking.Domain.Entities;

/// <summary>
/// Represents a mortgage with details about the principal amount, annual interest rate, and remaining term in years.
/// </summary>
/// <remarks>This class provides functionality to calculate the monthly payment for a mortgage based on its
/// principal, annual interest rate, and remaining term. It assumes a fixed interest rate and equal monthly payments 
/// over the remaining term.</remarks>
public class Mortgage
{
    /// <summary>
    /// Gets or sets the principal amount for the financial calculation.
    /// </summary>
    public decimal Principal { get; set; }

    /// <summary>
    /// Gets or sets the annual interest rate as a percentage.
    /// </summary>
    public double AnnualInterestRatePercent { get; set; }

    /// <summary>
    /// Gets or sets the number of years remaining for the associated operation or entity.
    /// </summary>
    public int RemainingYears { get; set; }

    /// <summary>
    /// Monthly payment calculation based on the principal, annual interest rate, and remaining years.
    /// </summary>
    /// <returns></returns>
    public decimal MonthlyPayment()
    {
        double r = AnnualInterestRatePercent / 100.0 / 12.0;
        int n = RemainingYears * 12;
        if (r == 0) return Principal / n;
        double pmt = (double)Principal * (r * Math.Pow(1 + r, n)) / (Math.Pow(1 + r, n) - 1);
        return (decimal)Math.Round(pmt, 2);
    }
}