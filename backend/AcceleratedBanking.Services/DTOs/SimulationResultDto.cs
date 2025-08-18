namespace AcceleratedBanking.Services.DTOs;

using AcceleratedBanking.Domain.ValueObjects;

/// <summary>
/// SimulationResultDto represents the result of a mortgage simulation.
/// </summary>
public class SimulationResultDto
{
    /// <summary>
    /// Gets the starting mortgage principal amount.
    /// </summary>
    public required decimal StartingMortgagePrincipal { get; init; }

    /// <summary>
    /// Gets the final mortgage principal amount after the simulation.
    /// </summary>
    public required decimal FinalMortgagePrincipal { get; init; }

    /// <summary>
    /// MonthsSimulated represents the number of months simulated in the mortgage scenario.
    /// </summary>
    public required int MonthsSimulated { get; init; }

    /// <summary>
    /// Gets the total amount of overdraft used during the simulation.
    /// </summary>
    public required decimal TotalMortgageInterestPaid { get; init; }

    /// <summary>
    /// Gets the total amount of overdraft interest paid during the simulation.
    /// </summary>
    public required decimal TotalOverdraftInterestPaid { get; init; }

    /// <summary>
    /// Gets the total amount of overdraft used during the simulation.
    /// </summary>
    public required List<LoanScheduleEntry> DailySchedule { get; init; }

    /// <summary>
    /// BaselineMonths represents the number of months it would take to pay off the mortgage without any overdraft or extra payments.
    /// </summary>
    public required int BaselineMonths { get; init; }

    /// <summary>
    /// BaselineInterestPaid represents the total interest that would be paid on the mortgage without any overdraft or extra payments.
    /// </summary>
    public required decimal BaselineInterestPaid { get; init; }

    /// <summary>
    /// MonthsSaved represents the number of months saved by using the overdraft and making extra payments.
    /// </summary>
    public required int MonthsSaved { get; init; }

    /// <summary>
    /// InterestSaved represents the total interest saved by using the overdraft and making extra payments compared to the baseline scenario.
    /// </summary>
    public required decimal InterestSaved { get; init; }

    /// <summary>
    /// NetBenefit represents the overall financial benefit of using the overdraft and making extra payments, calculated as the difference between the baseline interest paid and the total interest paid in the simulation.
    /// </summary>
    public required decimal NetBenefit { get; init; }

    /// <summary>
    /// MaxOverdraftBalance represents the maximum overdraft balance reached during the simulation.
    /// </summary>
    public required decimal MaxOverdraftBalance { get; init; }
}