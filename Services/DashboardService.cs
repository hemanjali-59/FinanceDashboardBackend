using FinanceDashboardBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace FinanceDashboardBackend.Services
{
    public class DashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> GetSummaryAsync()
        {
            var records = await _context.FinancialRecords
                .Where(x => !x.IsDeleted)
                .ToListAsync();

            var totalIncome = records
                .Where(x => x.Type.ToLower() == "income")
                .Sum(x => x.Amount);

            var totalExpense = records
                .Where(x => x.Type.ToLower() == "expense")
                .Sum(x => x.Amount);

            var netBalance = totalIncome - totalExpense;

            var categoryWiseTotals = records
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .ToList();

            var recentActivity = records
                .OrderByDescending(x => x.Date)
                .Take(5)
                .Select(x => new
                {
                    x.Id,
                    x.Amount,
                    x.Type,
                    x.Category,
                    x.Date,
                    x.Notes
                })
                .ToList();

            var monthlyTrends = records
                .GroupBy(x => new { x.Date.Year, x.Date.Month, x.Type })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    g.Key.Type,
                    Total = g.Sum(x => x.Amount)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            return new
            {
                TotalIncome = totalIncome,
                TotalExpenses = totalExpense,
                NetBalance = netBalance,
                CategoryWiseTotals = categoryWiseTotals,
                RecentActivity = recentActivity,
                MonthlyTrends = monthlyTrends
            };
        }
    }
}