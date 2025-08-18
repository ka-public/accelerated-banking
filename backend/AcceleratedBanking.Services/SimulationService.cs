namespace AcceleratedBanking.Services;

using AcceleratedBanking.Domain.Entities;
using AcceleratedBanking.Domain.ValueObjects;
using AcceleratedBanking.Services.DTOs;
using AcceleratedBanking.Services.Interfaces;

/// <summary>
/// SimulationService is responsible for running the mortgage and overdraft simulation.
/// </summary>
/// <param name="mortgage"></param>
/// <param name="overdraft"></param>
public class SimulationService(IMortgageCalculatorService mortgage, IOverdraftCalculatorService overdraft) : ISimulationService
{
    /// <summary>
    /// Provides mortgage calculations.
    /// </summary>
    private readonly IMortgageCalculatorService _mortgage = mortgage;

    /// <summary>
    /// Overdraft calculator service for overdraft interest calculations.
    /// </summary>
    private readonly IOverdraftCalculatorService _overdraft = overdraft;

    /// <summary>
    /// Runs the mortgage and overdraft simulation based on the provided request.
    /// </summary>
    /// <param name="req"></param>
    /// <returns></returns>
    public SimulationResultDto Run(SimulationRequestDto req)
    {
        List<LoanScheduleEntry> schedule = [];

        Mortgage mortgage = CreateMortgage(req);
        decimal monthlyPmt = _mortgage.ComputeMonthlyPayment(mortgage);
        double mortDailyRate = _mortgage.DailyRate(req.MortgageAprPercent);
        double odDailyRate = _overdraft.DailyRate(req.OverdraftAprPercent);

        decimal mortgagePrincipal = ApplyOverdraftAdvance(req, mortgage);
        decimal overdraftBal = -req.OverdraftInitialAdvance;

        decimal totalMortInterest = 0m, totalOdInterest = 0m, monthInterestBucket = 0m;
        decimal maxOverdraftBalance = overdraftBal; // track most negative OD
        DateOnly date = req.StartDate;
        int monthsSimulated = 0;
        DateOnly monthStart = new(date.Year, date.Month, 1);

        while (monthsSimulated < req.MaxMonths && mortgagePrincipal > 0)
        {
            int daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);

            // monthly accumulators (used only when MonthlySummaryOnly == true)
            decimal m_income = 0m, m_expense = 0m, m_mortPmt = 0m, m_sweep = 0m;
            decimal odInterestAtMonthStart = totalOdInterest;

            for (int day = date.Day; day <= daysInMonth; day++)
            {
                DateOnly d = new(date.Year, date.Month, day);
                LoanScheduleEntry dailyResult = SimulateDay(
                    d, day, req,
                    monthlyPmt, mortDailyRate, odDailyRate,
                    ref mortgagePrincipal, ref overdraftBal,
                    ref monthInterestBucket,
                    ref totalMortInterest, ref totalOdInterest
                );

                maxOverdraftBalance = Math.Min(maxOverdraftBalance, overdraftBal);

                if (req.MonthlySummaryOnly)
                {
                    // accumulate monthly aggregates
                    m_income += dailyResult.IncomeApplied;
                    m_expense += dailyResult.ExpenseApplied;
                    m_mortPmt += dailyResult.MortgagePayment;
                    m_sweep += dailyResult.ExtraSweepToMortgage;
                }
                else
                {
                    // original daily behavior
                    schedule.Add(dailyResult);
                }
            }

            if (req.MonthlySummaryOnly)
            {
                // end-of-month snapshot values
                decimal monthMortInterest = monthInterestBucket; // bucket holds current month's interest
                decimal monthOdInterest = totalOdInterest - odInterestAtMonthStart; // delta this month

                var monthEntry = new LoanScheduleEntry(
                    new DateOnly(date.Year, date.Month, 1),
                    Math.Round(mortgagePrincipal, 2),
                    Math.Round(monthMortInterest, 2),
                    Math.Round(overdraftBal, 2),
                    Math.Round(monthOdInterest, 2),
                    Math.Round(m_mortPmt, 2),
                    Math.Round(m_sweep, 2),
                    Math.Round(m_income, 2),
                    Math.Round(m_expense, 2)
                );
                schedule.Add(monthEntry);
            }

            monthsSimulated++;
            monthStart = monthStart.AddMonths(1);
            date = monthStart;
        }

        // --- Baseline comparison (no overdraft strategy) ---
        var (baselineMonths, baselineInterest) =
            RunBaselineExact(mortgage.Principal, req.MortgageAprPercent, monthlyPmt, req.MaxMonths);

        // Build final result (+ insights)
        return new SimulationResultDto
        {
            StartingMortgagePrincipal = req.MortgagePrincipal,
            FinalMortgagePrincipal = Math.Round(mortgagePrincipal, 2),
            MonthsSimulated = monthsSimulated,
            TotalMortgageInterestPaid = Math.Round(totalMortInterest, 2),
            TotalOverdraftInterestPaid = Math.Round(totalOdInterest, 2),
            DailySchedule = schedule, // daily or monthly, based on flag

            BaselineMonths = baselineMonths,
            BaselineInterestPaid = Math.Round(baselineInterest, 2),
            MonthsSaved = Math.Max(0, baselineMonths - monthsSimulated),
            InterestSaved = Math.Round(baselineInterest - totalMortInterest, 2),
            NetBenefit = Math.Round((baselineInterest - totalMortInterest) - Math.Abs(totalOdInterest), 2),
            MaxOverdraftBalance = Math.Round(maxOverdraftBalance, 2)
        };
    }

    /// <summary>
    /// Exact amortization baseline (uses monthly rate)
    /// </summary>
    /// <param name="principal"></param>
    /// <param name="aprPercent"></param>
    /// <param name="monthlyPayment"></param>
    /// <param name="maxMonths"></param>
    /// <returns></returns>
    private static (int months, decimal totalInterest) RunBaselineExact(
        decimal principal, double aprPercent, decimal monthlyPayment, int maxMonths)
    {
        double monthlyRate = aprPercent / 100.0 / 12.0;
        decimal p = principal;
        decimal totalInterest = 0m;
        int months = 0;

        while (months < maxMonths && p > 0)
        {
            decimal interest = p * (decimal)monthlyRate;

            // If final month: pay exactly what's left
            if (monthlyPayment >= p + interest)
            {
                totalInterest += interest;
                p = 0;
                months++;
                break;
            }

            totalInterest += interest;
            decimal principalReduction = monthlyPayment - interest;
            p -= principalReduction;

            months++;
        }

        return (months, totalInterest);
    }

    /// <summary>
    /// Creates a Mortgage object based on the simulation request.
    /// This encapsulates the mortgage details needed for the simulation.
    /// </summary>
    /// <param name="req"></param>
    /// <returns></returns>
    private static Mortgage CreateMortgage(SimulationRequestDto req) =>
        new()
        {
            Principal = req.MortgagePrincipal,
            AnnualInterestRatePercent = req.MortgageAprPercent,
            RemainingYears = req.MortgageYearsRemaining
        };

    /// <summary>
    /// Applies the initial overdraft advance to the mortgage principal.
    /// </summary>
    /// <param name="req"></param>
    /// <param name="mortgage"></param>
    /// <returns></returns>
    private static decimal ApplyOverdraftAdvance(SimulationRequestDto req, Mortgage mortgage)
    {
        decimal principal = mortgage.Principal - req.OverdraftInitialAdvance;
        return principal < 0 ? 0 : principal;
    }

    /// <summary>
    /// Simulates a single day of the mortgage and overdraft schedule.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="day"></param>
    /// <param name="req"></param>
    /// <param name="monthlyPmt"></param>
    /// <param name="mortDailyRate"></param>
    /// <param name="odDailyRate"></param>
    /// <param name="mortgagePrincipal"></param>
    /// <param name="overdraftBal"></param>
    /// <param name="monthInterestBucket"></param>
    /// <param name="totalMortInterest"></param>
    /// <param name="totalOdInterest"></param>
    /// <returns></returns>
    private LoanScheduleEntry SimulateDay(
        DateOnly d, int day, SimulationRequestDto req,
        decimal monthlyPmt, double mortDailyRate, double odDailyRate,
        ref decimal mortgagePrincipal, ref decimal overdraftBal,
        ref decimal monthInterestBucket,
        ref decimal totalMortInterest, ref decimal totalOdInterest)
    {
        decimal incomeApplied = 0, expenseApplied = 0, mortPmtApplied = 0, extraSweep = 0;

        // 1) Income
        if (day == req.IncomeDay)
        {
            overdraftBal += req.MonthlyIncome;
            incomeApplied = req.MonthlyIncome;
        }

        // 2) Mortgage payment
        if (day == req.IncomeDay && mortgagePrincipal > 0)
        {
            (mortgagePrincipal, overdraftBal, mortPmtApplied, monthInterestBucket) =
                ApplyMortgagePayment(mortgagePrincipal, overdraftBal, monthlyPmt, monthInterestBucket);
        }

        // 3) Expenses
        if (day == req.ExpenseDay)
        {
            overdraftBal -= req.MonthlyExpenses;
            expenseApplied = req.MonthlyExpenses;
        }

        // 4) Daily interest accrual
        (monthInterestBucket, totalMortInterest) =
            AccrueMortgageInterest(mortgagePrincipal, mortDailyRate, monthInterestBucket, totalMortInterest);

        (overdraftBal, totalOdInterest) =
            AccrueOverdraftInterest(overdraftBal, odDailyRate, totalOdInterest);

        // 5) Optional sweep
        if (req.SweepSurplusToMortgage && overdraftBal > 0 && mortgagePrincipal > 0)
        {
            (mortgagePrincipal, overdraftBal, extraSweep) = SweepToMortgage(mortgagePrincipal, overdraftBal);
        }

        return new LoanScheduleEntry(
            d,
            Math.Round(mortgagePrincipal, 2),
            Math.Round(monthInterestBucket, 2),
            Math.Round(overdraftBal, 2),
            Math.Round(overdraftBal, 2), // you may want overdraft del separately
            Math.Round(mortPmtApplied, 2),
            Math.Round(extraSweep, 2),
            Math.Round(incomeApplied, 2),
            Math.Round(expenseApplied, 2)
        );
    }

    /// <summary>
    /// Applies the mortgage payment to the mortgage principal and overdraft balance.
    /// </summary>
    /// <param name="mortgagePrincipal"></param>
    /// <param name="overdraftBal"></param>
    /// <param name="monthlyPmt"></param>
    /// <param name="monthInterestBucket"></param>
    /// <returns></returns>
    private static (decimal, decimal, decimal, decimal) ApplyMortgagePayment(
        decimal mortgagePrincipal, decimal overdraftBal, decimal monthlyPmt, decimal monthInterestBucket)
    {
        if (monthInterestBucket > 0)
        {
            mortgagePrincipal += monthInterestBucket;
            monthInterestBucket = 0m;
        }

        if (monthlyPmt > 0)
        {
            overdraftBal -= monthlyPmt;
            mortgagePrincipal -= monthlyPmt;
            if (mortgagePrincipal < 0) mortgagePrincipal = 0;
        }

        return (mortgagePrincipal, overdraftBal, monthlyPmt, monthInterestBucket);
    }

    /// <summary>
    /// Accrues interest on the mortgage principal for the current day.
    /// </summary>
    /// <param name="mortgagePrincipal"></param>
    /// <param name="dailyRate"></param>
    /// <param name="monthInterestBucket"></param>
    /// <param name="totalInterest"></param>
    /// <returns></returns>
    private static (decimal, decimal) AccrueMortgageInterest(
        decimal mortgagePrincipal, double dailyRate, decimal monthInterestBucket, decimal totalInterest)
    {
        if (mortgagePrincipal > 0)
        {
            decimal interest = mortgagePrincipal * (decimal)dailyRate;
            monthInterestBucket += interest;
            totalInterest += interest;
        }
        return (monthInterestBucket, totalInterest);
    }

    /// <summary>
    /// Accrues interest on the overdraft balance for the current day.
    /// </summary>
    /// <param name="overdraftBal"></param>
    /// <param name="dailyRate"></param>
    /// <param name="totalInterest"></param>
    /// <returns></returns>
    private (decimal, decimal) AccrueOverdraftInterest(
        decimal overdraftBal, double dailyRate, decimal totalInterest)
    {
        decimal prev = overdraftBal;
        overdraftBal = _overdraft.DailyCompound(overdraftBal, dailyRate);
        if (prev < 0)
        {
            totalInterest += overdraftBal - prev;
        }
        return (overdraftBal, totalInterest);
    }

    /// <summary>
    /// Sweeps the overdraft balance to the mortgage principal.
    /// </summary>
    /// <param name="mortgagePrincipal"></param>
    /// <param name="overdraftBal"></param>
    /// <returns></returns>
    private static (decimal, decimal, decimal) SweepToMortgage(decimal mortgagePrincipal, decimal overdraftBal)
    {
        decimal sweep = overdraftBal;
        overdraftBal = 0;
        mortgagePrincipal -= sweep;
        if (mortgagePrincipal < 0)
        {
            sweep += mortgagePrincipal;
            mortgagePrincipal = 0;
        }
        return (mortgagePrincipal, overdraftBal, sweep);
    }
}