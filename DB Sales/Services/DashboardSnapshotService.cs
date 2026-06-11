using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using DBSales.DTOs;
using DBSales.Models;

namespace DBSales.Services
{
    public class DashboardSnapshotService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DashboardSnapshotService> _logger;

        private readonly HashSet<string> _knownKeys = new();
        private readonly object _keysLock = new();

        private const string ClientsKpiPrefix = "dashboard:clients-kpi";
        private const string OursPrefix = "dashboard:ours";
        private const string StatisticsPrefix = "dashboard:statistics";
        private const string SalesPeriodPrefix = "dashboard:sales-period";
        private const string SalesByOrderPrefix = "dashboard:sales-by-order";
        private const string InvoiceByInvoicePrefix = "dashboard:invoice-by-invoice";
        private const string SalesByBranchPrefix = "dashboard:sales-by-branch";
        private const string DailySummaryPrefix = "dashboard:daily-summary";
        private const string MonthlySummaryPrefix = "dashboard:monthly-summary";
        private const string DateRangeSummaryPrefix = "dashboard:date-range-summary";
        private const string TopItemsPrefix = "dashboard:top-items";
        private const string TopVendorsPrefix = "dashboard:top-vendors";
        private const string SalesTargetChartPrefix = "dashboard:sales-target-chart";
        public DashboardSnapshotService(
            IMemoryCache memoryCache,
            IServiceScopeFactory scopeFactory,
            ILogger<DashboardSnapshotService> logger)
        {
            _memoryCache = memoryCache;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        private static string NormalizeString(string? value)
            => string.IsNullOrWhiteSpace(value) ? "null" : value.Trim().ToLowerInvariant();

        private static string NormalizeDate(DateTime? value)
            => value?.Date.ToString("yyyy-MM-dd") ?? "null";

        private static string BuildKey(
            string prefix,
            string? timeframe = null,
            DateTime? date = null,
            string? branchCode = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            int? top = null)
        {
            return string.Join("|", new[]
            {
                prefix,
                $"tf:{NormalizeString(timeframe)}",
                $"date:{NormalizeDate(date)}",
                $"branch:{NormalizeString(branchCode)}",
                $"mode:{NormalizeString(filterMode)}",
                $"month:{month?.ToString() ?? "null"}",
                $"year:{year?.ToString() ?? "null"}",
                $"from:{NormalizeDate(fromDate)}",
                $"to:{NormalizeDate(toDate)}",
                $"start:{NormalizeDate(startDate)}",
                $"end:{NormalizeDate(endDate)}",
                $"top:{top?.ToString() ?? "null"}"
            });
        }

        private static MemoryCacheEntryOptions CacheOptions()
        {
            return new MemoryCacheEntryOptions
            {
                Priority = CacheItemPriority.NeverRemove,
                SlidingExpiration = TimeSpan.FromHours(12),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            };
        }

        private async Task<T> GetOrCreateAsync<T>(string cacheKey, Func<Task<T>> factory)
        {
            lock (_keysLock)
            {
                _knownKeys.Add(cacheKey);
            }

            if (_memoryCache.TryGetValue(cacheKey, out T? cached) && cached is not null)
            {
                _logger.LogInformation("✅ Snapshot served from cache: {CacheKey}", cacheKey);
                return cached;
            }

            _logger.LogInformation("♻️ Snapshot cache miss: {CacheKey}", cacheKey);

            var value = await factory();
            _memoryCache.Set(cacheKey, value!, CacheOptions());

            return value;
        }

        private async Task ForceRefreshAsync<T>(string cacheKey, Func<Task<T>> factory)
        {
            lock (_keysLock)
            {
                _knownKeys.Add(cacheKey);
            }

            var value = await factory();
            _memoryCache.Set(cacheKey, value!, CacheOptions());

            _logger.LogInformation("♻️ Snapshot force rebuilt: {CacheKey}", cacheKey);
        }

        public void ClearAllSnapshots()
        {
            List<string> keys;

            lock (_keysLock)
            {
                keys = _knownKeys.ToList();
            }

            foreach (var key in keys)
            {
                _memoryCache.Remove(key);
                _logger.LogInformation("🧹 Removed snapshot cache: {CacheKey}", key);
            }
        }

        #region Date Helpers

        private bool TryResolveAdvancedDateRange(
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate,
            out DateTime startDate,
            out DateTime endDate,
            out string? resolvedMode,
            out string? error)
        {
            startDate = default;
            endDate = default;
            resolvedMode = null;
            error = null;

            var mode = (filterMode ?? "").Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(mode))
                return false;

            if (mode == "monthly" || mode == "month")
            {
                if (!month.HasValue || !year.HasValue)
                {
                    error = "month and year are required for monthly filter.";
                    return true;
                }

                if (month.Value < 1 || month.Value > 12)
                {
                    error = "month must be between 1 and 12.";
                    return true;
                }

                startDate = new DateTime(year.Value, month.Value, 1);
                endDate = new DateTime(year.Value, month.Value, DateTime.DaysInMonth(year.Value, month.Value));
                resolvedMode = "monthly";
                return true;
            }

            if (mode == "range")
            {
                if (!fromDate.HasValue || !toDate.HasValue)
                {
                    error = "fromDate and toDate are required for range filter.";
                    return true;
                }

                var start = fromDate.Value.Date;
                var end = toDate.Value.Date;

                if (start > end)
                {
                    var temp = start;
                    start = end;
                    end = temp;
                }

                if (start.Year != end.Year || start.Month != end.Month)
                {
                    error = "Range filter must be within the same month only.";
                    return true;
                }

                startDate = start;
                endDate = end;
                resolvedMode = "range";
                return true;
            }

            error = "Invalid filterMode. Use monthly or range.";
            return true;
        }

        private (DateTime startDate, DateTime endDate) ResolveLegacyTimeframe(
            string? timeframe,
            DateTime? date = null)
        {
            var today = DateTime.Today;
            var tf = (timeframe ?? "Today").Trim();

            if (tf.Equals("Today", StringComparison.OrdinalIgnoreCase))
            {
                var d = (date ?? today).Date;
                return (d, d);
            }

            var startDate = tf switch
            {
                "MTD" => new DateTime(today.Year, today.Month, 1),
                "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
                "YTD" => new DateTime(today.Year, 1, 1),
                _ => today
            };

            return (startDate, today);
        }

        private (DateTime startDate, DateTime endDate, string? resolvedMode, bool hasAdvanced, string? error)
            ResolveDates(
                string? timeframe,
                DateTime? date,
                string? filterMode,
                int? month,
                int? year,
                DateTime? fromDate,
                DateTime? toDate)
        {
            DateTime startDate;
            DateTime endDate;
            string? resolvedMode;

            var hasAdvanced = TryResolveAdvancedDateRange(
                filterMode, month, year, fromDate, toDate,
                out startDate, out endDate, out resolvedMode, out var error);

            if (!hasAdvanced)
            {
                var range = ResolveLegacyTimeframe(timeframe, date);
                startDate = range.startDate;
                endDate = range.endDate;
                resolvedMode = null;
            }

            return (startDate, endDate, resolvedMode, hasAdvanced, error);
        }

        private IQueryable<ZVA05Entity> ApplyDateAndBranchFilter(
            IQueryable<ZVA05Entity> query,
            DateTime startDate,
            DateTime endDate,
            string? branchCode = null)
        {
            var start = startDate.Date;
            var endExclusive = endDate.Date.AddDays(1);

            query = query.Where(x =>
                x.VbrkErdat.HasValue &&
                x.VbrkErdat.Value >= start &&
                x.VbrkErdat.Value < endExclusive);

            if (!string.IsNullOrWhiteSpace(branchCode))
            {
                var bc = branchCode.Trim();
                query = query.Where(x => (x.Vkbur ?? "").Trim() == bc);
            }

            return query;
        }

        #endregion

        #region Public Cached Methods

        public Task<object> GetClientsKpiAsync(
            string? timeframe = "Today",
            DateTime? date = null,
            string? branchCode = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(ClientsKpiPrefix, timeframe, date, branchCode, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildClientsKpiAsync(timeframe, date, branchCode, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetOursAsync(
            string? timeframe = "Today",
            DateTime? date = null,
            string? branchCode = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(OursPrefix, timeframe, date, branchCode, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildOursAsync(timeframe, date, branchCode, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetStatisticsAsync(
            string timeframe = "Today",
            DateTime? date = null,
            string? branchCode = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(StatisticsPrefix, timeframe, date, branchCode, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildStatisticsAsync(timeframe, date, branchCode, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetSalesPeriodAsync(
            string timeframe = "Today",
            DateTime? date = null,
            string? branchCode = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(SalesPeriodPrefix, timeframe, date, branchCode, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildSalesPeriodAsync(timeframe, date, branchCode, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetSalesByOrderAsync(
            DateTime? date = null,
            int? month = null,
            int? year = null,
            string? branchCode = null,
            string? filterMode = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(SalesByOrderPrefix, null, date, branchCode, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildSalesByOrderAsync(date, month, year, branchCode, filterMode, fromDate, toDate));
        }
        public Task<object> GetSalesTargetChartAsync(
            int? month = null,
            int? year = null,
            string? branchCode = null,
            string? filterMode = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(
                SalesTargetChartPrefix,
                null,
                null,
                branchCode,
                filterMode,
                month,
                year,
                fromDate,
                toDate);

            return GetOrCreateAsync<object>(
                key,
                () => BuildSalesTargetChartAsync(month, year, branchCode, filterMode, fromDate, toDate));
        }
        public Task<object> GetInvoiceSalesByInvoiceAsync(
            DateTime? date = null,
            string? branchCode = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(InvoiceByInvoicePrefix, null, date, branchCode, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildInvoiceSalesByInvoiceAsync(date, branchCode, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetSalesByBranchAsync(
            DateTime? date = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(SalesByBranchPrefix, null, date, null, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildSalesByBranchAsync(date, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetDailySummaryAsync(
            DateTime? date = null,
            string? branchCode = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(DailySummaryPrefix, null, date, branchCode, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildDailySummaryAsync(date, branchCode, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetMonthlySummaryAsync(
            int? year = null,
            int? month = null,
            string? branchCode = null,
            string? filterMode = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(MonthlySummaryPrefix, null, null, branchCode, filterMode, month, year, fromDate, toDate);
            return GetOrCreateAsync<object>(key, () => BuildMonthlySummaryAsync(year, month, branchCode, filterMode, fromDate, toDate));
        }

        public Task<object> GetDateRangeSummaryAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            string? branchCode = null,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(DateRangeSummaryPrefix, null, null, branchCode, filterMode, month, year, fromDate, toDate, startDate, endDate);
            return GetOrCreateAsync<object>(key, () => BuildDateRangeSummaryAsync(startDate, endDate, branchCode, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetTopItemsAsync(
            string? timeframe = "Today",
            DateTime? date = null,
            string? branchCode = null,
            int top = 10,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(TopItemsPrefix, timeframe, date, branchCode, filterMode, month, year, fromDate, toDate, top: top);
            return GetOrCreateAsync<object>(key, () => BuildTopItemsAsync(timeframe, date, branchCode, top, filterMode, month, year, fromDate, toDate));
        }

        public Task<object> GetTopVendorsAsync(
            string? timeframe = "Today",
            DateTime? date = null,
            string? branchCode = null,
            int top = 10,
            string? filterMode = null,
            int? month = null,
            int? year = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var key = BuildKey(TopVendorsPrefix, timeframe, date, branchCode, filterMode, month, year, fromDate, toDate, top: top);
            return GetOrCreateAsync<object>(key, () => BuildTopVendorsAsync(timeframe, date, branchCode, top, filterMode, month, year, fromDate, toDate));
        }

        public async Task WarmDefaultSnapshotsAsync()
        {
            _logger.LogInformation("🔥 Warming default dashboard snapshots...");

            await GetClientsKpiAsync("Today");
            await GetOursAsync("Today");
            await GetStatisticsAsync("Today");
            await GetSalesPeriodAsync("Today");
            await GetDailySummaryAsync(DateTime.Today);
            await GetTopItemsAsync("Today", top: 10);
            await GetTopVendorsAsync("Today", top: 10);

            _logger.LogInformation("✅ Default dashboard snapshots warmed");
        }

        public async Task RebuildDefaultSnapshotsAsync()
        {
            _logger.LogInformation("🔥 Rebuilding default dashboard snapshots...");

            await ForceRefreshAsync<object>(
                BuildKey(ClientsKpiPrefix, "Today"),
                () => BuildClientsKpiAsync("Today", null, null, null, null, null, null, null));

            await ForceRefreshAsync<object>(
                BuildKey(OursPrefix, "Today"),
                () => BuildOursAsync("Today", null, null, null, null, null, null, null));

            await ForceRefreshAsync<object>(
                BuildKey(StatisticsPrefix, "Today"),
                () => BuildStatisticsAsync("Today", null, null, null, null, null, null, null));

            await ForceRefreshAsync<object>(
                BuildKey(SalesPeriodPrefix, "Today"),
                () => BuildSalesPeriodAsync("Today", null, null, null, null, null, null, null));

            await ForceRefreshAsync<object>(
                BuildKey(DailySummaryPrefix, null, DateTime.Today),
                () => BuildDailySummaryAsync(DateTime.Today, null, null, null, null, null, null));

            await ForceRefreshAsync<object>(
      BuildKey(TopItemsPrefix, timeframe: "Today", top: 10),
      () => BuildTopItemsAsync("Today", null, null, 10, null, null, null, null, null));

            await ForceRefreshAsync<object>(
                BuildKey(TopVendorsPrefix, timeframe: "Today", top: 10),
                () => BuildTopVendorsAsync("Today", null, null, 10, null, null, null, null, null));
            _logger.LogInformation("✅ Default dashboard snapshots rebuilt");
        }

        #endregion

        #region Builders

        private async Task<object> BuildClientsKpiAsync(
            string? timeframe,
            DateTime? date,
            string? branchCode,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var (startDate, endDate, resolvedMode, hasAdvanced, error) =
                ResolveDates(timeframe, date, filterMode, month, year, fromDate, toDate);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            var start = startDate.Date;
            var endExclusive = endDate.Date.AddDays(1);

            var allCustomers = await context.SoficoCosmetics
                .AsNoTracking()
                .Where(x => x.Customer != null && x.Customer != "")
                .Select(x => x.Customer.Trim())
                .Distinct()
                .CountAsync();

            IQueryable<string> activeQuery = context.ZVA05Data
                .AsNoTracking()
                .Where(x =>
                    x.Kunnr != null &&
                    x.Kunnr != "" &&
                    x.VbrkVbeln != null &&
                    x.VbrkErdat.HasValue &&
                    x.VbrkErdat.Value >= start &&
                    x.VbrkErdat.Value < endExclusive)
                .Select(x => x.Kunnr!.Trim())
                .Distinct();

            if (!string.IsNullOrWhiteSpace(branchCode))
            {
                var bc = branchCode.Trim();
                activeQuery = context.ZVA05Data
                    .AsNoTracking()
                    .Where(x =>
                        x.Kunnr != null &&
                        x.Kunnr != "" &&
                        x.VbrkVbeln != null &&
                        x.VbrkErdat.HasValue &&
                        x.VbrkErdat.Value >= start &&
                        x.VbrkErdat.Value < endExclusive &&
                        (x.Vkbur ?? "").Trim() == bc)
                    .Select(x => x.Kunnr!.Trim())
                    .Distinct();
            }

            var activeCustomers = await activeQuery.CountAsync();
            var inactiveCustomers = Math.Max(0, allCustomers - activeCustomers);

            var activePct = allCustomers == 0
                ? 0m
                : Math.Round((activeCustomers * 100m) / allCustomers, 2);

            return new
            {
                success = true,
                timeframe,
                filterMode = resolvedMode,
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                data = new
                {
                    all = allCustomers,
                    active = activeCustomers,
                    inactive = inactiveCustomers,
                    activePct
                }
            };
        }

        private async Task<object> BuildOursAsync(
          string? timeframe,
          DateTime? date,
          string? branchCode,
          string? filterMode,
          int? month,
          int? year,
          DateTime? fromDate,
          DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var (startDate, endDate, resolvedMode, hasAdvanced, error) =
                ResolveDates(timeframe, date, filterMode, month, year, fromDate, toDate);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            var codes = new[] { "MC0027", "MC0078", "MD0141", "MD0172", "MD0173", "MD0227", "MD0231" };

            static decimal SafePct(decimal part, decimal total)
                => total <= 0m ? 0m : Math.Round((part * 100m) / total, 2);

            IQueryable<ZVA05Entity> baseQ = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x =>
                        x.VbrkVbeln != null &&
                        x.VbapMatkl != null &&
                        (x.VbrpPrsfd ?? "").Trim() == "X"),
                    startDate,
                    endDate,
                    branchCode)
                .AsNoTracking();

            var retailNetTotal = await baseQ
                .Where(x => (x.Vtweg ?? "").Trim() == "10")
                .SumAsync(x => (decimal?)(x.VbrpKzwi1 ?? 0m)) ?? 0m;

            retailNetTotal = Math.Round(retailNetTotal, 2);

            var totalInvoice = await baseQ
                .SumAsync(x => (decimal?)(x.VbrpKzwi1 ?? 0m)) ?? 0m;

            totalInvoice = Math.Round(totalInvoice, 2);

            var result = new List<(string code, string name, int clients, decimal value, decimal percentage)>();

            foreach (var raw in codes)
            {
                var code = raw.Trim();
                var q = baseQ.Where(x => (x.VbapMatkl ?? "").Trim() == code);

                var nameRaw = await q
                    .Select(x => (x.T023tWgbez ?? "").Trim())
                    .Where(n => n != "")
                    .MaxAsync();

                var name = string.IsNullOrWhiteSpace(nameRaw) ? code : nameRaw;

                var clients = await q
                    .Where(x => x.Kunnr != null && x.Kunnr != "")
                    .Select(x => x.Kunnr!.Trim())
                    .Distinct()
                    .CountAsync();

                var value = await q.SumAsync(x => (decimal?)(x.VbrpKzwi1 ?? 0m)) ?? 0m;
                var roundedValue = Math.Round(value, 2);

                result.Add((code, name, clients, roundedValue, SafePct(roundedValue, totalInvoice)));
            }

            var sofilieCodes = new[] { "MD0172", "MD0173", "MD0227" };
            var sofilieQ = baseQ.Where(x => sofilieCodes.Contains((x.VbapMatkl ?? "").Trim()));

            var sofilieClients = await sofilieQ
                .Where(x => x.Kunnr != null && x.Kunnr != "")
                .Select(x => x.Kunnr!.Trim())
                .Distinct()
                .CountAsync();

            var sofilieValue = await sofilieQ.SumAsync(x => (decimal?)(x.VbrpKzwi1 ?? 0m)) ?? 0m;
            var sofilieRounded = Math.Round(sofilieValue, 2);

            result = result.Where(r => !sofilieCodes.Contains(r.code)).ToList();
            result.Add(("SOFILIE", "SOFILIE", sofilieClients, sofilieRounded, SafePct(sofilieRounded, totalInvoice)));

            var order = new[] { "MC0027", "MC0078", "MD0141", "SOFILIE", "MD0231" };

            var ordered = order
                .Select(c => result.FirstOrDefault(r => r.code == c))
                .Where(r => !string.IsNullOrEmpty(r.code))
                .Select(r => new
                {
                    code = r.code,
                    name = r.name,
                    clients = r.clients,
                    value = r.value,
                    percentage = r.percentage
                })
                .ToList();

            // ✅ Calculate totals for all items
            var totalClients = ordered.Sum(x => x.clients);
            var totalValue = ordered.Sum(x => x.value);
            var totalPercentage = ordered.Sum(x => x.percentage);

            return new
            {
                success = true,
                timeframe,
                filterMode = resolvedMode,
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                totals = new
                {
                    retailNetTotal,
                    totalInvoice
                },
                // ✅ Add totals to the response
                summary = new
                {
                    totalClients,
                    totalValue = Math.Round(totalValue, 2),
                    totalPercentage = Math.Round(totalPercentage, 2)
                },
                data = ordered
            };
        }

        private async Task<object> BuildStatisticsAsync(
            string timeframe,
            DateTime? date,
            string? branchCode,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var (startDate, endDate, resolvedMode, hasAdvanced, error) =
                ResolveDates(timeframe, date, filterMode, month, year, fromDate, toDate);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            var salesLines = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x => x.VbrkVbeln != null),
                    startDate,
                    endDate,
                    branchCode)
                .AsNoTracking();

            var invoiceLines = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x => x.VbrkVbeln != null),
                    startDate,
                    endDate,
                    branchCode)
                .AsNoTracking();

            var totalGross = await salesLines
                .SumAsync(x => (decimal?)(
                    ((x.VbrpPrsfd ?? "").Trim() == "X")
                        ? (x.VbrpKzwi1 ?? 0m)
                        : 0m
                )) ?? 0m;

            var totalSales = await salesLines
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.Netwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var totalInvoice = await invoiceLines
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var totalVendorDiscount = await invoiceLines
                .SumAsync(x => (decimal?)(
                    ((x.VbrpPrsfd ?? "").Trim() == "X")
                        ? (x.VbrpKzwi2 ?? 0m)
                        : 0m
                )) ?? 0m;

            var totalSoficoDiscount = await invoiceLines
                .SumAsync(x => (decimal?)(
                    ((x.VbrpPrsfd ?? "").Trim() == "X")
                        ? (x.VbrpKzwi4 ?? 0m)
                        : 0m
                )) ?? 0m;

            var totalDiscount = totalVendorDiscount + totalSoficoDiscount;

            static decimal Pct(decimal part, decimal total)
                => total == 0m ? 0m : Math.Round((part * 100m) / total, 2);

            async Task<(decimal gross, decimal sales, decimal bl, decimal vendorDiscount, decimal soficoDiscount, decimal totalDiscount)> SectorAsync(string vtweg)
            {
                var v = vtweg.Trim();

                var gross = await salesLines
                    .Where(x => (x.Vtweg ?? "").Trim() == v)
                    .SumAsync(x => (decimal?)(
                        ((x.VbrpPrsfd ?? "").Trim() == "X")
                            ? (x.VbrpKzwi1 ?? 0m)
                            : 0m
                    )) ?? 0m;

                var sales = await salesLines
                    .Where(x => (x.Vtweg ?? "").Trim() == v)
                    .GroupBy(x => x.VbrkVbeln!)
                    .Select(g => g.Max(x => x.Netwr ?? 0m))
                    .SumAsync(x => (decimal?)x) ?? 0m;

                var bl = await invoiceLines
                    .Where(x => (x.Vtweg ?? "").Trim() == v)
                    .GroupBy(x => x.VbrkVbeln!)
                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
                    .SumAsync(x => (decimal?)x) ?? 0m;

                var vendorDiscount = await invoiceLines
                    .Where(x => (x.Vtweg ?? "").Trim() == v)
                    .SumAsync(x => (decimal?)(
                        ((x.VbrpPrsfd ?? "").Trim() == "X")
                            ? (x.VbrpKzwi2 ?? 0m)
                            : 0m
                    )) ?? 0m;

                var soficoDiscount = await invoiceLines
                    .Where(x => (x.Vtweg ?? "").Trim() == v)
                    .SumAsync(x => (decimal?)(
                        ((x.VbrpPrsfd ?? "").Trim() == "X")
                            ? (x.VbrpKzwi4 ?? 0m)
                            : 0m
                    )) ?? 0m;

                var td = vendorDiscount + soficoDiscount;
                return (gross, sales, bl, vendorDiscount, soficoDiscount, td);
            }

            var retail = await SectorAsync("10");
            var hospital = await SectorAsync("20");
            var cosmetics = await SectorAsync("30");
            var sd = await SectorAsync("40");
            var tender = await SectorAsync("50");
            var clinic = await SectorAsync("70");

            decimal R(decimal x) => Math.Round(x, 2);

            return new
            {
                success = true,
                timeframe,
                filterMode = resolvedMode,
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                data = new
                {
                    retail = new { gross = R(retail.gross), sales = R(retail.sales), bl = R(retail.bl), vendorDiscount = R(retail.vendorDiscount), soficoDiscount = R(retail.soficoDiscount), totalDiscount = R(retail.totalDiscount) },
                    sd = new { gross = R(sd.gross), sales = R(sd.sales), bl = R(sd.bl), vendorDiscount = R(sd.vendorDiscount), soficoDiscount = R(sd.soficoDiscount), totalDiscount = R(sd.totalDiscount) },
                    cosmetics = new { gross = R(cosmetics.gross), sales = R(cosmetics.sales), bl = R(cosmetics.bl), vendorDiscount = R(cosmetics.vendorDiscount), soficoDiscount = R(cosmetics.soficoDiscount), totalDiscount = R(cosmetics.totalDiscount) },
                    hospital = new { gross = R(hospital.gross), sales = R(hospital.sales), bl = R(hospital.bl), vendorDiscount = R(hospital.vendorDiscount), soficoDiscount = R(hospital.soficoDiscount), totalDiscount = R(hospital.totalDiscount) },
                    tender = new { gross = R(tender.gross), sales = R(tender.sales), bl = R(tender.bl), vendorDiscount = R(tender.vendorDiscount), soficoDiscount = R(tender.soficoDiscount), totalDiscount = R(tender.totalDiscount) },
                    clinic = new { gross = R(clinic.gross), sales = R(clinic.sales), bl = R(clinic.bl), vendorDiscount = R(clinic.vendorDiscount), soficoDiscount = R(clinic.soficoDiscount), totalDiscount = R(clinic.totalDiscount) },

                    retailPct = new { gross = Pct(retail.gross, totalGross), sales = Pct(retail.sales, totalSales), bl = Pct(retail.bl, totalInvoice), vendorDiscount = Pct(retail.vendorDiscount, retail.gross), soficoDiscount = Pct(retail.soficoDiscount, retail.gross), totalDiscount = Pct(retail.totalDiscount, retail.gross) },
                    sdPct = new { gross = Pct(sd.gross, totalGross), sales = Pct(sd.sales, totalSales), bl = Pct(sd.bl, totalInvoice), vendorDiscount = Pct(sd.vendorDiscount, sd.gross), soficoDiscount = Pct(sd.soficoDiscount, sd.gross), totalDiscount = Pct(sd.totalDiscount, sd.gross) },
                    cosmeticsPct = new { gross = Pct(cosmetics.gross, totalGross), sales = Pct(cosmetics.sales, totalSales), bl = Pct(cosmetics.bl, totalInvoice), vendorDiscount = Pct(cosmetics.vendorDiscount, cosmetics.gross), soficoDiscount = Pct(cosmetics.soficoDiscount, cosmetics.gross), totalDiscount = Pct(cosmetics.totalDiscount, cosmetics.gross) },
                    hospitalPct = new { gross = Pct(hospital.gross, totalGross), sales = Pct(hospital.sales, totalSales), bl = Pct(hospital.bl, totalInvoice), vendorDiscount = Pct(hospital.vendorDiscount, hospital.gross), soficoDiscount = Pct(hospital.soficoDiscount, hospital.gross), totalDiscount = Pct(hospital.totalDiscount, hospital.gross) },
                    tenderPct = new { gross = Pct(tender.gross, totalGross), sales = Pct(tender.sales, totalSales), bl = Pct(tender.bl, totalInvoice), vendorDiscount = Pct(tender.vendorDiscount, tender.gross), soficoDiscount = Pct(tender.soficoDiscount, tender.gross), totalDiscount = Pct(tender.totalDiscount, tender.gross) },
                    clinicPct = new { gross = Pct(clinic.gross, totalGross), sales = Pct(clinic.sales, totalSales), bl = Pct(clinic.bl, totalInvoice), vendorDiscount = Pct(clinic.vendorDiscount, clinic.gross), soficoDiscount = Pct(clinic.soficoDiscount, clinic.gross), totalDiscount = Pct(clinic.totalDiscount, clinic.gross) },

                    totals = new
                    {
                        totalGross = R(totalGross),
                        totalSales = R(totalSales),
                        totalInvoice = R(totalInvoice),
                        totalVendorDiscount = R(totalVendorDiscount),
                        totalSoficoDiscount = R(totalSoficoDiscount),
                        totalDiscount = R(totalDiscount)
                    }
                }
            };
        }

        private async Task<(decimal retail, decimal hospital, decimal cosmetics)> GetSectorTargetsAsync(
            AppDbContext context,
            DateTime startDate,
            DateTime endDate,
            string? branchCode,
            bool hasAdvanced,
            string? resolvedMode,
            string? timeframe)
        {
            var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

            async Task<decimal> GetSectorMonthTargetSumAsync(string dchl, DateTime from, DateTime to, string? bc2)
            {
                var startYM = from.Year * 100 + from.Month;
                var endYM = to.Year * 100 + to.Month;

                IQueryable<Target02Entity> q = context.Target02
                    .FromSqlInterpolated($@"
                        SELECT *
                        FROM dbo.Target02
                        WHERE
                            (
                                TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
                                + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
                            ) BETWEEN {startYM} AND {endYM}
                            AND LTRIM(RTRIM([DChl])) = {dchl}
                    ")
                    .AsNoTracking();

                if (bc2 != null)
                    q = q.Where(x => (x.SOff ?? "").Trim() == bc2);

                return await q.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
            }

            async Task<decimal> GetSectorDayRangeTargetAsync(string dchl, DateTime from, DateTime to, string? bc2)
            {
                IQueryable<DayTargetDto> q;

                if (bc2 != null)
                {
                    q = context.Set<DayTargetDto>().FromSqlInterpolated($@"
                        SELECT
                            CAST({to.Date} AS date) AS FullDate,
                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                            CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget,
                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres
                        FROM dbo.Calendar2026 tr
                        JOIN dbo.Target02 tc
                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
                        WHERE tr.[FullDate] >= {from.Date}
                          AND tr.[FullDate] <= {to.Date}
                          AND LTRIM(RTRIM(tc.[DChl])) = {dchl}
                          AND LTRIM(RTRIM(tc.[SOff#])) = {bc2}
                    ").AsNoTracking();
                }
                else
                {
                    q = context.Set<DayTargetDto>().FromSqlInterpolated($@"
                        SELECT
                            CAST({to.Date} AS date) AS FullDate,
                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                            CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget,
                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres
                        FROM dbo.Calendar2026 tr
                        JOIN dbo.Target02 tc
                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
                        WHERE tr.[FullDate] >= {from.Date}
                          AND tr.[FullDate] <= {to.Date}
                          AND LTRIM(RTRIM(tc.[DChl])) = {dchl}
                    ").AsNoTracking();
                }

                var row = await q.FirstOrDefaultAsync();
                return row?.DayTarget ?? 0m;
            }

            decimal retail = 0m;
            decimal hospital = 0m;
            decimal cosmetics = 0m;

            if (hasAdvanced)
            {
                if (resolvedMode == "monthly")
                {
                    retail = await GetSectorMonthTargetSumAsync("10", startDate, endDate, bc);
                    hospital = await GetSectorMonthTargetSumAsync("20", startDate, endDate, bc);
                    cosmetics = await GetSectorMonthTargetSumAsync("30", startDate, endDate, bc);
                }
                else if (resolvedMode == "range")
                {
                    retail = await GetSectorDayRangeTargetAsync("10", startDate, endDate, bc);
                    hospital = await GetSectorDayRangeTargetAsync("20", startDate, endDate, bc);
                    cosmetics = await GetSectorDayRangeTargetAsync("30", startDate, endDate, bc);
                }
            }
            else
            {
                var tf = (timeframe ?? "").Trim().ToUpperInvariant();

                if (tf == "TODAY")
                {
                    retail = await GetSectorDayRangeTargetAsync("10", startDate, endDate, bc);
                    hospital = await GetSectorDayRangeTargetAsync("20", startDate, endDate, bc);
                    cosmetics = await GetSectorDayRangeTargetAsync("30", startDate, endDate, bc);
                }
                else
                {
                    retail = await GetSectorMonthTargetSumAsync("10", startDate, endDate, bc);
                    hospital = await GetSectorMonthTargetSumAsync("20", startDate, endDate, bc);
                    cosmetics = await GetSectorMonthTargetSumAsync("30", startDate, endDate, bc);
                }
            }

            return (retail, hospital, cosmetics);
        }

        private async Task<object> BuildSalesPeriodAsync(
            string timeframe,
            DateTime? date,
            string? branchCode,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var targetService = scope.ServiceProvider.GetRequiredService<TargetService>();

            var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

            var (startDate, endDate, resolvedMode, hasAdvanced, error) =
                ResolveDates(timeframe, date, filterMode, month, year, fromDate, toDate);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            static decimal SafePct(decimal part, decimal total)
                => total == 0 ? 0 : Math.Round((part * 100m) / total, 2);

            IQueryable<ZVA05Entity> salesLines = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x => x.VbrkVbeln != null),
                    startDate,
                    endDate,
                    bc)
                .AsNoTracking();

            var totalSales = await salesLines
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.Netwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var orderCount = await salesLines
                .Select(x => x.VbrkVbeln!)
                .Distinct()
                .CountAsync();

            IQueryable<ZVA05Entity> invoiceBase = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x => x.VbrkVbeln != null),
                    startDate,
                    endDate,
                    bc)
                .AsNoTracking();

            var invoiceTotalSales = await invoiceBase
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var invoiceCount = await invoiceBase
                .Select(x => x.VbrkVbeln!)
                .Distinct()
                .CountAsync();

            var grossSales = await salesLines
                .SumAsync(x => (decimal?)(
                    ((x.VbrpPrsfd ?? "").Trim() == "X")
                        ? (x.VbrpKzwi1 ?? 0m)
                        : 0m
                )) ?? 0m;

            var subTotalVendor = await invoiceBase
                .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi2 ?? 0m) : 0m)) ?? 0m;

            var subTotalSofico = await invoiceBase
                .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi4 ?? 0m) : 0m)) ?? 0m;

            var totalDiscount = await invoiceBase
                .SumAsync(x => (decimal?)(
                    ((x.VbrpPrsfd ?? "").Trim() == "X")
                        ? ((x.VbrpKzwi2 ?? 0m) + (x.VbrpKzwi4 ?? 0m))
                        : 0m
                )) ?? 0m;

            var discountPercentage = SafePct(Math.Abs(totalDiscount), invoiceTotalSales);

            var normalReturnValue = await invoiceBase
                .Where(x => (x.Vbtyp ?? "").Trim() == "H")
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var normalReturnAbs = Math.Abs(normalReturnValue);
            var normalReturnPercentage = SafePct(normalReturnAbs, invoiceTotalSales);

            var expiredDocumentTypes = new[] { "ZR06", "ZR07", "ZR13", "ZR14" };

            var expiredReturnValue = await invoiceBase
                .Where(x => (x.Vbtyp ?? "").Trim() == "H"
                            && x.Auart != null
                            && expiredDocumentTypes.Contains(x.Auart.Trim()))
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var expiredReturnAbs = Math.Abs(expiredReturnValue);
            var expiredReturnPctFromInvoice = SafePct(expiredReturnAbs, invoiceTotalSales);

            decimal dayTarget = 0m;
            decimal monthTarget = 0m;
            decimal target = 0m;

            if (hasAdvanced)
            {
                if (resolvedMode == "monthly")
                {
                    var startYM = startDate.Year * 100 + startDate.Month;
                    var endYM = endDate.Year * 100 + endDate.Month;

                    var targetRows = context.Target02
                        .FromSqlInterpolated($@"
                        SELECT *
                        FROM dbo.Target02
                        WHERE
                            (
                                TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
                                + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
                            ) BETWEEN {startYM} AND {endYM}
                    ")
                        .AsNoTracking();

                    if (bc != null)
                        targetRows = targetRows.Where(t => (t.SOff ?? "").Trim() == bc);

                    monthTarget = await targetRows.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
                    dayTarget = 0m;
                    target = monthTarget;
                }
                else if (resolvedMode == "range")
                {
                    var targetResult = await targetService.GetTargetAsync(startDate, endDate, bc);
                    monthTarget = Math.Round(targetResult.monthTarget, 2);
                    dayTarget = Math.Round(targetResult.dayTarget, 2);
                    target = dayTarget;
                }
            }
            else
            {
                var tf = (timeframe ?? "").Trim().ToUpperInvariant();

                if (tf == "TODAY")
                {
                    IQueryable<DayTargetDto> q;
                    var start = startDate.Date;

                    if (bc != null)
                    {
                        q = context.Set<DayTargetDto>().FromSqlInterpolated($@"
                        SELECT
                            CAST({start} AS date) AS FullDate,
                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
                            CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
                        FROM dbo.Calendar2026 tr
                        JOIN dbo.Target02 tc
                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
                        WHERE tr.[FullDate] = {start}
                          AND LTRIM(RTRIM(tc.[SOff#])) = {bc}
                    ").AsNoTracking();
                    }
                    else
                    {
                        q = context.Set<DayTargetDto>().FromSqlInterpolated($@"
                        SELECT
                            CAST({start} AS date) AS FullDate,
                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
                            CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
                        FROM dbo.Calendar2026 tr
                        JOIN dbo.Target02 tc
                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
                        WHERE tr.[FullDate] = {start}
                    ").AsNoTracking();
                    }

                    var row = await q.FirstOrDefaultAsync();
                    dayTarget = row?.DayTarget ?? 0m;
                    monthTarget = row?.MonthTarget ?? 0m;
                    target = dayTarget;
                }
                else
                {
                    var startYM = startDate.Year * 100 + startDate.Month;
                    var endYM = endDate.Year * 100 + endDate.Month;

                    var targetRows = context.Target02
                        .FromSqlInterpolated($@"
                        SELECT *
                        FROM dbo.Target02
                        WHERE
                            (
                                TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
                                + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
                            ) BETWEEN {startYM} AND {endYM}
                    ")
                        .AsNoTracking();

                    if (bc != null)
                        targetRows = targetRows.Where(t => (t.SOff ?? "").Trim() == bc);

                    monthTarget = await targetRows.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
                    target = monthTarget;
                }
            }

            var sectorTargets = await GetSectorTargetsAsync(
                context,
                startDate,
                endDate,
                bc,
                hasAdvanced,
                resolvedMode,
                timeframe);

            var targetRetail = Math.Round(sectorTargets.retail, 2);
            var targetHospital = Math.Round(sectorTargets.hospital, 2);
            var targetCosmetics = Math.Round(sectorTargets.cosmetics, 2);

            var retailActual = await invoiceBase
                .Where(x => (x.Vtweg ?? "").Trim() == "10")
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var hospitalActual = await invoiceBase
                .Where(x => (x.Vtweg ?? "").Trim() == "20")
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var cosmeticsActual = await invoiceBase
                .Where(x => (x.Vtweg ?? "").Trim() == "30")
                .GroupBy(x => x.VbrkVbeln!)
                .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
                .SumAsync(x => (decimal?)x) ?? 0m;

            var pactTargetRetail = SafePct(retailActual, targetRetail);
            var pactTargetHospital = SafePct(hospitalActual, targetHospital);
            var pactTargetCosmetics = SafePct(cosmeticsActual, targetCosmetics);

            var achievedPercentage = SafePct(invoiceTotalSales, target);
            var remaining = target - invoiceTotalSales;
            var remainingPercentage = SafePct(Math.Abs(remaining), target);

            return new
            {
                success = true,
                timeframe,
                filterMode = resolvedMode,
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode = bc,
                data = new
                {
                    orderCount,
                    invoiceCount,
                    totalSales = Math.Round(totalSales, 2),
                    grossSales = Math.Round(grossSales, 2),
                    invoicetotalSales = Math.Round(invoiceTotalSales, 2),
                    allSales = Math.Round(totalSales, 2),

                    subTotal2 = Math.Round(subTotalVendor, 2),
                    subTotal4 = Math.Round(subTotalSofico, 2),

                    totalDiscount = Math.Round(totalDiscount, 2),
                    discountPercentage,

                    @return = Math.Round(normalReturnAbs, 2),
                    returnPercentage = normalReturnPercentage,

                    expiredReturn = Math.Round(expiredReturnAbs, 2),
                    expiredReturnPctFromInvoice,

                    dayTarget = Math.Round(dayTarget, 2),
                    monthTarget = Math.Round(monthTarget, 2),
                    target = Math.Round(target, 2),

                    targetRetail = Math.Round(targetRetail, 2),
                    achievedRetailValue = Math.Round(retailActual, 2),
                    pactTargetRetail = Math.Round(pactTargetRetail, 2),

                    targetHospital = Math.Round(targetHospital, 2),
                    achievedHospitalValue = Math.Round(hospitalActual, 2),
                    pactTargetHospital = Math.Round(pactTargetHospital, 2),

                    targetCosmetics = Math.Round(targetCosmetics, 2),
                    achievedCosmeticsValue = Math.Round(cosmeticsActual, 2),
                    pactTargetCosmetics = Math.Round(pactTargetCosmetics, 2),

                    achievedPercentage = Math.Round(achievedPercentage, 2),
                    remaining = Math.Round(remaining, 2),
                    remainingPercentage = Math.Round(remainingPercentage, 2),

                    sd = 0m,
                    stp = 0m,
                    stpPercentage = 0m
                }
            };
        }

        private async Task<object> BuildSalesByOrderAsync(
            DateTime? date,
            int? month,
            int? year,
            string? branchCode,
            string? filterMode,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            IQueryable<ZVA05Entity> invoiceLines = context.ZVA05Data
                .AsNoTracking()
                .Where(x => x.VbrkErdat.HasValue && x.VbrkVbeln != null);

            DateTime startDate;
            DateTime endDate;
            string? resolvedMode;

            var hasAdvanced = TryResolveAdvancedDateRange(
                filterMode, month, year, fromDate, toDate,
                out startDate, out endDate, out resolvedMode, out var error);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            if (hasAdvanced)
            {
                invoiceLines = ApplyDateAndBranchFilter(invoiceLines, startDate, endDate, branchCode);
            }
            else
            {
                if (month.HasValue && year.HasValue)
                {
                    invoiceLines = invoiceLines.Where(x =>
                        x.VbrkErdat!.Value.Year == year.Value &&
                        x.VbrkErdat!.Value.Month == month.Value);
                }
                else
                {
                    var targetDate = (date ?? DateTime.Today).Date;
                    invoiceLines = invoiceLines.Where(x => x.VbrkErdat!.Value.Date == targetDate);
                }

                if (!string.IsNullOrWhiteSpace(branchCode))
                {
                    var bc = branchCode.Trim();
                    invoiceLines = invoiceLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
                }

                startDate = month.HasValue && year.HasValue
                    ? new DateTime(year!.Value, month!.Value, 1)
                    : (date ?? DateTime.Today).Date;

                endDate = month.HasValue && year.HasValue
                    ? new DateTime(year!.Value, month!.Value, DateTime.DaysInMonth(year.Value, month.Value))
                    : startDate;

                resolvedMode = null;
            }

            var rawResults = await invoiceLines
                .GroupBy(x => new { x.VbrkVbeln, d = x.VbrkErdat!.Value.Date })
                .Select(g => new
                {
                    vbrkVbeln = g.Key.VbrkVbeln,
                    erdatDate = g.Key.d,
                    totalInvoicePerVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
                    branchCode = g.Max(x => x.Vkbur),
                    branchName = g.Max(x => x.TvkbtBezei)
                })
                .ToListAsync();

            var results = rawResults
                .Select(x => new
                {
                    x.vbrkVbeln,
                    erdat = x.erdatDate.ToString("yyyy-MM-dd"),
                    x.totalInvoicePerVbrkVbeln,
                    x.branchCode,
                    x.branchName
                })
                .ToList();

            var totalInvoicePerDay = results.Sum(x => x.totalInvoicePerVbrkVbeln);

            var grossSalesPerDay = await invoiceLines
                .SumAsync(x => (decimal?)(
                    ((x.VbrpPrsfd ?? "").Trim() == "X")
                        ? (x.VbrpKzwi1 ?? 0m)
                        : 0m
                )) ?? 0m;

            return new
            {
                success = true,
                filterMode = resolvedMode,
                date = date?.ToString("yyyy-MM-dd"),
                month,
                year,
                fromDate = fromDate?.ToString("yyyy-MM-dd"),
                toDate = toDate?.ToString("yyyy-MM-dd"),
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                totalInvoicePerDay = Math.Round(totalInvoicePerDay, 2),
                grossSalesPerDay = Math.Round(grossSalesPerDay, 2),
                totalInvoices = results.Count,
                data = results.OrderBy(x => x.erdat).ThenByDescending(x => x.totalInvoicePerVbrkVbeln).ToList()
            };
        }

        private async Task<object> BuildSalesTargetChartAsync(
            int? month,
            int? year,
            string? branchCode,
            string? filterMode,
            DateTime? fromDate,
            DateTime? toDate)
        {
            // ✅ Monthly chart: one request for the whole year
            // /api/DataSync/chart/sales-target?year=2026
            if (!month.HasValue && year.HasValue && string.IsNullOrWhiteSpace(filterMode))
            {
                return await BuildMonthlySalesTargetChartAsync(year.Value, branchCode);
            }

            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            DateTime startDate;
            DateTime endDate;

            var mode = (filterMode ?? "").Trim().ToLowerInvariant();

            if (mode == "range")
            {
                if (!fromDate.HasValue || !toDate.HasValue)
                    return new { success = false, error = "fromDate and toDate are required." };

                startDate = fromDate.Value.Date;
                endDate = toDate.Value.Date;

                if (startDate > endDate)
                {
                    var temp = startDate;
                    startDate = endDate;
                    endDate = temp;
                }
            }
            else
            {
                if (!month.HasValue || !year.HasValue)
                    return new { success = false, error = "month and year are required." };

                startDate = new DateTime(year.Value, month.Value, 1);
                endDate = new DateTime(year.Value, month.Value, DateTime.DaysInMonth(year.Value, month.Value));
            }

            var endExclusive = endDate.AddDays(1);
            var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

            IQueryable<ZVA05Entity> invoiceLines = context.ZVA05Data
                .AsNoTracking()
                .Where(x =>
                    x.VbrkErdat.HasValue &&
                    x.VbrkVbeln != null &&
                    x.VbrkErdat.Value >= startDate &&
                    x.VbrkErdat.Value < endExclusive);

            if (bc != null)
            {
                invoiceLines = invoiceLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
            }

            var salesRows = await invoiceLines
                .GroupBy(x => new { x.VbrkVbeln, Day = x.VbrkErdat!.Value.Date })
                .Select(g => new
                {
                    Day = g.Key.Day,
                    Value = g.Max(x => x.VbrkNetwr ?? 0m)
                })
                .GroupBy(x => x.Day)
                .Select(g => new
                {
                    Date = g.Key,
                    Sales = g.Sum(x => x.Value)
                })
                .ToListAsync();

            var salesMap = salesRows.ToDictionary(x => x.Date.Date, x => x.Sales);

            List<DayTargetDto> targetRows;

            if (bc != null)
            {
                targetRows = await context.Set<DayTargetDto>().FromSqlInterpolated($@"
                    SELECT
                        CAST(tr.[FullDate] AS date) AS FullDate,
                        CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget,
                        CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                        CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])), 0) AS decimal(18,6)) AS Pres
                    FROM dbo.Calendar2026 tr
                    JOIN dbo.Target02 tc
                      ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
                     AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR]))) = tr.[YearNumber]
                    WHERE tr.[FullDate] >= {startDate}
                      AND tr.[FullDate] < {endExclusive}
                      AND LTRIM(RTRIM(tc.[SOff#])) = {bc}
                    GROUP BY tr.[FullDate]
                    ORDER BY tr.[FullDate]
                ").AsNoTracking().ToListAsync();
            }
            else
            {
                targetRows = await context.Set<DayTargetDto>().FromSqlInterpolated($@"
                    SELECT
                        CAST(tr.[FullDate] AS date) AS FullDate,
                        CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget,
                        CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                        CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])), 0) AS decimal(18,6)) AS Pres
                    FROM dbo.Calendar2026 tr
                    JOIN dbo.Target02 tc
                      ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
                     AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR]))) = tr.[YearNumber]
                    WHERE tr.[FullDate] >= {startDate}
                      AND tr.[FullDate] < {endExclusive}
                    GROUP BY tr.[FullDate]
                    ORDER BY tr.[FullDate]
                ").AsNoTracking().ToListAsync();
            }

            var targetMap = targetRows.ToDictionary(x => x.FullDate.Date, x => x.DayTarget);

            var today = DateTime.Today;
            var isCurrentMonth = today.Year == startDate.Year && today.Month == startDate.Month;
            var maxVisibleDate = isCurrentMonth ? today : endDate;

            var data = new List<object>();

            decimal totalSales = 0m;
            decimal totalTarget = 0m;

            for (var d = startDate.Date; d <= endDate.Date; d = d.AddDays(1))
            {
                var showValue = d <= maxVisibleDate;

                decimal? salesValue = showValue
                    ? Math.Round(salesMap.GetValueOrDefault(d, 0m), 2)
                    : null;

                decimal? targetValue = showValue
                    ? Math.Round(targetMap.GetValueOrDefault(d, 0m), 2)
                    : null;

                totalSales += salesValue ?? 0m;
                totalTarget += targetValue ?? 0m;

                data.Add(new
                {
                    date = d.Day.ToString(),
                    fullDate = d.ToString("yyyy-MM-dd"),
                    sales = salesValue,
                    target = targetValue
                });
            }

            var achievementPercentage = totalTarget == 0m
                ? 0m
                : Math.Round((totalSales / totalTarget) * 100m, 2);

            return new
            {
                success = true,
                period = "daily",
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode = bc,
                totalSales = Math.Round(totalSales, 2),
                totalTarget = Math.Round(totalTarget, 2),
                achievementPercentage,
                data
            };
        }

        private async Task<object> BuildMonthlySalesTargetChartAsync(int year, string? branchCode)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();
            var startDate = new DateTime(year, 1, 1);
            var endDate = new DateTime(year, 12, 31);

            IQueryable<ZVA05Entity> invoiceLines = context.ZVA05Data
                .AsNoTracking()
                .Where(x =>
                    x.VbrkErdat.HasValue &&
                    x.VbrkVbeln != null &&
                    x.VbrkErdat.Value >= startDate &&
                    x.VbrkErdat.Value < endDate.AddDays(1));

            if (bc != null)
            {
                invoiceLines = invoiceLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
            }

            // ✅ Sales per month: each invoice counted once using MAX(VbrkNetwr)
            var salesRows = await invoiceLines
                .GroupBy(x => new
                {
                    Month = x.VbrkErdat!.Value.Month,
                    Invoice = x.VbrkVbeln!
                })
                .Select(g => new
                {
                    g.Key.Month,
                    Sales = g.Max(x => x.VbrkNetwr ?? 0m)
                })
                .ToListAsync();

            var salesByMonth = salesRows
                .GroupBy(x => x.Month)
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round(g.Sum(x => x.Sales), 2)
                );

            // ✅ Target per month using raw SQL into DayTargetDto.
            // مهم: لا نستخدم Target02Entity هنا لتجنب int/string cast error.
            List<DayTargetDto> targetRows;

            if (bc != null)
            {
                targetRows = await context.Set<DayTargetDto>().FromSqlInterpolated($@"
                    SELECT
                        CAST(DATEFROMPARTS(
                            TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR]))),
                            TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))),
                            1
                        ) AS date) AS FullDate,
                        CAST(0 AS decimal(18,3)) AS DayTarget,
                        CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                        CAST(0 AS decimal(18,6)) AS Pres
                    FROM dbo.Target02 tc
                    WHERE TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR]))) = {year}
                      AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) BETWEEN 1 AND 12
                      AND LTRIM(RTRIM(tc.[SOff#])) = {bc}
                    GROUP BY
                        TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR]))),
                        TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT])))
                    ORDER BY FullDate
                ").AsNoTracking().ToListAsync();
            }
            else
            {
                targetRows = await context.Set<DayTargetDto>().FromSqlInterpolated($@"
                    SELECT
                        CAST(DATEFROMPARTS(
                            TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR]))),
                            TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))),
                            1
                        ) AS date) AS FullDate,
                        CAST(0 AS decimal(18,3)) AS DayTarget,
                        CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
                        CAST(0 AS decimal(18,6)) AS Pres
                    FROM dbo.Target02 tc
                    WHERE TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR]))) = {year}
                      AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) BETWEEN 1 AND 12
                    GROUP BY
                        TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR]))),
                        TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT])))
                    ORDER BY FullDate
                ").AsNoTracking().ToListAsync();
            }

            var targetByMonth = targetRows
                .GroupBy(x => x.FullDate.Month)
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round(g.Sum(x => x.MonthTarget), 2)
                );

            var today = DateTime.Today;
            var isCurrentYear = year == today.Year;
            var maxVisibleMonth = isCurrentYear ? today.Month : 12;

            var data = new List<object>();
            decimal totalSales = 0m;
            decimal totalTarget = 0m;

            for (var m = 1; m <= 12; m++)
            {
                decimal? salesValue = null;
                decimal? targetValue = null;

                if (m <= maxVisibleMonth)
                {
                    salesValue = salesByMonth.GetValueOrDefault(m, 0m);
                    targetValue = targetByMonth.GetValueOrDefault(m, 0m);

                    totalSales += salesValue.Value;
                    totalTarget += targetValue.Value;
                }

                data.Add(new
                {
                    date = GetMonthShortName(m),
                    month = m,
                    sales = salesValue,
                    target = targetValue
                });
            }

            var achievementPercentage = totalTarget == 0m
                ? 0m
                : Math.Round((totalSales / totalTarget) * 100m, 2);

            return new
            {
                success = true,
                period = "monthly",
                year,
                branchCode = bc,
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                totalSales = Math.Round(totalSales, 2),
                totalTarget = Math.Round(totalTarget, 2),
                achievementPercentage,
                data
            };
        }

        private static string GetMonthShortName(int month)
        {
            return month switch
            {
                1 => "Jan",
                2 => "Feb",
                3 => "Mar",
                4 => "Apr",
                5 => "May",
                6 => "Jun",
                7 => "Jul",
                8 => "Aug",
                9 => "Sep",
                10 => "Oct",
                11 => "Nov",
                12 => "Dec",
                _ => month.ToString()
            };
        }

        private async Task<object> BuildInvoiceSalesByInvoiceAsync(
            DateTime? date,
            string? branchCode,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            DateTime startDate;
            DateTime endDate;
            string? resolvedMode;

            var hasAdvanced = TryResolveAdvancedDateRange(
                filterMode, month, year, fromDate, toDate,
                out startDate, out endDate, out resolvedMode, out var error);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            if (!hasAdvanced)
            {
                startDate = (date ?? DateTime.Today).Date;
                endDate = startDate;
                resolvedMode = null;
            }

            IQueryable<ZVA05Entity> invoiceBase = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x => x.VbrkVbeln != null),
                    startDate,
                    endDate,
                    branchCode)
                .AsNoTracking();

            var rawResults = await invoiceBase
                .GroupBy(x => new { VbrkVbeln = x.VbrkVbeln!, d = x.VbrkErdat!.Value.Date })
                .Select(g => new
                {
                    vbrkVbrkVbeln = g.Key.VbrkVbeln,
                    erdatDate = g.Key.d,
                    totalSalesPerVbrkVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
                    branchCode = g.Max(x => x.Vkbur),
                    branchName = g.Max(x => x.TvkbtBezei)
                })
                .OrderBy(x => x.erdatDate)
                .ThenByDescending(x => x.totalSalesPerVbrkVbrkVbeln)
                .ToListAsync();

            var results = rawResults
                .Select(x => new
                {
                    x.vbrkVbrkVbeln,
                    VbrkErdat = x.erdatDate.ToString("yyyy-MM-dd"),
                    x.totalSalesPerVbrkVbrkVbeln,
                    x.branchCode,
                    x.branchName
                })
                .ToList();

            var totalSalesPerDay = results.Sum(x => x.totalSalesPerVbrkVbrkVbeln);

            return new
            {
                success = true,
                filterMode = resolvedMode,
                date = date?.ToString("yyyy-MM-dd"),
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                totalInvoiceSalesPerDay = Math.Round(totalSalesPerDay, 2),
                totalInvoices = results.Count,
                data = results
            };
        }

        private async Task<object> BuildSalesByBranchAsync(
            DateTime? date,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            DateTime startDate;
            DateTime endDate;
            string? resolvedMode;

            var hasAdvanced = TryResolveAdvancedDateRange(
                filterMode, month, year, fromDate, toDate,
                out startDate, out endDate, out resolvedMode, out var error);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            if (!hasAdvanced)
            {
                startDate = (date ?? DateTime.Today).Date;
                endDate = startDate;
                resolvedMode = null;
            }

            var salesLines = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x => x.VbrkVbeln != null),
                    startDate,
                    endDate)
                .AsNoTracking();

            var headersQuery = salesLines
                .GroupBy(x => new { Vkbur = x.Vkbur, Name = x.TvkbtBezei, VbrkVbeln = x.VbrkVbeln! })
                .Select(g => new
                {
                    g.Key.Vkbur,
                    BranchName = g.Key.Name,
                    VbrkVbeln = g.Key.VbrkVbeln,
                    Netwr = g.Max(x => x.Netwr ?? 0m)
                });

            var headers = await headersQuery.ToListAsync();

            var results = headers
                .GroupBy(x => new { x.Vkbur, x.BranchName })
                .Select(g => new
                {
                    branchCode = g.Key.Vkbur,
                    branchName = g.Key.BranchName,
                    totalSales = Math.Round(g.Sum(x => x.Netwr), 2),
                    orderCount = g.Select(x => x.VbrkVbeln).Distinct().Count()
                })
                .OrderByDescending(x => x.totalSales)
                .ToList();

            var totalSales = results.Sum(x => x.totalSales);

            return new
            {
                success = true,
                filterMode = resolvedMode,
                date = date?.ToString("yyyy-MM-dd"),
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                totalSales = Math.Round(totalSales, 2),
                totalBranches = results.Count,
                data = results
            };
        }

        private async Task<object> BuildSummaryDataAsync(AppDbContext context, DateTime startDate, DateTime endDate, string? branchCode = null)
        {
            var salesLines = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x => x.VbrkVbeln != null),
                    startDate,
                    endDate,
                    branchCode)
                .AsNoTracking();

            var invoiceLines = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x => x.VbrkVbeln != null),
                    startDate,
                    endDate,
                    branchCode)
                .AsNoTracking();

            var salesDailyRaw = await salesLines
                .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
                .Select(g => new { g.Key.d, Netwr = g.Max(x => x.Netwr ?? 0m) })
                .GroupBy(x => x.d)
                .Select(g => new
                {
                    dateValue = g.Key,
                    sales = Math.Round(g.Sum(x => x.Netwr), 2),
                    orders = g.Count()
                })
                .OrderBy(x => x.dateValue)
                .ToListAsync();

            var invoiceDailyRaw = await invoiceLines
                .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
                .Select(g => new { g.Key.d, Netwr = g.Max(x => x.VbrkNetwr ?? 0m) })
                .GroupBy(x => x.d)
                .Select(g => new
                {
                    dateValue = g.Key,
                    invoiceSales = Math.Round(g.Sum(x => x.Netwr), 2),
                    invoices = g.Count()
                })
                .OrderBy(x => x.dateValue)
                .ToListAsync();

            var salesDaily = salesDailyRaw
                .Select(x => new
                {
                    date = x.dateValue.ToString("yyyy-MM-dd"),
                    x.sales,
                    x.orders
                })
                .ToList();

            var invoiceDaily = invoiceDailyRaw
                .Select(x => new
                {
                    date = x.dateValue.ToString("yyyy-MM-dd"),
                    x.invoiceSales,
                    x.invoices
                })
                .ToList();

            var allDates = salesDaily.Select(x => x.date)
                .Union(invoiceDaily.Select(x => x.date))
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            var merged = allDates.Select(d =>
            {
                var s = salesDaily.FirstOrDefault(x => x.date == d);
                var i = invoiceDaily.FirstOrDefault(x => x.date == d);

                return new
                {
                    date = d,
                    day = DateTime.Parse(d).Day,
                    sales = s?.sales ?? 0m,
                    invoiceSales = i?.invoiceSales ?? 0m,
                    orders = s?.orders ?? 0,
                    invoices = i?.invoices ?? 0
                };
            }).ToList();

            return new
            {
                totalSales = Math.Round(salesDaily.Sum(x => x.sales), 2),
                totalInvoiceSales = Math.Round(invoiceDaily.Sum(x => x.invoiceSales), 2),
                totalOrders = salesDaily.Sum(x => x.orders),
                totalInvoices = invoiceDaily.Sum(x => x.invoices),
                totalDays = allDates.Count,
                dailyBreakdown = merged
            };
        }

        private async Task<object> BuildDailySummaryAsync(
            DateTime? date,
            string? branchCode,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            DateTime startDate;
            DateTime endDate;
            string? resolvedMode;

            var hasAdvanced = TryResolveAdvancedDateRange(
                filterMode, month, year, fromDate, toDate,
                out startDate, out endDate, out resolvedMode, out var error);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            if (!hasAdvanced)
            {
                startDate = (date ?? DateTime.Today).Date;
                endDate = startDate;
                resolvedMode = null;
            }

            var data = await BuildSummaryDataAsync(context, startDate, endDate, branchCode);

            return new
            {
                success = true,
                filterMode = resolvedMode,
                date = date?.ToString("yyyy-MM-dd"),
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                data
            };
        }

        private async Task<object> BuildMonthlySummaryAsync(
            int? year,
            int? month,
            string? branchCode,
            string? filterMode,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            DateTime startDate;
            DateTime endDate;
            string? resolvedMode;

            var hasAdvanced = TryResolveAdvancedDateRange(
                filterMode, month, year, fromDate, toDate,
                out startDate, out endDate, out resolvedMode, out var error);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            if (!hasAdvanced)
            {
                var targetYear = year ?? DateTime.Now.Year;
                var targetMonth = month ?? DateTime.Now.Month;
                startDate = new DateTime(targetYear, targetMonth, 1);
                endDate = new DateTime(targetYear, targetMonth, DateTime.DaysInMonth(targetYear, targetMonth));
                resolvedMode = null;
            }

            var data = await BuildSummaryDataAsync(context, startDate, endDate, branchCode);

            return new
            {
                success = true,
                filterMode = resolvedMode,
                year = startDate.Year,
                month = startDate.Month,
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                data
            };
        }

        private async Task<object> BuildDateRangeSummaryAsync(
            DateTime? startDate,
            DateTime? endDate,
            string? branchCode,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            DateTime resolvedStart;
            DateTime resolvedEnd;
            string? resolvedMode;

            var hasAdvanced = TryResolveAdvancedDateRange(
                filterMode, month, year, fromDate, toDate,
                out resolvedStart, out resolvedEnd, out resolvedMode, out var error);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            if (!hasAdvanced)
            {
                if (!startDate.HasValue || !endDate.HasValue)
                    return new { success = false, error = "startDate and endDate are required." };

                resolvedStart = startDate.Value.Date;
                resolvedEnd = endDate.Value.Date;

                if (resolvedStart > resolvedEnd)
                    return new { success = false, error = "Start date must be before end date" };

                resolvedMode = null;
            }

            var data = await BuildSummaryDataAsync(context, resolvedStart, resolvedEnd, branchCode);

            return new
            {
                success = true,
                filterMode = resolvedMode,
                startDate = resolvedStart.ToString("yyyy-MM-dd"),
                endDate = resolvedEnd.ToString("yyyy-MM-dd"),
                branchCode,
                data
            };
        }

        private async Task<object> BuildTopItemsAsync(
            string? timeframe,
            DateTime? date,
            string? branchCode,
            int top,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var (startDate, endDate, resolvedMode, hasAdvanced, error) =
                ResolveDates(timeframe, date, filterMode, month, year, fromDate, toDate);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            IQueryable<ZVA05Entity> query = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x =>
                        x.VbrkVbeln != null &&
                        x.Matnr != null &&
                        (x.VbrpPrsfd ?? "").Trim() == "X"),
                    startDate,
                    endDate,
                    branchCode)
                .AsNoTracking();

            var results = await query
                .GroupBy(x => new { itemCode = x.Matnr, itemName = x.Arktx })
                .Select(g => new
                {
                    itemCode = g.Key.itemCode,
                    itemName = g.Key.itemName,
                    totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpKzwi1 ?? 0m)) ?? 0m, 2),
                    lineCount = g.Count()
                })
                .OrderByDescending(x => x.totalSales)
                .Take(top)
                .ToListAsync();

            var totalSales = results.Sum(x => x.totalSales);

            return new
            {
                success = true,
                timeframe,
                filterMode = resolvedMode,
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                totalSales = Math.Round(totalSales, 2),
                topItemsCount = results.Count,
                data = results
            };
        }

        private async Task<object> BuildTopVendorsAsync(
            string? timeframe,
            DateTime? date,
            string? branchCode,
            int top,
            string? filterMode,
            int? month,
            int? year,
            DateTime? fromDate,
            DateTime? toDate)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var (startDate, endDate, resolvedMode, hasAdvanced, error) =
                ResolveDates(timeframe, date, filterMode, month, year, fromDate, toDate);

            if (hasAdvanced && error != null)
                return new { success = false, error };

            IQueryable<ZVA05Entity> query = ApplyDateAndBranchFilter(
                    context.ZVA05Data.Where(x =>
                        x.VbrkVbeln != null &&
                        x.VbapMatkl != null &&
                        (x.VbrpPrsfd ?? "").Trim() == "X"),
                    startDate,
                    endDate,
                    branchCode)
                .AsNoTracking();

            var results = await query
                .GroupBy(x => new { vendorCode = x.VbapMatkl, vendorName = x.T023tWgbez })
                .Select(g => new
                {
                    vendorCode = g.Key.vendorCode,
                    vendorName = g.Key.vendorName,
                    totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpKzwi1 ?? 0m)) ?? 0m, 2),
                    lineCount = g.Count()
                })
                .OrderByDescending(x => x.totalSales)
                .Take(top)
                .ToListAsync();

            var totalSales = results.Sum(x => x.totalSales);

            return new
            {
                success = true,
                timeframe,
                filterMode = resolvedMode,
                startDate = startDate.ToString("yyyy-MM-dd"),
                endDate = endDate.ToString("yyyy-MM-dd"),
                branchCode,
                totalSales = Math.Round(totalSales, 2),
                topVendorsCount = results.Count,
                data = results
            };
        }

        #endregion
    }
}