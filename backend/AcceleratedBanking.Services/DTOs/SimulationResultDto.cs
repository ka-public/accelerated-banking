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
    /// Gets the total amount of overdraft used during the simulation.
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
}