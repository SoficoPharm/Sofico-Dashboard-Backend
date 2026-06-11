using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using DBSales.DTOs;

namespace DBSales.Services
{
    public class TargetService
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;

        public TargetService(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<(decimal monthTarget, decimal dayTarget)> GetTargetAsync(
            DateTime startDate, DateTime endDateInclusive, string? branchCode)
        {
            var start = startDate.Date;
            var endExclusive = endDateInclusive.Date.AddDays(1);
            var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

            // ✅ Cache key (حسب الفترة + الفرع)
            var cacheKey = $"target:{start:yyyyMMdd}:{endExclusive:yyyyMMdd}:{bc ?? "ALL"}";

            if (_cache.TryGetValue(cacheKey, out (decimal monthTarget, decimal dayTarget) cached))
                return cached;

            // ✅ Query: فلتر Calendar first (بالـ range) => يقلل الضغط
            // ثم join على Target02 بالـ TRY_CONVERT (بدون تعديل SQL)
            IQueryable<TargetAggDto> q;

            if (bc != null)
            {
                q = _context.Set<TargetAggDto>().FromSqlInterpolated($@"
                    SELECT
                        CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                        CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
                    FROM dbo.Calendar2026 tr
                    JOIN dbo.Target02 tc
                      ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
                     AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
                    WHERE tr.[FullDate] >= {start}
                      AND tr.[FullDate] <  {endExclusive}
                      AND LTRIM(RTRIM(tc.[SOff#])) = {bc}
                ").AsNoTracking();
            }
            else
            {
                q = _context.Set<TargetAggDto>().FromSqlInterpolated($@"
                    SELECT
                        CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                        CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
                    FROM dbo.Calendar2026 tr
                    JOIN dbo.Target02 tc
                      ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
                     AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
                    WHERE tr.[FullDate] >= {start}
                      AND tr.[FullDate] <  {endExclusive}
                ").AsNoTracking();
            }

            var row = await q.FirstOrDefaultAsync();

            var result = (row?.MonthTarget ?? 0m, row?.DayTarget ?? 0m);

            // ✅ Cache لمدة قصيرة (مثلاً 10 دقائق) عشان live
            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));

            return result;
        }
    }
}
