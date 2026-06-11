using Microsoft.EntityFrameworkCore;
using DBSales.Models;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DBSales.Services
{
    public class ODataService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly ILogger<ODataService> _logger;

        public ODataService(HttpClient httpClient, AppDbContext context, IConfiguration config, ILogger<ODataService> logger)
        {
            _httpClient = httpClient;
            _context = context;
            _config = config;
            _logger = logger;
        }

        private static int GetDocSign(string? vbtyp)
        {
            var t = (vbtyp ?? "").Trim();
            return t == "H" ? -1 : 1;
        }

        private static decimal? ApplyDocSign(decimal? value, int sign)
        {
            if (!value.HasValue) return null;
            return Math.Abs(value.Value) * sign;
        }

        private static decimal? DivideByTen(decimal? value)
        {
            if (!value.HasValue) return null;
            return value.Value / 10m;
        }

        private async Task<int> DeleteRangeAsync(DateTime start, DateTime endExclusive)
        {
            _logger.LogInformation("🧹 Deleting ZVA05Data range: {Start} -> {End} (exclusive)",
                start.ToString("yyyy-MM-dd"),
                endExclusive.ToString("yyyy-MM-dd"));

            var affected = await _context.Database.ExecuteSqlInterpolatedAsync($@"
                DELETE FROM dbo.ZVA05Data
                WHERE SbillErdatBegin >= {start}
                  AND SbillErdatBegin <  {endExclusive}
            ");

            _logger.LogInformation("🧹 Deleted rows: {Count}", affected);
            return affected;
        }

        private Task<int> DeleteDayAsync(DateTime day)
        {
            var start = day.Date;
            var end = start.AddDays(1);
            return DeleteRangeAsync(start, end);
        }

        // ✅ Cleanup Tender duplicated zero quantity rows after each sync day
        // Condition: Vtweg = 50 AND VbepBmeng = 0
        private async Task<int> DeleteTenderZeroQuantityAsync(DateTime start, DateTime endExclusive)
        {
            _logger.LogInformation(
                "🧹 Deleting Tender zero quantity rows: {Start} -> {End} (exclusive)",
                start.ToString("yyyy-MM-dd"),
                endExclusive.ToString("yyyy-MM-dd"));

            var affected = await _context.Database.ExecuteSqlInterpolatedAsync($@"
                DELETE FROM dbo.ZVA05Data
                WHERE VbrkErdat >= {start}
                  AND VbrkErdat <  {endExclusive}
                  AND LTRIM(RTRIM(Vtweg)) = '50'
                  AND ISNULL(VbepBmeng, 0) = 0
            ");

            _logger.LogInformation("🧹 Deleted Tender zero quantity rows: {Count}", affected);
            return affected;
        }

        private async Task<(int total, int inserted, int updated)> RunManualDeleteInsertRangeAsync(
            DateTime startDate,
            DateTime endDate,
            string batchId,
            IProgress<SyncProgressInfo>? progress = null)
        {
            var start = startDate.Date;
            var end = endDate.Date;
            var endExclusive = end.AddDays(1);

            await DeleteRangeAsync(start, endExclusive);

            int grandTotal = 0;
            int grandInserted = 0;
            int grandUpdated = 0;

            int totalDays = (endExclusive - start).Days;
            int dayIndex = 0;

            for (var d = start; d < endExclusive; d = d.AddDays(1))
            {
                dayIndex++;

                progress?.Report(new SyncProgressInfo
                {
                    CurrentMonth = d.Month,
                    TotalMonths = 1,
                    RecordsProcessed = 0,
                    CurrentDateRange = $"{d:yyyy-MM-dd} ({dayIndex}/{totalDays})"
                });

                var r = await InsertOnlyForSingleDayAsync(d, batchId);
                grandTotal += r.total;
                grandInserted += r.inserted;
                grandUpdated += r.updated;

                _logger.LogInformation("✅ [MANUAL] Day {DayIndex}/{TotalDays} done: {Date} | Lines={Lines} | I={Inserted}",
                    dayIndex, totalDays, d.ToString("yyyy-MM-dd"), r.total, r.inserted);
            }

            return (grandTotal, grandInserted, grandUpdated);
        }

        public async Task<SyncResult> FetchAndSaveDataAsync(ODataRequest request, IProgress<SyncProgressInfo>? progress = null)
        {
            var batchId = Guid.NewGuid().ToString();

            var syncProgress = new SyncProgress
            {
                BatchId = batchId,
                StartDate = request.SbillErdatBegin,
                EndDate = request.SbillErdatEnd,
                Status = "InProgress",
                CreatedAt = DateTime.Now
            };

            try
            {
                await _context.SyncProgress.AddAsync(syncProgress);
                await _context.SaveChangesAsync();

                var reqStart = request.StartDate.Date;
                var reqEnd = request.EndDate.Date;
                var today = DateTime.Today;

                var isManualRange = !(reqStart == today && reqEnd == today);

                _logger.LogInformation(
                    "🚀 SYNC START | Today={Today} Req={ReqStart}->{ReqEnd} | Manual={Manual}",
                    today.ToString("yyyy-MM-dd"),
                    reqStart.ToString("yyyy-MM-dd"),
                    reqEnd.ToString("yyyy-MM-dd"),
                    isManualRange);

                int total = 0;
                int inserted = 0;
                int updated = 0;

                if (isManualRange)
                {
                    var r = await RunManualDeleteInsertRangeAsync(reqStart, reqEnd, batchId, progress);
                    total = r.total;
                    inserted = r.inserted;
                    updated = r.updated;
                }
                else
                {
                    var r = await RunDailyDeleteInsertAsync(today, batchId);
                    total = r.total;
                    inserted = r.inserted;
                    updated = r.updated;
                }

                syncProgress.TotalRecords = total;
                syncProgress.ProcessedRecords = total;
                syncProgress.Status = "Completed";
                syncProgress.CompletedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                _logger.LogInformation("✅ SYNC DONE: {Total} records (I:{Inserted}, U:{Updated})", total, inserted, updated);

                return new SyncResult
                {
                    Success = true,
                    TotalRecords = total,
                    BatchId = batchId,
                    Message = $"✅ {total} records (I:{inserted}, U:{updated})"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ SYNC ERROR");

                syncProgress.Status = "Failed";
                syncProgress.ErrorMessage = ex.Message;
                syncProgress.CompletedAt = DateTime.Now;
                await _context.SaveChangesAsync();

                return new SyncResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    BatchId = batchId
                };
            }
        }

        private async Task<(int total, int inserted, int updated)> RunDailyDeleteInsertAsync(DateTime day, string batchId)
        {
            await DeleteDayAsync(day);

            var req = new ODataRequest { StartDate = day.Date, EndDate = day.Date };

            int totalInserted = 0;
            int totalUpdated = 0;

            foreach (var vtwegGroup in req.VtwegGroups)
            {
                _logger.LogInformation("📍 [DAILY] Processing Svtweg: {Vtweg}", string.Join(",", vtwegGroup));

                var result = await FetchGroupDataPaged(req, vtwegGroup, batchId);
                totalInserted += result.inserted;
                totalUpdated += result.updated;

                if (vtwegGroup != req.VtwegGroups.Last())
                    await Task.Delay(500);
            }

            return (totalInserted + totalUpdated, totalInserted, totalUpdated);
        }

        private async Task<(int total, int inserted, int updated)> InsertOnlyForSingleDayAsync(DateTime day, string batchId)
        {
            var req = new ODataRequest { StartDate = day.Date, EndDate = day.Date };

            int totalInserted = 0;
            int totalUpdated = 0;

            foreach (var vtwegGroup in req.VtwegGroups)
            {
                var result = await FetchGroupDataPaged(req, vtwegGroup, batchId);
                totalInserted += result.inserted;
                totalUpdated += result.updated;

                if (vtwegGroup != req.VtwegGroups.Last())
                    await Task.Delay(200);
            }

            return (totalInserted + totalUpdated, totalInserted, totalUpdated);
        }

        private async Task<(int total, int inserted, int updated)> FetchRangeDataAsync_AppendOnly(ODataRequest request, string batchId)
        {
            int totalInserted = 0;
            int totalUpdated = 0;

            foreach (var vtwegGroup in request.VtwegGroups)
            {
                _logger.LogInformation("📍 [APPEND] Processing Svtweg: {Vtweg}", string.Join(",", vtwegGroup));

                var result = await FetchGroupDataPaged(request, vtwegGroup, batchId);
                totalInserted += result.inserted;
                totalUpdated += result.updated;

                if (vtwegGroup != request.VtwegGroups.Last())
                    await Task.Delay(500);
            }

            return (totalInserted + totalUpdated, totalInserted, totalUpdated);
        }

        private async Task<(int newRecords, int inserted, int updated)> FetchGroupDataPaged(
            ODataRequest request,
            List<string> vtwegGroup,
            string batchId)
        {
            int inserted = 0;
            int updated = 0;

            int maxRetries = _config.GetValue<int>("OData:MaxRetries", 10);

            int timeoutSeconds = vtwegGroup.Contains("10")
                ? _config.GetValue<int>("OData:TimeoutSecondsRetail", 1200)
                : _config.GetValue<int>("OData:TimeoutSecondsDefault", 300);

            var baseUrl = BuildODataUrlForVtwegGroup(request, vtwegGroup);
            SetBasicAuth();

            string? resumeUrl = null;

            try
            {
                _logger.LogInformation("📡 Fetching paging ({Vtweg})", string.Join(",", vtwegGroup));
                var allRows = await FetchAllPagesAsync(baseUrl, timeoutSeconds, maxRetries, next => resumeUrl = next);

                _logger.LogInformation("📥 Total rows from API: {Count}", allRows.Count);

                if (allRows.Count == 0)
                    return (0, 0, 0);

                var newEntities = new List<ZVA05Entity>();

                foreach (var item in allRows)
                {
                    var entity = MapToEntity(item, batchId);
                    entity.SbillErdatBegin = request.StartDate.Date;
                    entity.SbillErdatEnd = request.EndDate.Date;

                    newEntities.Add(entity);
                }

                _logger.LogInformation("📊 Lines summary | New={New} | SkippedDB=0 | SkippedSession=0",
                    newEntities.Count);

                if (newEntities.Count > 0)
                {
                    var insertedCount = await SaveBatchInsertOnlyAsync(newEntities, request.SbillErdatBegin, batchId);
                    inserted += insertedCount;
                }

                return (newEntities.Count, inserted, updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Group {Vtweg} failed. LastNext={Next}", string.Join(",", vtwegGroup), resumeUrl);
                return (0, 0, 0);
            }
        }

        private async Task<List<Dictionary<string, object>>> FetchAllPagesAsync(
            string firstUrl,
            int timeoutSeconds,
            int maxRetries,
            Action<string?>? onNextUrl = null)
        {
            var all = new List<Dictionary<string, object>>();
            string? url = firstUrl;

            while (!string.IsNullOrWhiteSpace(url))
            {
                int attempt = 0;

                while (true)
                {
                    try
                    {
                        _logger.LogInformation("📄 Fetch page URL: {Url}", url);

                        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));

                        using var response = await _httpClient.GetAsync(
                            url,
                            HttpCompletionOption.ResponseHeadersRead,
                            cts.Token);

                        var body = await response.Content.ReadAsStringAsync(cts.Token);

                        if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
                        {
                            if (body.Contains("GETWA_NOT_ASSIGNED", StringComparison.OrdinalIgnoreCase) ||
                                body.Contains("Please ensure mandatory fields are populated before executing", StringComparison.OrdinalIgnoreCase) ||
                                body.Contains("run it on T-code : ZVA05 to check if there are records", StringComparison.OrdinalIgnoreCase))
                            {
                                _logger.LogWarning("ℹ️ SAP returned NO DATA for this filter. Returning collected rows only.");
                                onNextUrl?.Invoke(null);
                                return all;
                            }
                        }

                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogError("❌ SAP ERROR {Code} {Status} BODY: {Body}",
                                (int)response.StatusCode, response.StatusCode, body);
                            response.EnsureSuccessStatusCode();
                        }

                        var odata = JsonSerializer.Deserialize<ODataResponse>(
                            body,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (odata?.D?.Results?.Any() == true)
                        {
                            all.AddRange(odata.D.Results);
                            _logger.LogInformation("➕ Added rows: {Added} | Total so far: {Total}",
                                odata.D.Results.Count, all.Count);
                        }
                        else
                        {
                            _logger.LogInformation("ℹ️ Page returned 0 rows.");
                        }

                        url = odata?.D?.Next;
                        onNextUrl?.Invoke(url);

                        break;
                    }
                    catch (TaskCanceledException)
                    {
                        attempt++;
                        if (attempt >= maxRetries) throw;

                        var waitMs = Math.Min(60000, 5000 * attempt);
                        _logger.LogWarning("⚠️ Page timeout. Retry {Attempt}/{MaxRetries} after {WaitMs}ms (same URL).",
                            attempt, maxRetries, waitMs);
                        await Task.Delay(waitMs);
                    }
                    catch (HttpRequestException ex)
                    {
                        attempt++;
                        if (attempt >= maxRetries) throw;

                        var waitMs = Math.Min(60000, 5000 * attempt);
                        _logger.LogError(ex, "❌ Page error. Retry {Attempt}/{MaxRetries} after {WaitMs}ms (same URL).",
                            attempt, maxRetries, waitMs);
                        await Task.Delay(waitMs);
                    }
                    catch (Exception ex)
                    {
                        attempt++;
                        if (attempt >= maxRetries) throw;

                        var waitMs = Math.Min(60000, 5000 * attempt);
                        _logger.LogError(ex, "❌ Page error. Retry {Attempt}/{MaxRetries} after {WaitMs}ms (same URL).",
                            attempt, maxRetries, waitMs);
                        await Task.Delay(waitMs);
                    }
                }
            }

            return all;
        }

        private async Task<int> SaveBatchInsertOnlyAsync(List<ZVA05Entity> entities, DateTime? sbillErdatBegin, string batchId)
        {
            if (!sbillErdatBegin.HasValue)
                return 0;

            var day = sbillErdatBegin.Value.Date;

            var clean = entities.ToList();

            if (clean.Count == 0)
                return 0;

            foreach (var e in clean)
            {
                e.SbillErdatBegin = day;
                e.CreatedAt = DateTime.Now;
                e.BatchId = batchId;
            }

            await _context.ZVA05Data.AddRangeAsync(clean);
            await _context.SaveChangesAsync();

            // ✅ After insert, remove duplicated Tender zero quantity rows for the same synced day
            await DeleteTenderZeroQuantityAsync(day, day.AddDays(1));

            return clean.Count;
        }

        private void SetBasicAuth()
        {
            var user = _config["OData:Username"];
            var pass = _config["OData:Password"];
            var token = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{user}:{pass}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
        }

        private string BuildODataUrlForVtwegGroup(ODataRequest request, List<string> vtwegGroup)
        {
            var baseUrl = _config["OData:BaseUrl"];
            var sapClient = _config["OData:SapClient"] ?? "300";
            var pageSize = _config.GetValue<int>("OData:PageSize", 200);

            var vtwegFilter = string.Join(" or ", vtwegGroup.Select(v => $"Svtweg eq '{v}'"));

            var filter =
                $"SbillErdatBegin eq '{request.SbillErdatBegin:yyyyMMdd}' " +
                $"and SbillErdatEnd eq '{request.SbillErdatEnd:yyyyMMdd}' " +
                $"and Svkorg eq '{request.Svkorg}' " +
                $"and ({vtwegFilter}) " +
                $"and Sspart eq '{request.Sspart}'";

            var select =
                "Vbeln,Posnr,Netwr,Audat,Erzet,Pernr,Parvw,Bstnk,Kbmeng,Kwmeng,Netpr,VbapNetwr," +
                "VbrkVbeln,VbrpPosnr,VbrkNetwr,VbrpNetwr,VbrpMwsbp,VbrpFkimg,VbepBmeng,VbrpPrsfd,VbrpUepos," +
                "VbrkFkart,VbrkFkdat,VbrkRfbsk,VbrkClrst,Ernam,Werks,T001wName1,Vkbur,TvkbtBezei," +
                "Vkorg,Vtweg,VtwegT,Kunnr,NameKunag,Matnr,Arktx,VbapMatkl,T023tWgbez,VbrpCharg," +
                "VbapKdgrpAna,T151tKtext,Vbtyp,Auart,AuartT,Vrkme,VbrkBzirk,VbrkBzirkName,Prsdt,Edatu,Wadat,Mbdat," +
                "Gbstk,Lfgsk,Gbsta,Lfgsa,GbstkT,LfgskT,GbstaT,LfgsaT,AuartT,VbakZsMonth,VbapKnumaAg," +
                "VbapRoute,VbapSpart,VbrpKzwi1,VbrpKzwi2,VbrpKzwi3,VbrpKzwi4,VbrpKzwi5,VbrpKzwi6," +
                "VbrpKzwio,VbrpKzwip,VbrpKzwir,VbrpKzwit,VbrpKzwiv,VbrpKzwiw,VbrkFksto," +
                "ZsdRbillsReceived,ZsdRbillsReceivedDate,ZsdRbillsReceivedNo,ZsdMobDispatchInZone," +
                "ZsdMobDispatchZoneDistance,ZsdMobDispatchPernr,ZsdMobDispatchDispatchBy," +
                "ZsdMobDispatchDispatchDate,ZsdMobDispatchDispatchTime,DispatchDelStat," +
                "ZsdMobDispatchRejectReason,DisDeliverStatus,VttkTknum,VttkShtyp,VttkShtypName," +
                "VttkSdabw,VttkRoute,VttkRouteName,VttkAdd01,VttkText1,VttkDptbg,VttkUptbg,VttkDatbg," +
                "VttkUatbg,VttkDpten,VttkUpten,VttkDaten,VttkUaten,TspatVtext,ZsdMobAppRenInZone," +
                "ZsdMobAppRenZoneDistance,LipsVbeln,LipsPosnr,VbrkErdat," +
                "Svbeln,Skunnr,Smatnr,SerdatBegin,SerdatEnd,Smatkl,Svkorg,Svtweg,Sspart,Svkbur," +
                "S20fkart,S20vbeln,SfkdatBegin,SfkdatEnd,Sernam,S20rfbsk,S20clrst,S20bzirk,S20prsfd," +
                "S20rec,S22tknum,S21knuma,Skdgrp,SbillErdatBegin,SbillErdatEnd";

            return $"{baseUrl}?sap-client={sapClient}&$format=json&$top={pageSize}&$select={select}&$filter={Uri.EscapeDataString(filter)}";
        }

        private bool? GetBoolValue(Dictionary<string, object> dict, string key)
        {
            if (dict.TryGetValue(key, out var v) && v != null)
            {
                var s = v.ToString();

                if (bool.TryParse(s, out var b))
                    return b;

                if (s == "X" || s == "1" || string.Equals(s, "true", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (s == "0" || string.Equals(s, "false", StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return null;
        }

        private ZVA05Entity MapToEntity(Dictionary<string, object> item, string batchId)
        {
            var vbtyp = GetStringValue(item, "Vbtyp", 5);
            var sign = GetDocSign(vbtyp);

            decimal? SignedMoney(string key)
            {
                var raw = GetDecimalValue(item, key);
                return ApplyDocSign(raw, sign);
            }

            decimal? RawDecimal(string key) => GetDecimalValue(item, key);

            decimal? ItemMoney(string key)
            {
                return DivideByTen(SignedMoney(key));
            }

            return new ZVA05Entity
            {
                Vbeln = GetStringValue(item, "Vbeln", 50),
                Posnr = GetStringValue(item, "Posnr", 10),
                Netwr = SignedMoney("Netwr"),
                Audat = GetDateValue(item, "Audat"),
                Erzet = GetStringValue(item, "Erzet", 20),
                Pernr = GetStringValue(item, "Pernr", 20),
                Parvw = GetStringValue(item, "Parvw", 20),
                Bstnk = GetStringValue(item, "Bstnk", 50),
                Kbmeng = RawDecimal("Kbmeng"),
                Kwmeng = RawDecimal("Kwmeng"),
                Netpr = SignedMoney("Netpr"),
                VbapNetwr = SignedMoney("VbapNetwr"),

                VbrkVbeln = GetStringValue(item, "VbrkVbeln", 50),
                VbrpPosnr = GetStringValue(item, "VbrpPosnr", 10),
                VbrkNetwr = SignedMoney("VbrkNetwr"),
                VbrpNetwr = ItemMoney("VbrpNetwr"),
                VbrpMwsbp = ItemMoney("VbrpMwsbp"),
                VbrpFkimg = RawDecimal("VbrpFkimg"),
                VbepBmeng = RawDecimal("VbepBmeng"),
                VbrpPrsfd = GetStringValue(item, "VbrpPrsfd", 5),
                VbrpUepos = GetStringValue(item, "VbrpUepos", 10),
                VbrkFkart = GetStringValue(item, "VbrkFkart", 20),
                VbrkFkdat = GetDateValue(item, "VbrkFkdat"),
                VbrkRfbsk = GetStringValue(item, "VbrkRfbsk", 5),
                VbrkClrst = GetStringValue(item, "VbrkClrst", 5),
                Ernam = GetStringValue(item, "Ernam", 50),
                Werks = GetStringValue(item, "Werks", 20),
                T001wName1 = GetStringValue(item, "T001wName1", 200),
                Vkbur = GetStringValue(item, "Vkbur", 50),
                TvkbtBezei = GetStringValue(item, "TvkbtBezei", 200),
                Vkorg = GetStringValue(item, "Vkorg", 20),
                Vtweg = GetStringValue(item, "Vtweg", 20),
                VtwegT = GetStringValue(item, "VtwegT", 100),
                Kunnr = GetStringValue(item, "Kunnr", 20),
                NameKunag = GetStringValue(item, "NameKunag", 200),
                Matnr = GetStringValue(item, "Matnr", 50),
                Arktx = GetStringValue(item, "Arktx", 250),
                VbapMatkl = GetStringValue(item, "VbapMatkl", 50),
                T023tWgbez = GetStringValue(item, "T023tWgbez", 200),
                VbrpCharg = GetStringValue(item, "VbrpCharg", 50),
                VbapKdgrpAna = GetStringValue(item, "VbapKdgrpAna", 20),
                T151tKtext = GetStringValue(item, "T151tKtext", 200),
                Vbtyp = vbtyp,
                Auart = GetStringValue(item, "Auart", 10),
                Vrkme = GetStringValue(item, "Vrkme", 20),
                VbrkBzirk = GetStringValue(item, "VbrkBzirk", 20),
                VbrkBzirkName = GetStringValue(item, "VbrkBzirkName", 200),

                Prsdt = GetDateValue(item, "Prsdt"),
                Edatu = GetDateValue(item, "Edatu"),
                Wadat = GetDateValue(item, "Wadat"),
                Mbdat = GetDateValue(item, "Mbdat"),

                Gbstk = GetStringValue(item, "Gbstk", 5),
                Lfgsk = GetStringValue(item, "Lfgsk", 5),
                Gbsta = GetStringValue(item, "Gbsta", 5),
                Lfgsa = GetStringValue(item, "Lfgsa", 5),
                GbstkT = GetStringValue(item, "GbstkT", 50),
                LfgskT = GetStringValue(item, "LfgskT", 50),
                GbstaT = GetStringValue(item, "GbstaT", 50),
                LfgsaT = GetStringValue(item, "LfgsaT", 50),
                AuartT = GetStringValue(item, "AuartT", 200),
                VbakZsMonth = GetStringValue(item, "VbakZsMonth", 20),
                VbapKnumaAg = GetStringValue(item, "VbapKnumaAg", 50),
                VbapRoute = GetStringValue(item, "VbapRoute", 50),
                VbapSpart = GetStringValue(item, "VbapSpart", 20),

                VbrpKzwi1 = ItemMoney("VbrpKzwi1"),
                VbrpKzwi2 = ItemMoney("VbrpKzwi2"),
                VbrpKzwi3 = ItemMoney("VbrpKzwi3"),
                VbrpKzwi4 = ItemMoney("VbrpKzwi4"),
                VbrpKzwi5 = ItemMoney("VbrpKzwi5"),
                VbrpKzwi6 = ItemMoney("VbrpKzwi6"),
                VbrpKzwio = ItemMoney("VbrpKzwio"),
                VbrpKzwip = ItemMoney("VbrpKzwip"),
                VbrpKzwir = ItemMoney("VbrpKzwir"),
                VbrpKzwit = ItemMoney("VbrpKzwit"),
                VbrpKzwiv = ItemMoney("VbrpKzwiv"),
                VbrpKzwiw = ItemMoney("VbrpKzwiw"),

                VbrkFksto = GetBoolValue(item, "VbrkFksto"),
                ZsdRbillsReceived = GetStringValue(item, "ZsdRbillsReceived", 5),
                ZsdRbillsReceivedDate = GetDateValue(item, "ZsdRbillsReceivedDate"),
                ZsdRbillsReceivedNo = GetStringValue(item, "ZsdRbillsReceivedNo", 50),
                ZsdMobDispatchInZone = GetStringValue(item, "ZsdMobDispatchInZone", 50),
                ZsdMobDispatchZoneDistance = RawDecimal("ZsdMobDispatchZoneDistance"),
                ZsdMobDispatchPernr = GetStringValue(item, "ZsdMobDispatchPernr", 20),
                ZsdMobDispatchDispatchBy = GetStringValue(item, "ZsdMobDispatchDispatchBy", 100),
                ZsdMobDispatchDispatchDate = GetDateValue(item, "ZsdMobDispatchDispatchDate"),
                ZsdMobDispatchDispatchTime = GetStringValue(item, "ZsdMobDispatchDispatchTime", 20),
                DispatchDelStat = GetStringValue(item, "DispatchDelStat", 100),
                ZsdMobDispatchRejectReason = GetStringValue(item, "ZsdMobDispatchRejectReason", 100),
                DisDeliverStatus = GetStringValue(item, "DisDeliverStatus", 100),

                VttkTknum = GetStringValue(item, "VttkTknum", 50),
                VttkShtyp = GetStringValue(item, "VttkShtyp", 20),
                VttkShtypName = GetStringValue(item, "VttkShtypName", 200),
                VttkSdabw = GetStringValue(item, "VttkSdabw", 20),
                VttkRoute = GetStringValue(item, "VttkRoute", 50),
                VttkRouteName = GetStringValue(item, "VttkRouteName", 200),
                VttkAdd01 = GetStringValue(item, "VttkAdd01", 50),
                VttkText1 = GetStringValue(item, "VttkText1", 50),
                VttkDptbg = GetDateValue(item, "VttkDptbg"),
                VttkUptbg = GetStringValue(item, "VttkUptbg", 20),
                VttkDatbg = GetDateValue(item, "VttkDatbg"),
                VttkUatbg = GetStringValue(item, "VttkUatbg", 20),
                VttkDpten = GetDateValue(item, "VttkDpten"),
                VttkUpten = GetStringValue(item, "VttkUpten", 20),
                VttkDaten = GetDateValue(item, "VttkDaten"),
                VttkUaten = GetStringValue(item, "VttkUaten", 20),

                TspatVtext = GetStringValue(item, "TspatVtext", 200),
                ZsdMobAppRenInZone = GetStringValue(item, "ZsdMobAppRenInZone", 50),
                ZsdMobAppRenZoneDistance = RawDecimal("ZsdMobAppRenZoneDistance"),
                LipsVbeln = GetStringValue(item, "LipsVbeln", 50),
                LipsPosnr = GetStringValue(item, "LipsPosnr", 10),
                VbrkErdat = GetDateValue(item, "VbrkErdat"),

                TotGross = SignedMoney("TotGross"),
                TotOrder = SignedMoney("TotOrder"),
                TotInvoices = SignedMoney("TotInvoices"),
                TotDiscount = SignedMoney("TotDiscount"),
                TotReturn = SignedMoney("TotReturn"),
                RetailBl = SignedMoney("RetailBl"),
                SdBl = SignedMoney("SdBl"),
                CosmoBl = SignedMoney("CosmoBl"),
                PrvtHosptlBl = SignedMoney("PrvtHosptlBl"),
                TendrBl = SignedMoney("TendrBl"),
                ExportBl = SignedMoney("ExportBl"),
                ClinicBl = SignedMoney("ClinicBl"),

                Svbeln = GetStringValue(item, "Svbeln", 50),
                Skunnr = GetStringValue(item, "Skunnr", 20),
                Smatnr = GetStringValue(item, "Smatnr", 50),
                SerdatBegin = GetDateValue(item, "SerdatBegin"),
                SerdatEnd = GetDateValue(item, "SerdatEnd"),
                Smatkl = GetStringValue(item, "Smatkl", 50),
                Svkorg = GetStringValue(item, "Svkorg", 20),
                Svtweg = GetStringValue(item, "Svtweg", 20),
                Sspart = GetStringValue(item, "Sspart", 20),
                Svkbur = GetStringValue(item, "Svkbur", 50),
                S20fkart = GetStringValue(item, "S20fkart", 20),
                S20vbeln = GetStringValue(item, "S20vbeln", 50),
                SfkdatBegin = GetDateValue(item, "SfkdatBegin"),
                SfkdatEnd = GetDateValue(item, "SfkdatEnd"),
                Sernam = GetStringValue(item, "Sernam", 50),
                S20rfbsk = GetStringValue(item, "S20rfbsk", 20),
                S20clrst = GetStringValue(item, "S20clrst", 20),
                S20bzirk = GetStringValue(item, "S20bzirk", 20),
                S20prsfd = GetStringValue(item, "S20prsfd", 20),
                S20rec = GetStringValue(item, "S20rec", 20),
                S22tknum = GetStringValue(item, "S22tknum", 50),
                S21knuma = GetStringValue(item, "S21knuma", 50),
                Skdgrp = GetStringValue(item, "Skdgrp", 50),

                SbillErdatBegin = GetDateValue(item, "SbillErdatBegin"),
                SbillErdatEnd = GetDateValue(item, "SbillErdatEnd"),

                CreatedAt = DateTime.Now,
                BatchId = batchId
            };
        }

        private string? GetStringValue(Dictionary<string, object> dict, string key, int maxLength = 50)
        {
            if (dict.TryGetValue(key, out var v) && v != null)
            {
                var s = v.ToString();
                if (!string.IsNullOrWhiteSpace(s))
                    return s.Length > maxLength ? s[..maxLength] : s;
            }
            return null;
        }

        private decimal? GetDecimalValue(Dictionary<string, object> dict, string key)
        {
            if (dict.TryGetValue(key, out var v) && v != null &&
                decimal.TryParse(v.ToString(), out var d))
                return d;

            return null;
        }

        private DateTime? GetDateValue(Dictionary<string, object> dict, string key)
        {
            if (dict.TryGetValue(key, out var v) && v != null)
            {
                var s = v.ToString();

                if (string.IsNullOrWhiteSpace(s) || s == "0000-00-00")
                    return null;

                if (DateTime.TryParse(s, out var d))
                    return d;
            }

            return null;
        }
    }

    public class ODataRequest
    {
        [Required] public DateTime StartDate { get; set; }
        [Required] public DateTime EndDate { get; set; }

        [JsonIgnore] public DateTime SbillErdatBegin => StartDate;
        [JsonIgnore] public DateTime SbillErdatEnd => EndDate;
        [JsonIgnore] public string Svkorg => "1000";
        [JsonIgnore] public string Sspart => "00";

        [JsonIgnore]
        public List<List<string>> VtwegGroups => new()
        {
            new() { "10" },
            new() { "20" },
            new() { "30" },
            new() { "40" },
            new() { "50" },
            new() { "60" },
            new() { "70" }
        };
    }

    public class ODataResponse
    {
        public ODataData D { get; set; } = new();
    }

    public class ODataData
    {
        public List<Dictionary<string, object>> Results { get; set; } = new();

        [JsonPropertyName("__next")]
        public string? Next { get; set; }
    }

    public class SyncResult
    {
        public bool Success { get; set; }
        public int TotalRecords { get; set; }
        public string? BatchId { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public class SyncProgressInfo
    {
        public int CurrentMonth { get; set; }
        public int TotalMonths { get; set; }
        public int RecordsProcessed { get; set; }
        public string? CurrentDateRange { get; set; }
    }
}