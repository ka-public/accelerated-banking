namespace AcceleratedBanking.Tests;

using Moq;
using AcceleratedBanking.Services;
using AcceleratedBanking.Services.DTOs;
using AcceleratedBanking.Services.Interfaces;
using AcceleratedBanking.Domain.Entities;
using AcceleratedBanking.Domain.ValueObjects;

/// <summary>
/// SimulationServiceTests
/// </summary>
public class SimulationServiceTests
{
    /// <summary>
    /// Mocks for the simulation service dependencies
    /// </summary>
    private readonly Mock<IMortgageCalculatorService> _mortgageMock;

    /// <summary>
    /// Mocks for the overdraft calculator service
    /// </summary>
    private readonly Mock<IOverdraftCalculatorService> _overdraftMock;

    /// <summary>
    /// Simulation service instance to test
    /// </summary>
    private readonly SimulationService _service;

    /// <summary>
    /// Sets up the test environment with mocked dependencies
    /// </summary>
    public SimulationServiceTests()
    {
        _mortgageMock = new Mock<IMortgageCalculatorService>();
        _overdraftMock = new Mock<IOverdraftCalculatorService>();

        // Mock default behaviors
        _mortgageMock.Setup(m => m.ComputeMonthlyPayment(It.IsAny<Mortgage>()))
                     .Returns(1000m);
        _mortgageMock.Setup(m => m.DailyRate(It.IsAny<double>()))
                     .Returns(0.05 / 365); // 5% APR daily rate

        _overdraftMock.Setup(o => o.DailyRate(It.IsAny<double>()))
                      .Returns(0.10 / 365); // 10% APR daily rate
        _overdraftMock.Setup(o => o.DailyCompound(It.IsAny<decimal>(), It.IsAny<double>()))
                      .Returns<decimal, double>((bal, rate) =>
                          bal < 0 ? bal * (decimal)(1 + rate) : bal);

        _service = new SimulationService(_mortgageMock.Object, _overdraftMock.Object);
    }

    /// <summary>
    /// Runs a simulation and verifies the result
    /// </summary>
    [Fact]
    public void Run_ShouldSimulate_AndReturnResult()
    {
        // Arrange
        SimulationRequestDto req = new()
        {
            MortgagePrincipal = 100000,
            MortgageAprPercent = 5,
            MortgageYearsRemaining = 30,
            OverdraftAprPercent = 10,
            OverdraftInitialAdvance = 0,
            MonthlyIncome = 5000,
            MonthlyExpenses = 3000,
            IncomeDay = 1,
            ExpenseDay = 15,
            SweepSurplusToMortgage = true,
            StartDate = new DateOnly(2025, 1, 1),
            MaxMonths = 2
        };

        // Act
        SimulationResultDto result = _service.Run(req);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.MonthsSimulated > 0);
        Assert.Equal(100000, result.StartingMortgagePrincipal);
        Assert.True(result.FinalMortgagePrincipal < result.StartingMortgagePrincipal);
        Assert.NotEmpty(result.DailySchedule);

        // Spot-check schedule correctness
        LoanScheduleEntry firstDay = result.DailySchedule.First();
        Assert.Equal(new DateOnly(2025, 1, 1), firstDay.Date);
    }
}