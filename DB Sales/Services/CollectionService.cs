using DBSales.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DBSales.Services
{
    public class CollectionService
    {
        private readonly AppDbContext _context;

        public CollectionService(AppDbContext context)
        {
            _context = context;
        }

        // ============================================
        // MAIN METHOD
        // ============================================
        public async Task<CollectionWidgetResponseDto> GetCollectionsAsync(string timeframe, DateTime date)
        {
            var (startDate, endDate) = GetDateRange(timeframe, date);

            var query = _context.ZCollection
                .AsNoTracking()
                .Where(x =>
                    x.POSTING_DATE_IN_THE_DOCUMENT.HasValue &&
                    x.POSTING_DATE_IN_THE_DOCUMENT.Value.Date >= startDate.Date &&
                    x.POSTING_DATE_IN_THE_DOCUMENT.Value.Date <= endDate.Date
                );

            // =========================
            // TOTAL
            // =========================
            var total = await query.SumAsync(x => (decimal?)x.AMOUNT_IN_BALANCE_TRANSACTION) ?? 0m;
            var details = await query
            .Where(x => (x.COLTYPE ?? "").Trim().ToLower() == "de")
            .SumAsync(x => (decimal?)x.AMOUNT_IN_BALANCE_TRANSACTION) ?? 0m;

            var cashDiscounts = await query
                .Where(x => (x.COLTYPE ?? "").Trim().ToLower() == "cd")
                .SumAsync(x => (decimal?)x.AMOUNT_IN_BALANCE_TRANSACTION) ?? 0m;

            // =========================
            // GROUP BY TYPE (Cash / Check / Transfer)
            // =========================
            var grouped = await query
                .GroupBy(x => x.COLTYPE)
                .Select(g => new
                {
                    Type = g.Key,
                    Total = g.Sum(x => x.AMOUNT_IN_BALANCE_TRANSACTION ?? 0m)
                })
                .ToListAsync();

            var cash = grouped.FirstOrDefault(x => x.Type == "cc")?.Total ?? 0m;
            var check = grouped.FirstOrDefault(x => x.Type == "ck")?.Total ?? 0m;
            var transfer = grouped.FirstOrDefault(x => x.Type == "bt")?.Total ?? 0m;

            // =========================
            // DISTRIBUTION CHANNELS
            // =========================
            var dist = await query
                .GroupBy(x => new { x.COLTYPE, x.DISTR_CHANNEL_CODE, x.DISTR_CHANNEL })
                .Select(g => new CollectionDistributionRow
                {
                    COLTYPE = g.Key.COLTYPE,
                    DISTR_CHANNEL_CODE = g.Key.DISTR_CHANNEL_CODE,
                    DISTR_CHANNEL = g.Key.DISTR_CHANNEL,
                    Total = g.Sum(x => x.AMOUNT_IN_BALANCE_TRANSACTION ?? 0m)
                })
                .ToListAsync();

            // =========================
            // RESPONSE
            // =========================
            return new CollectionWidgetResponseDto
            {
                Total = Math.Round(total, 2),
                Details = Math.Round(details, 2),
                CashDiscounts = Math.Round(cashDiscounts, 2),
                Cash = BuildDistribution("cc", dist),
                Check = BuildDistribution("ck", dist),
                Transfer = BuildDistribution("bt", dist)
            };
        }

        // ============================================
        // BUILD DISTRIBUTION
        // ============================================
        private DistributionDto BuildDistribution(string type, List<CollectionDistributionRow> data)
        {
            var filtered = data
                .Where(x => (x.COLTYPE ?? "").Trim().ToLower() == type.ToLower())
                .ToList();

            return new DistributionDto
            {
                Total = Math.Round(filtered.Sum(x => x.Total), 2),
                Channels = filtered
                    .Select(x => new ChannelDto
                    {
                        Code = x.DISTR_CHANNEL_CODE?.ToString() ?? "",
                        Name = x.DISTR_CHANNEL ?? "",
                        Value = Math.Round(x.Total, 2)
                    })
                    .OrderBy(x => x.Code)
                    .ToList()
            };
        }

        // ============================================
        // DATE LOGIC (Today / MTD / QTD / YTD)
        // ============================================
        private (DateTime start, DateTime end) GetDateRange(string timeframe, DateTime date)
        {
            return timeframe switch
            {
                "Today" => (date.Date, date.Date),

                "MTD" => (
                    new DateTime(date.Year, date.Month, 1),
                    date.Date
                ),

                "QTD" => (
                    new DateTime(date.Year, ((date.Month - 1) / 3) * 3 + 1, 1),
                    date.Date
                ),

                "YTD" => (
                    new DateTime(date.Year, 1, 1),
                    date.Date
                ),

                _ => (date.Date, date.Date)
            };
        }
    }

    // ============================================
    // HELPER CLASS
    // ============================================
    public class CollectionDistributionRow
    {
        public string? COLTYPE { get; set; }
        public int? DISTR_CHANNEL_CODE { get; set; }
        public string? DISTR_CHANNEL { get; set; }
        public decimal Total { get; set; }
    }
}