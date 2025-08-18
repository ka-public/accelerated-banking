namespace AcceleratedBanking.Services.DTOs;

/// <summary>
/// Represents the input parameters required to simulate a financial scenario involving a mortgage and an overdraft
/// account.
/// </summary>
/// <remarks>This data transfer object (DTO) is used to configure the parameters for a financial simulation, 
/// including mortgage details, overdraft terms, income and expense schedules, and simulation settings. The simulation
/// calculates the impact of these parameters over time, such as the duration required to pay off the
/// mortgage.</remarks>
public class SimulationRequestDto
{
    /// <summary>
    /// Gets or sets the principal amount of the mortgage.
    /// </summary>
    public decimal MortgagePrincipal { get; set; } = 1_000_000m;

    /// <summary>
    /// Gets or sets the annual percentage rate (APR) for the mortgage, expressed as a percentage.
    /// </summary>
    public double MortgageAprPercent { get; set; } = 6.0;

    /// <summary>
    /// Gets or sets the number of years remaining on the mortgage.
    /// </summary>
    public int MortgageYearsRemaining { get; set; } = 25;

    /// <summary>
    /// Gets or sets the initial advance amount for the overdraft.
    /// </summary>
    public decimal OverdraftInitialAdvance { get; set; } = 50_000m; // used to pay down mortgage immediately

    /// <summary>
    /// Gets or sets the annual percentage rate (APR) for overdraft fees, expressed as a percentage.
    /// </summary>
    public double OverdraftAprPercent { get; set; } = 8.0;

    /// <summary>
    /// Gets or sets the monthly income amount.
    /// </summary>
    public decimal MonthlyIncome { get; set; } = 15_000m; // deposited day 1
    
    /// <summary>
    /// Gets or sets the total monthly expenses.
    /// </summary>
    public decimal MonthlyExpenses { get; set; } = 15_000m; // paid day 20 (can be edited in UI)

    /// <summary>
    /// Gets or sets the day of the month on which income is received.
    /// </summary>
    public int IncomeDay { get; set; } = 1;
    
    /// <summary>
    /// Gets or sets the day of the month associated with the expense.
    /// </summary>
    public int ExpenseDay { get; set; } = 20;

    /// <summary>
    /// Gets or sets the start date for the event or operation.
    /// </summary>
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.Date);
    
    /// <summary>
    /// Gets or sets a value indicating whether surplus funds in the overdraft account  should be automatically
    /// transferred to the mortgage account.
    /// </summary>
    public bool SweepSurplusToMortgage { get; set; } = true; // if overdraft goes positive, sweep to mortgage

    /// <summary>
    /// Gets or sets the maximum number of months to run the simulation.
    /// </summary>
    public int MaxMonths { get; set; } = 360; // stop when principal <= 0 or this cap reached

    /// <summary>
    /// If true, backend returns monthly summary instead of daily schedule.
    /// </summary>
    public bool MonthlySummaryOnly { get; set; } = false;
}