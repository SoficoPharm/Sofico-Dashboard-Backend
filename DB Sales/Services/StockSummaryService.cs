using DBSales.Models;
using Microsoft.EntityFrameworkCore;

namespace DBSales.Services
{
    public class StockSummaryService
    {
        private readonly AppDbContext _context;

        public StockSummaryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<StockSummary?> GetCurrentMonthAsync()
        {
            var month = DateTime.Now.Month;
            var year = DateTime.Now.Year;

            return await _context.StockSummaries
                .FirstOrDefaultAsync(x =>
                    x.MONTH_NO == month &&
                    x.YEAR_NO == year);
        }
    }
}