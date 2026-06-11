using DBSales.Models;
using Microsoft.EntityFrameworkCore;

namespace DBSales.Services
{
    public class ZStockService
    {
        private readonly AppDbContext _context;

        public ZStockService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<object> GetTotalWavrageAsync()
        {
            var currentMonth = DateTime.Now.ToString("MM");
            var currentYear = DateTime.Now.Year.ToString();

            var data = await _context.ZStocks
                .Where(x =>
                    x.SStock != "K" &&
                    x.MonthNo == currentMonth &&
                    x.YearNo == currentYear)
                .GroupBy(x => 1)
                .Select(g => new
                {
                    // RETAIL
                    retail = g
                        .Where(x => x.StorgeLocation.StartsWith("d1"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // HOSPITAL
                    hospital = g
                        .Where(x => x.StorgeLocation.StartsWith("h"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // COSMETICS
                    cosmetics = g
                        .Where(x => x.StorgeLocation.StartsWith("c"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // SD
                    sd = g
                        .Where(x => x.StorgeLocation.StartsWith("w"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // MAIN STORE
                    mainStore = g
                        .Where(x => x.StorgeLocation.StartsWith("m"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // RAW MATERIAL
                    rawMat = g
                        .Where(x => x.StorgeLocation.StartsWith("r"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // TENDER
                    tender = g
                        .Where(x => x.StorgeLocation.StartsWith("t"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // DAMAGE
                    damage = g
                        .Where(x => x.StorgeLocation.StartsWith("d3"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // EXPIRED STORAGE
                    expiredStorage =
                        (g.Where(x => x.StorgeLocation.StartsWith("d2"))
                          .Sum(x => (decimal?)x.WAvrage) ?? 0)
                        +
                        (g.Where(x => x.StorgeLocation.StartsWith("e"))
                          .Sum(x => (decimal?)x.WAvrage) ?? 0),

                    // NO TRADE
                    noTrade = g
                        .Where(x => x.StorgeLocation.StartsWith("i"))
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // STOCK IN TRANSIT
                    stockInTransit = g
                        .Where(x => x.StorgeLocation == " ")
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // NORMAL
                    normal =
                        (g.Where(x =>
                                x.ValuationType == "NORMAL" ||
                                x.ValuationType == " ")
                          .Sum(x => (decimal?)x.WAvrage) ?? 0),

                    // EXPIRED
                    expired = g
                        .Where(x => x.ValuationType == "EXPIRED")
                        .Sum(x => (decimal?)x.WAvrage) ?? 0,

                    // TOTAL STOCK
                    totalStock = g
                        .Sum(x => (decimal?)x.WAvrage) ?? 0
                })
                .FirstOrDefaultAsync();

            return data;
        }
    }
}