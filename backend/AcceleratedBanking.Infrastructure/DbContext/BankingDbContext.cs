namespace AcceleratedBanking.Infrastructure.DbContext;

using Microsoft.EntityFrameworkCore;

public class BankingDbContext(DbContextOptions<BankingDbContext> options) : Microsoft.EntityFrameworkCore.DbContext(options)
{
    // Define DbSets later (Users, Simulations, etc.) — not required for the core simulation
}