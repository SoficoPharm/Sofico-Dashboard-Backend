//#region Ehab Khamis CONRTOLERR
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using DBSales.Services;
//using DBSales.Models;
//using DBSales.DTOs;

//namespace DBSales.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class DataSyncController : ControllerBase
//    {
//        private readonly ODataService _odataService;
//        private readonly AppDbContext _context;
//        private readonly ILogger<DataSyncController> _logger;
//        private readonly TargetService _targetService;

//        public DataSyncController(ODataService odataService, AppDbContext context, ILogger<DataSyncController> logger, TargetService targetService)
//        {
//            _odataService = odataService;
//            _context = context;
//            _logger = logger;
//            _targetService = targetService;
//        }

//        #region CLIENTS KPI

//        [HttpGet("widget/kpi/clients")]
//        public async Task<IActionResult> GetClientsKpi(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null)
//        {
//            try
//            {
//                var today = DateTime.Today;

//                DateTime startDate;
//                DateTime endDate;

//                if (!string.IsNullOrEmpty(timeframe) && timeframe != "Today")
//                {
//                    startDate = timeframe switch
//                    {
//                        "MTD" => new DateTime(today.Year, today.Month, 1),
//                        "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                        "YTD" => new DateTime(today.Year, 1, 1),
//                        _ => today
//                    };
//                    endDate = today;
//                }
//                else
//                {
//                    startDate = (date?.Date ?? today);
//                    endDate = startDate;
//                }

//                var start = startDate.Date;
//                var endExclusive = endDate.Date.AddDays(1);

//                var allCustomers = await _context.SoficoCosmetics
//                    .AsNoTracking()
//                    .Where(x => x.Customer != null && x.Customer != "")
//                    .Select(x => x.Customer!.Trim())
//                    .Distinct()
//                    .CountAsync();

//                IQueryable<string> activeQuery = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x =>
//                        x.Kunnr != null &&
//                        x.Kunnr != "" &&
//                        x.VbrkVbeln != null &&
//                        x.VbrkErdat.HasValue &&
//                        x.VbrkErdat.Value >= start &&
//                        x.VbrkErdat.Value < endExclusive)
//                    .Select(x => x.Kunnr!.Trim())
//                    .Distinct();

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    activeQuery = _context.ZVA05Data
//                        .AsNoTracking()
//                        .Where(x =>
//                            x.Kunnr != null &&
//                            x.Kunnr != "" &&
//                            x.VbrkVbeln != null &&
//                            x.VbrkErdat.HasValue &&
//                            x.VbrkErdat.Value >= start &&
//                            x.VbrkErdat.Value < endExclusive &&
//                            (x.Vkbur ?? "").Trim() == bc)
//                        .Select(x => x.Kunnr!.Trim())
//                        .Distinct();
//                }

//                var activeCustomers = await activeQuery.CountAsync();

//                var activePct = (allCustomers == 0)
//                    ? 0m
//                    : Math.Round((activeCustomers * 100m) / allCustomers, 2);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    startDate = start.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data = new
//                    {
//                        all = allCustomers,
//                        active = activeCustomers,
//                        activePct
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching Clients KPI");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region OURS

//        [HttpGet("sales/ours")]
//        public async Task<IActionResult> GetOursOnBilling_NoGroupBy(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null)
//        {
//            try
//            {
//                var today = DateTime.Today;

//                DateTime startDate;
//                DateTime endDate;

//                if (!string.IsNullOrEmpty(timeframe) && timeframe != "Today")
//                {
//                    startDate = timeframe switch
//                    {
//                        "MTD" => new DateTime(today.Year, today.Month, 1),
//                        "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                        "YTD" => new DateTime(today.Year, 1, 1),
//                        _ => today
//                    };
//                    endDate = today;
//                }
//                else
//                {
//                    startDate = (date?.Date ?? today);
//                    endDate = startDate;
//                }

//                var start = startDate.Date;
//                var endExclusive = endDate.Date.AddDays(1);

//                var codes = new[] { "MC0027", "MC0078", "MD0141", "MD0172", "MD0173", "MD0227", "MD0231" };

//                static decimal SafePct(decimal part, decimal total)
//                    => total <= 0m ? 0m : Math.Round((part * 100m) / total, 2);

//                IQueryable<ZVA05Entity> baseQ = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x =>
//                        x.VbrkVbeln != null &&
//                        x.VbrkErdat.HasValue &&
//                        x.VbrkErdat.Value >= start &&
//                        x.VbrkErdat.Value < endExclusive &&
//                        x.VbapMatkl != null
//                    );

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    baseQ = baseQ.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                }

//                var retailNetTotal = await baseQ
//                    .Where(x => (x.Vtweg ?? "").Trim() == "10")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                retailNetTotal = Math.Round(retailNetTotal, 2);

//                var totalInvoice = await baseQ
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                totalInvoice = Math.Round(totalInvoice, 2);

//                var result = new List<(string code, string name, int clients, decimal value, decimal percentage)>();

//                foreach (var raw in codes)
//                {
//                    var code = raw.Trim();
//                    var q = baseQ.Where(x => (x.VbapMatkl ?? "").Trim() == code);

//                    var nameRaw = await q
//                        .Select(x => (x.T023tWgbez ?? "").Trim())
//                        .Where(n => n != "")
//                        .MaxAsync();

//                    var name = string.IsNullOrWhiteSpace(nameRaw) ? code : nameRaw;

//                    var clients = await q
//                        .Where(x => x.Kunnr != null && x.Kunnr != "")
//                        .Select(x => x.Kunnr!.Trim())
//                        .Distinct()
//                        .CountAsync();

//                    var value = await q.SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;
//                    var roundedValue = Math.Round(value, 2);

//                    result.Add((
//                        code: code,
//                        name: name,
//                        clients: clients,
//                        value: roundedValue,
//                        percentage: SafePct(roundedValue, totalInvoice)
//                    ));
//                }

//                var sofilieCodes = new[] { "MD0172", "MD0173", "MD0227" };
//                var sofilieQ = baseQ.Where(x => sofilieCodes.Contains((x.VbapMatkl ?? "").Trim()));

//                var sofilieClients = await sofilieQ
//                    .Where(x => x.Kunnr != null && x.Kunnr != "")
//                    .Select(x => x.Kunnr!.Trim())
//                    .Distinct()
//                    .CountAsync();

//                var sofilieValue = await sofilieQ.SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;
//                var sofilieRounded = Math.Round(sofilieValue, 2);

//                result = result.Where(r => !sofilieCodes.Contains(r.code)).ToList();

//                result.Add((
//                    code: "SOFILIE",
//                    name: "SOFILIE",
//                    clients: sofilieClients,
//                    value: sofilieRounded,
//                    percentage: SafePct(sofilieRounded, totalInvoice)
//                ));

//                var order = new[] { "MC0027", "MC0078", "MD0141", "SOFILIE", "MD0231" };

//                var ordered = order
//                    .Select(c => result.FirstOrDefault(r => r.code == c))
//                    .Where(r => !string.IsNullOrEmpty(r.code))
//                    .Select(r => new
//                    {
//                        code = r.code,
//                        name = r.name,
//                        clients = r.clients,
//                        value = r.value,
//                        percentage = r.percentage
//                    })
//                    .ToList();

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    startDate = start.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totals = new
//                    {
//                        retailNetTotal,
//                        totalInvoice
//                    },
//                    data = ordered
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching OURS (no groupby)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region statistics

//        [HttpGet("widget/statistics")]
//        public async Task<IActionResult> GetStatisticsWidget(
//            [FromQuery] string timeframe,
//            [FromQuery] string? branchCode = null)
//        {
//            try
//            {
//                var today = DateTime.Today;

//                DateTime startDate = timeframe switch
//                {
//                    "Today" => today,
//                    "MTD" => new DateTime(today.Year, today.Month, 1),
//                    "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                    "YTD" => new DateTime(today.Year, 1, 1),
//                    _ => throw new ArgumentException("Invalid timeframe. Use Today, MTD, QTD, YTD.")
//                };

//                DateTime endDate = today;

//                var salesLines = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkErdat.HasValue
//                                && x.VbrkErdat.Value.Date >= startDate.Date
//                                && x.VbrkErdat.Value.Date <= endDate.Date
//                                && x.VbrkVbeln != null);

//                var invoiceLines = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkVbeln != null
//                                && x.VbrkErdat.HasValue
//                                && x.VbrkErdat.Value.Date >= startDate.Date
//                                && x.VbrkErdat.Value.Date <= endDate.Date);

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    salesLines = salesLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                    invoiceLines = invoiceLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                }

//                var totalGross = await salesLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X" )
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalSales = await salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var totalInvoice = await invoiceLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var totalVendorDiscount = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi2 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalSoficoDiscount = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi4 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalDiscount = totalVendorDiscount + totalSoficoDiscount;

//                static decimal Pct(decimal part, decimal total)
//                    => total == 0m ? 0m : Math.Round((part * 100m) / total, 2);

//                async Task<(decimal gross, decimal sales, decimal bl, decimal vendorDiscount, decimal soficoDiscount, decimal totalDiscount)> SectorAsync(string vtweg)
//                {
//                    var v = vtweg.Trim();

//                    var gross = await salesLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X" )
//                                ? (x.VbrpKzwi1 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var sales = await salesLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .GroupBy(x => x.VbrkVbeln!)
//                        .Select(g => g.Max(x => x.Netwr ?? 0m))
//                        .SumAsync(x => (decimal?)x) ?? 0m;

//                    var bl = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .GroupBy(x => x.VbrkVbeln!)
//                        .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                        .SumAsync(x => (decimal?)x) ?? 0m;

//                    var vendorDiscount = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi2 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var soficoDiscount = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi4 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var totalDiscount = vendorDiscount + soficoDiscount;

//                    return (gross, sales, bl, vendorDiscount, soficoDiscount, totalDiscount);
//                }

//                var retail = await SectorAsync("10");
//                var hospital = await SectorAsync("20");
//                var cosmetics = await SectorAsync("30");
//                var sd = await SectorAsync("40");
//                var tender = await SectorAsync("50");
//                var clinic = await SectorAsync("70");

//                decimal R(decimal x) => Math.Round(x, 2);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data = new
//                    {
//                        retail = new
//                        {
//                            gross = R(retail.gross),
//                            sales = R(retail.sales),
//                            bl = R(retail.bl),
//                            vendorDiscount = R(retail.vendorDiscount),
//                            soficoDiscount = R(retail.soficoDiscount),
//                            totalDiscount = R(retail.totalDiscount)
//                        },
//                        sd = new
//                        {
//                            gross = R(sd.gross),
//                            sales = R(sd.sales),
//                            bl = R(sd.bl),
//                            vendorDiscount = R(sd.vendorDiscount),
//                            soficoDiscount = R(sd.soficoDiscount),
//                            totalDiscount = R(sd.totalDiscount)
//                        },
//                        cosmetics = new
//                        {
//                            gross = R(cosmetics.gross),
//                            sales = R(cosmetics.sales),
//                            bl = R(cosmetics.bl),
//                            vendorDiscount = R(cosmetics.vendorDiscount),
//                            soficoDiscount = R(cosmetics.soficoDiscount),
//                            totalDiscount = R(cosmetics.totalDiscount)
//                        },
//                        hospital = new
//                        {
//                            gross = R(hospital.gross),
//                            sales = R(hospital.sales),
//                            bl = R(hospital.bl),
//                            vendorDiscount = R(hospital.vendorDiscount),
//                            soficoDiscount = R(hospital.soficoDiscount),
//                            totalDiscount = R(hospital.totalDiscount)
//                        },
//                        tender = new
//                        {
//                            gross = R(tender.gross),
//                            sales = R(tender.sales),
//                            bl = R(tender.bl),
//                            vendorDiscount = R(tender.vendorDiscount),
//                            soficoDiscount = R(tender.soficoDiscount),
//                            totalDiscount = R(tender.totalDiscount)
//                        },
//                        clinic = new
//                        {
//                            gross = R(clinic.gross),
//                            sales = R(clinic.sales),
//                            bl = R(clinic.bl),
//                            vendorDiscount = R(clinic.vendorDiscount),
//                            soficoDiscount = R(clinic.soficoDiscount),
//                            totalDiscount = R(clinic.totalDiscount)
//                        },

//                        retailPct = new
//                        {
//                            gross = Pct(retail.gross, totalGross),
//                            sales = Pct(retail.sales, totalSales),
//                            bl = Pct(retail.bl, totalInvoice),
//                            vendorDiscount = Pct(retail.vendorDiscount, retail.gross),
//                            soficoDiscount = Pct(retail.soficoDiscount, retail.gross),
//                            totalDiscount = Pct(retail.totalDiscount, retail.gross)
//                        },
//                        sdPct = new
//                        {
//                            gross = Pct(sd.gross, totalGross),
//                            sales = Pct(sd.sales, totalSales),
//                            bl = Pct(sd.bl, totalInvoice),
//                            vendorDiscount = Pct(sd.vendorDiscount, sd.gross),
//                            soficoDiscount = Pct(sd.soficoDiscount, sd.gross),
//                            totalDiscount = Pct(sd.totalDiscount, sd.gross)
//                        },
//                        cosmeticsPct = new
//                        {
//                            gross = Pct(cosmetics.gross, totalGross),
//                            sales = Pct(cosmetics.sales, totalSales),
//                            bl = Pct(cosmetics.bl, totalInvoice),
//                            vendorDiscount = Pct(cosmetics.vendorDiscount, cosmetics.gross),
//                            soficoDiscount = Pct(cosmetics.soficoDiscount, cosmetics.gross),
//                            totalDiscount = Pct(cosmetics.totalDiscount, cosmetics.gross)
//                        },
//                        hospitalPct = new
//                        {
//                            gross = Pct(hospital.gross, totalGross),
//                            sales = Pct(hospital.sales, totalSales),
//                            bl = Pct(hospital.bl, totalInvoice),
//                            vendorDiscount = Pct(hospital.vendorDiscount, hospital.gross),
//                            soficoDiscount = Pct(hospital.soficoDiscount, hospital.gross),
//                            totalDiscount = Pct(hospital.totalDiscount, hospital.gross)
//                        },
//                        tenderPct = new
//                        {
//                            gross = Pct(tender.gross, totalGross),
//                            sales = Pct(tender.sales, totalSales),
//                            bl = Pct(tender.bl, totalInvoice),
//                            vendorDiscount = Pct(tender.vendorDiscount, tender.gross),
//                            soficoDiscount = Pct(tender.soficoDiscount, tender.gross),
//                            totalDiscount = Pct(tender.totalDiscount, tender.gross)
//                        },
//                        clinicPct = new
//                        {
//                            gross = Pct(clinic.gross, totalGross),
//                            sales = Pct(clinic.sales, totalSales),
//                            bl = Pct(clinic.bl, totalInvoice),
//                            vendorDiscount = Pct(clinic.vendorDiscount, clinic.gross),
//                            soficoDiscount = Pct(clinic.soficoDiscount, clinic.gross),
//                            totalDiscount = Pct(clinic.totalDiscount, clinic.gross)
//                        },

//                        totals = new
//                        {
//                            totalGross = R(totalGross),
//                            totalSales = R(totalSales),
//                            totalInvoice = R(totalInvoice),
//                            totalVendorDiscount = R(totalVendorDiscount),
//                            totalSoficoDiscount = R(totalSoficoDiscount),
//                            totalDiscount = R(totalDiscount)
//                        }
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching statistics widget (vtweg breakdown)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Sales Card Today MTD QTD YTD

//        [HttpGet("widget/sales/period")]
//        public async Task<IActionResult> GetSalesWidgetPeriod(
//            [FromQuery] string timeframe,
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null)
//        {
//            try
//            {
//                var tf = (timeframe ?? "").Trim().ToUpperInvariant();
//                var today = DateTime.Today;

//                DateTime startDate;
//                DateTime endDate;

//                if (tf == "TODAY")
//                {
//                    var d = (date ?? today).Date;
//                    startDate = d;
//                    endDate = d;
//                }
//                else
//                {
//                    startDate = tf switch
//                    {
//                        "MTD" => new DateTime(today.Year, today.Month, 1),
//                        "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                        "YTD" => new DateTime(today.Year, 1, 1),
//                        _ => throw new ArgumentException("Invalid timeframe. Use Today, MTD, QTD, or YTD.")
//                    };
//                    endDate = today;
//                }

//                var start = startDate.Date;
//                var endExclusive = endDate.Date.AddDays(1);
//                var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

//                static decimal SafePct(decimal part, decimal total)
//                    => total == 0 ? 0 : Math.Round((part * 100m) / total, 2);

//                IQueryable<ZVA05Entity> salesLines = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkErdat.HasValue
//                                && x.VbrkErdat.Value >= start
//                                && x.VbrkErdat.Value < endExclusive
//                                && x.VbrkVbeln != null);

//                if (bc != null)
//                    salesLines = salesLines.Where(x => (x.Vkbur ?? "").Trim() == bc);

//                var totalSales = await salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var orderCount = await salesLines
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                IQueryable<ZVA05Entity> invoiceBase = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkVbeln != null
//                                && x.VbrkErdat.HasValue
//                                && x.VbrkErdat.Value >= start
//                                && x.VbrkErdat.Value < endExclusive);

//                if (bc != null)
//                    invoiceBase = invoiceBase.Where(x => (x.Vkbur ?? "").Trim() == bc);

//                var invoiceTotalSales = await invoiceBase
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var invoiceCount = await invoiceBase
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                var grossSales = await salesLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X" )
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var subTotalVendor = await invoiceBase
//                    .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi2 ?? 0m) : 0m)) ?? 0m;

//                var subTotalSofico = await invoiceBase
//                    .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi4 ?? 0m) : 0m)) ?? 0m;

//                var totalDiscount = await invoiceBase
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? ((x.VbrpKzwi2 ?? 0m) + (x.VbrpKzwi4 ?? 0m))
//                            : 0m
//                    )) ?? 0m;

//                var discountPercentage = SafePct(Math.Abs(totalDiscount), invoiceTotalSales);

//                var returnValue = await invoiceBase
//                    .Where(x => (x.Vbtyp ?? "").Trim() == "H")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                var returnAbs = Math.Abs(returnValue);
//                var returnPercentage = SafePct(returnAbs, invoiceTotalSales);

//                var expiredValue = await invoiceBase
//                    .Where(x => (x.Vbtyp ?? "").Trim() == "H")
//                    //&& (x.Auart ?? "").Trim() == "ZR06"
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                var expiredAbs = Math.Abs(expiredValue);
//                var returnExpiredPctFromInvoice = SafePct(expiredAbs, invoiceTotalSales);
//                var returnExpiredPctFromReturn = SafePct(expiredAbs, returnAbs);

//                decimal dayTarget = 0m;
//                decimal monthTarget = 0m;

//                if (tf == "TODAY")
//                {
//                    IQueryable<DayTargetDto> q;

//                    if (bc != null)
//                    {
//                        q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                    SELECT
//                        CAST({start} AS date) AS FullDate,
//                        CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                        CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
//                        CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
//                    FROM dbo.Calendar2026 tr
//                    JOIN dbo.Target02 tc
//                      ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                     AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                    WHERE tr.[FullDate] = {start}
//                      AND LTRIM(RTRIM(tc.[SOff#])) = {bc}
//                ").AsNoTracking();
//                    }
//                    else
//                    {
//                        q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                    SELECT
//                        CAST({start} AS date) AS FullDate,
//                        CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                        CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
//                        CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
//                    FROM dbo.Calendar2026 tr
//                    JOIN dbo.Target02 tc
//                      ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                     AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                    WHERE tr.[FullDate] = {start}
//                ").AsNoTracking();
//                    }

//                    var row = await q.FirstOrDefaultAsync();
//                    dayTarget = row?.DayTarget ?? 0m;
//                    monthTarget = row?.MonthTarget ?? 0m;
//                }
//                else
//                {
//                    var startYM = startDate.Year * 100 + startDate.Month;
//                    var endYM = endDate.Year * 100 + endDate.Month;

//                    var targetRows = _context.Target02
//                        .FromSqlInterpolated($@"
//                    SELECT *
//                    FROM dbo.Target02
//                    WHERE
//                        (
//                            TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
//                            + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
//                        ) BETWEEN {startYM} AND {endYM}
//                ")
//                        .AsNoTracking();

//                    if (bc != null)
//                        targetRows = targetRows.Where(t => (t.SOff ?? "").Trim() == bc);

//                    monthTarget = await targetRows.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
//                }

//                var target = (tf == "TODAY") ? dayTarget : monthTarget;

//                var achievedPercentage = SafePct(invoiceTotalSales, target);
//                var remaining = target - invoiceTotalSales;
//                var remainingPercentage = SafePct(Math.Abs(remaining), target);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe = tf,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode = bc,
//                    data = new
//                    {
//                        orderCount,
//                        invoiceCount,

//                        totalSales = Math.Round(totalSales, 2),
//                        grossSales = Math.Round(grossSales, 2),
//                        invoicetotalSales = Math.Round(invoiceTotalSales, 2),
//                        allSales = Math.Round(totalSales, 2),

//                        subTotal2 = Math.Round(subTotalVendor, 2),
//                        subTotal4 = Math.Round(subTotalSofico, 2),

//                        totalDiscount = Math.Round(totalDiscount, 2),
//                        discountPercentage,

//                        @return = Math.Round(returnAbs, 2),
//                        returnPercentage,

//                        returnExpired = Math.Round(expiredAbs, 2),
//                        returnExpiredPctFromInvoice,
//                        returnExpiredPctFromReturn,

//                        dayTarget = Math.Round(dayTarget, 2),
//                        monthTarget = Math.Round(monthTarget, 2),
//                        target = Math.Round(target, 2),

//                        achievedPercentage = Math.Round(achievedPercentage, 2),
//                        remaining = Math.Round(remaining, 2),
//                        remainingPercentage = Math.Round(remainingPercentage, 2),

//                        sd = 0m,
//                        stp = 0m,
//                        stpPercentage = 0m,

//                        timeframe = tf
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching sales widget period");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }
//        [HttpGet("sales/by-order")]
//        public async Task<IActionResult> GetSalesByOrder(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] string? branchCode = null)
//        {
//            try
//            {
//                IQueryable<ZVA05Entity> invoiceLines = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkErdat.HasValue && x.VbrkVbeln != null);

//                if (month.HasValue && year.HasValue)
//                {
//                    invoiceLines = invoiceLines.Where(x =>
//                        x.VbrkErdat!.Value.Year == year.Value &&
//                        x.VbrkErdat!.Value.Month == month.Value);
//                }
//                else
//                {
//                    var targetDate = (date ?? DateTime.Today).Date;
//                    invoiceLines = invoiceLines.Where(x => x.VbrkErdat!.Value.Date == targetDate);
//                }

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    invoiceLines = invoiceLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                }

//                var results = await invoiceLines
//                    .GroupBy(x => new { x.VbrkVbeln, d = x.VbrkErdat!.Value.Date })
//                    .Select(g => new
//                    {
//                        vbrkVbeln = g.Key.VbrkVbeln,
//                        erdat = g.Key.d.ToString("yyyy-MM-dd"),
//                        totalInvoicePerVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
//                        branchCode = g.Max(x => x.Vkbur),
//                        branchName = g.Max(x => x.TvkbtBezei)
//                    })
//                    .ToListAsync();

//                var totalInvoicePerDay = results.Sum(x => x.totalInvoicePerVbrkVbeln);

//                var grossSalesPerDay = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                return Ok(new
//                {
//                    success = true,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    month,
//                    year,
//                    branchCode,
//                    totalInvoicePerDay = Math.Round(totalInvoicePerDay, 2),
//                    grossSalesPerDay = Math.Round(grossSalesPerDay, 2),
//                    totalInvoices = results.Count,
//                    data = results.OrderBy(x => x.erdat).ThenByDescending(x => x.totalInvoicePerVbrkVbeln).ToList()
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching invoice sales by order");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("invoice-sales/by-invoice")]
//        public async Task<IActionResult> GetInvoiceSalesByInvoice(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null)
//        {
//            try
//            {
//                var dayStart = (date ?? DateTime.Today).Date;
//                var dayEnd = dayStart.AddDays(1);

//                IQueryable<ZVA05Entity> invoiceBase = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkVbeln != null
//                                && x.VbrkErdat.HasValue
//                                && x.VbrkErdat.Value >= dayStart
//                                && x.VbrkErdat.Value < dayEnd);

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    invoiceBase = invoiceBase.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                }

//                var invoiceHeaders = invoiceBase
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => new
//                    {
//                        vbrkVbrkVbeln = g.Key,
//                        VbrkErdat = dayStart,
//                        totalSalesPerVbrkVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
//                        branchCode = g.Max(x => x.Vkbur),
//                        branchName = g.Max(x => x.TvkbtBezei)
//                    });

//                var results = await invoiceHeaders
//                    .OrderByDescending(x => x.totalSalesPerVbrkVbrkVbeln)
//                    .ToListAsync();

//                var totalSalesPerDay = results.Sum(x => x.totalSalesPerVbrkVbrkVbeln);

//                return Ok(new
//                {
//                    success = true,
//                    date = dayStart.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalInvoiceSalesPerDay = Math.Round(totalSalesPerDay, 2),
//                    totalInvoices = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching invoice sales by invoice");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Branchs

//        [HttpGet("sales/by-branch")]
//        public async Task<IActionResult> GetSalesByBranch([FromQuery] DateTime? date = null)
//        {
//            try
//            {
//                var targetDate = (date ?? DateTime.Today).Date;

//                var salesLines = _context.ZVA05Data
//                    .Where(x => x.VbrkErdat.HasValue && x.VbrkErdat.Value.Date == targetDate && x.VbrkVbeln != null);

//                var headersQuery = salesLines
//                    .GroupBy(x => new { Vkbur = x.Vkbur, Name = x.TvkbtBezei, VbrkVbeln = x.VbrkVbeln! })
//                    .Select(g => new
//                    {
//                        g.Key.Vkbur,
//                        BranchName = g.Key.Name,
//                        VbrkVbeln = g.Key.VbrkVbeln,
//                        Netwr = g.Max(x => x.Netwr ?? 0m)
//                    });

//                var headers = await headersQuery.ToListAsync();

//                var results = headers
//                    .GroupBy(x => new { x.Vkbur, x.BranchName })
//                    .Select(g => new
//                    {
//                        branchCode = g.Key.Vkbur,
//                        branchName = g.Key.BranchName,
//                        totalSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                        orderCount = g.Select(x => x.VbrkVbeln).Distinct().Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .ToList();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    date = targetDate.ToString("yyyy-MM-dd"),
//                    totalSales = Math.Round(totalSales, 2),
//                    totalBranches = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching sales by branch");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Summary daily monthly data-range

//        [HttpGet("summary/daily")]
//        public async Task<IActionResult> GetDailySummary([FromQuery] DateTime? date = null)
//        {
//            try
//            {
//                var targetDate = (date ?? DateTime.Today).Date;

//                var salesLines = _context.ZVA05Data
//                    .Where(x => x.VbrkErdat.HasValue && x.VbrkErdat.Value.Date == targetDate && x.VbrkVbeln != null);

//                var invoiceLines = _context.ZVA05Data
//                    .Where(x => x.VbrkVbeln != null
//                                && x.VbrkErdat.HasValue
//                                && x.VbrkErdat.Value.Date == targetDate);

//                var salesHeaders = salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m));

//                var invoiceHeaders = invoiceLines
//                    .Where(x => x.VbrkVbeln != null)
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m));

//                var totalSales = await salesHeaders.SumAsync(x => (decimal?)x) ?? 0m;
//                var totalInvoiceSales = await invoiceHeaders.SumAsync(x => (decimal?)x) ?? 0m;

//                var totalOrders = await salesLines
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                var totalInvoices = await invoiceLines
//                    .Where(x => x.VbrkVbeln != null)
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                var totalBranches = await salesLines
//                    .Where(x => x.Vkbur != null)
//                    .Select(x => x.Vkbur!)
//                    .Distinct()
//                    .CountAsync();

//                var totalItems = await salesLines
//                    .Where(x => x.Matnr != null)
//                    .Select(x => x.Matnr!)
//                    .Distinct()
//                    .CountAsync();

//                if (totalOrders == 0 && totalInvoices == 0)
//                {
//                    return Ok(new
//                    {
//                        success = true,
//                        date = targetDate.ToString("yyyy-MM-dd"),
//                        message = "No data found for this date",
//                        data = new
//                        {
//                            totalSales = 0,
//                            totalInvoiceSales = 0,
//                            totalOrders = 0,
//                            totalInvoices = 0,
//                            totalBranches = 0,
//                            totalItems = 0
//                        }
//                    });
//                }

//                return Ok(new
//                {
//                    success = true,
//                    date = targetDate.ToString("yyyy-MM-dd"),
//                    data = new
//                    {
//                        totalSales = Math.Round(totalSales, 2),
//                        totalInvoiceSales = Math.Round(totalInvoiceSales, 2),
//                        totalOrders,
//                        totalInvoices,
//                        totalBranches,
//                        totalItems
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching daily summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("summary/monthly")]
//        public async Task<IActionResult> GetMonthlySummary([FromQuery] int? year = null, [FromQuery] int? month = null)
//        {
//            try
//            {
//                var targetYear = year ?? DateTime.Now.Year;
//                var targetMonth = month ?? DateTime.Now.Month;

//                var salesLines = _context.ZVA05Data
//                    .Where(x => x.VbrkErdat.HasValue &&
//                                x.VbrkErdat.Value.Year == targetYear &&
//                                x.VbrkErdat.Value.Month == targetMonth &&
//                                x.VbrkVbeln != null);

//                var invoiceLines = _context.ZVA05Data
//                    .Where(x => x.VbrkVbeln != null
//                                && x.VbrkErdat.HasValue
//                                && x.VbrkErdat.Value.Year == targetYear
//                                && x.VbrkErdat.Value.Month == targetMonth);

//                var salesDaily = await salesLines
//                    .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                    .Select(g => new { g.Key.d, Netwr = g.Max(x => x.Netwr ?? 0m) })
//                    .GroupBy(x => x.d)
//                    .Select(g => new
//                    {
//                        date = g.Key.ToString("yyyy-MM-dd"),
//                        sales = Math.Round(g.Sum(x => x.Netwr), 2),
//                        orders = g.Count()
//                    })
//                    .OrderBy(x => x.date)
//                    .ToListAsync();

//                var invoiceDaily = await invoiceLines
//                    .Where(x => x.VbrkVbeln != null)
//                    .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                    .Select(g => new { g.Key.d, Netwr = g.Max(x => x.VbrkNetwr ?? 0m) })
//                    .GroupBy(x => x.d)
//                    .Select(g => new
//                    {
//                        date = g.Key.ToString("yyyy-MM-dd"),
//                        invoiceSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                        invoices = g.Count()
//                    })
//                    .OrderBy(x => x.date)
//                    .ToListAsync();

//                if (!salesDaily.Any() && !invoiceDaily.Any())
//                {
//                    return Ok(new
//                    {
//                        success = true,
//                        year = targetYear,
//                        month = targetMonth,
//                        message = "No data found for this month",
//                        data = new
//                        {
//                            totalSales = 0,
//                            totalInvoiceSales = 0,
//                            totalOrders = 0,
//                            totalInvoices = 0,
//                            dailyBreakdown = new List<object>()
//                        }
//                    });
//                }

//                var allDates = salesDaily.Select(x => x.date)
//                    .Union(invoiceDaily.Select(x => x.date))
//                    .Distinct()
//                    .OrderBy(x => x)
//                    .ToList();

//                var merged = allDates.Select(d =>
//                {
//                    var s = salesDaily.FirstOrDefault(x => x.date == d);
//                    var i = invoiceDaily.FirstOrDefault(x => x.date == d);

//                    return new
//                    {
//                        day = DateTime.Parse(d).Day,
//                        sales = s?.sales ?? 0m,
//                        invoiceSales = i?.invoiceSales ?? 0m,
//                        orders = s?.orders ?? 0,
//                        invoices = i?.invoices ?? 0
//                    };
//                }).OrderBy(x => x.day).ToList();

//                var totalSales = salesDaily.Sum(x => x.sales);
//                var totalInvoiceSales = invoiceDaily.Sum(x => x.invoiceSales);
//                var totalOrders = salesDaily.Sum(x => x.orders);
//                var totalInvoices = invoiceDaily.Sum(x => x.invoices);

//                return Ok(new
//                {
//                    success = true,
//                    year = targetYear,
//                    month = targetMonth,
//                    data = new
//                    {
//                        totalSales = Math.Round(totalSales, 2),
//                        totalInvoiceSales = Math.Round(totalInvoiceSales, 2),
//                        totalOrders,
//                        totalInvoices,
//                        dailyBreakdown = merged
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching monthly summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("summary/date-range")]
//        public async Task<IActionResult> GetDateRangeSummary([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
//        {
//            try
//            {
//                if (startDate > endDate)
//                    return BadRequest(new { success = false, error = "Start date must be before end date" });

//                var salesLines = _context.ZVA05Data
//                    .Where(x => x.VbrkErdat.HasValue &&
//                                x.VbrkErdat.Value.Date >= startDate.Date &&
//                                x.VbrkErdat.Value.Date <= endDate.Date &&
//                                x.VbrkVbeln != null);

//                var invoiceLines = _context.ZVA05Data
//                    .Where(x => x.VbrkVbeln != null
//                                && x.VbrkErdat.HasValue
//                                && x.VbrkErdat.Value.Date >= startDate.Date
//                                && x.VbrkErdat.Value.Date <= endDate.Date);

//                var salesDaily = await salesLines
//                    .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                    .Select(g => new { g.Key.d, Netwr = g.Max(x => x.Netwr ?? 0m) })
//                    .GroupBy(x => x.d)
//                    .Select(g => new
//                    {
//                        date = g.Key.ToString("yyyy-MM-dd"),
//                        sales = Math.Round(g.Sum(x => x.Netwr), 2),
//                        orders = g.Count()
//                    })
//                    .OrderBy(x => x.date)
//                    .ToListAsync();

//                var invoiceDaily = await invoiceLines
//                    .Where(x => x.VbrkVbeln != null)
//                    .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                    .Select(g => new { g.Key.d, Netwr = g.Max(x => x.VbrkNetwr ?? 0m) })
//                    .GroupBy(x => x.d)
//                    .Select(g => new
//                    {
//                        date = g.Key.ToString("yyyy-MM-dd"),
//                        invoiceSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                        invoices = g.Count()
//                    })
//                    .OrderBy(x => x.date)
//                    .ToListAsync();

//                if (!salesDaily.Any() && !invoiceDaily.Any())
//                {
//                    return Ok(new
//                    {
//                        success = true,
//                        startDate = startDate.ToString("yyyy-MM-dd"),
//                        endDate = endDate.ToString("yyyy-MM-dd"),
//                        message = "No data found for this date range",
//                        data = new
//                        {
//                            totalSales = 0,
//                            totalInvoiceSales = 0,
//                            totalOrders = 0,
//                            totalInvoices = 0,
//                            dailyBreakdown = new List<object>()
//                        }
//                    });
//                }

//                var allDates = salesDaily.Select(x => x.date)
//                    .Union(invoiceDaily.Select(x => x.date))
//                    .Distinct()
//                    .OrderBy(x => x)
//                    .ToList();

//                var merged = allDates.Select(d =>
//                {
//                    var s = salesDaily.FirstOrDefault(x => x.date == d);
//                    var i = invoiceDaily.FirstOrDefault(x => x.date == d);

//                    return new
//                    {
//                        date = d,
//                        sales = s?.sales ?? 0m,
//                        invoiceSales = i?.invoiceSales ?? 0m,
//                        orders = s?.orders ?? 0,
//                        invoices = i?.invoices ?? 0
//                    };
//                }).ToList();

//                return Ok(new
//                {
//                    success = true,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    data = new
//                    {
//                        totalSales = Math.Round(salesDaily.Sum(x => x.sales), 2),
//                        totalInvoiceSales = Math.Round(invoiceDaily.Sum(x => x.invoiceSales), 2),
//                        totalOrders = salesDaily.Sum(x => x.orders),
//                        totalInvoices = invoiceDaily.Sum(x => x.invoices),
//                        totalDays = allDates.Count,
//                        dailyBreakdown = merged
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching date range summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Top vendors and Top items (ON BILLING + VbrpNetwr)

//        [HttpGet("sales/top-items")]
//        public async Task<IActionResult> GetTopItemsOnBilling(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] int top = 10)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                var today = DateTime.Today;

//                if (!string.IsNullOrEmpty(timeframe) && timeframe != "Today")
//                {
//                    startDate = timeframe switch
//                    {
//                        "MTD" => new DateTime(today.Year, today.Month, 1),
//                        "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                        "YTD" => new DateTime(today.Year, 1, 1),
//                        _ => today
//                    };
//                    endDate = today;
//                }
//                else
//                {
//                    startDate = (date?.Date ?? today);
//                    endDate = startDate;
//                }

//                var start = startDate.Date;
//                var endExclusive = endDate.Date.AddDays(1);

//                IQueryable<ZVA05Entity> query = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x =>
//                        x.VbrkVbeln != null &&
//                        x.VbrkErdat.HasValue &&
//                        x.VbrkErdat.Value >= start &&
//                        x.VbrkErdat.Value < endExclusive &&
//                        x.Matnr != null
//                    );

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    query = query.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                }

//                var results = await query
//                    .GroupBy(x => new { itemCode = x.Matnr, itemName = x.Arktx })
//                    .Select(g => new
//                    {
//                        itemCode = g.Key.itemCode,
//                        itemName = g.Key.itemName,
//                        totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m, 2),
//                        lineCount = g.Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .Take(top)
//                    .ToListAsync();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    startDate = start.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalSales = Math.Round(totalSales, 2),
//                    topItemsCount = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching top items (billing / VbrpNetwr)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("sales/top-vendors")]
//        public async Task<IActionResult> GetTopVendorsOnBilling(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] int top = 10)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                var today = DateTime.Today;

//                if (!string.IsNullOrEmpty(timeframe) && timeframe != "Today")
//                {
//                    startDate = timeframe switch
//                    {
//                        "MTD" => new DateTime(today.Year, today.Month, 1),
//                        "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                        "YTD" => new DateTime(today.Year, 1, 1),
//                        _ => today
//                    };
//                    endDate = today;
//                }
//                else
//                {
//                    startDate = (date?.Date ?? today);
//                    endDate = startDate;
//                }

//                var start = startDate.Date;
//                var endExclusive = endDate.Date.AddDays(1);

//                IQueryable<ZVA05Entity> query = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x =>
//                        x.VbrkVbeln != null &&
//                        x.VbrkErdat.HasValue &&
//                        x.VbrkErdat.Value >= start &&
//                        x.VbrkErdat.Value < endExclusive &&
//                        x.VbapMatkl != null
//                    );

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    query = query.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                }

//                var results = await query
//                    .GroupBy(x => new { vendorCode = x.VbapMatkl, vendorName = x.T023tWgbez })
//                    .Select(g => new
//                    {
//                        vendorCode = g.Key.vendorCode,
//                        vendorName = g.Key.vendorName,
//                        totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m, 2),
//                        lineCount = g.Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .Take(top)
//                    .ToListAsync();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    startDate = start.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalSales = Math.Round(totalSales, 2),
//                    topVendorsCount = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching top vendors (billing / VbrpNetwr)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        [HttpPost("sync")]
//        public async Task<IActionResult> SyncData([FromBody] ODataRequest request)
//        {
//            try
//            {
//                if (request.StartDate > request.EndDate)
//                    return BadRequest(new { success = false, error = "Start date > End date" });

//                if (request.StartDate < new DateTime(2020, 1, 1) || request.EndDate > DateTime.Now.AddDays(1))
//                    return BadRequest(new { success = false, error = "Invalid date range" });

//                _logger.LogInformation($"🔄 Sync: {request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd}");

//                var result = await _odataService.FetchAndSaveDataAsync(request);

//                return result.Success ? Ok(result) : BadRequest(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in sync");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }
//    }
//}
//#endregion

#region with filter monthly target DCHL and from to CONTROLLER
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using DBSales.Services;
//using DBSales.Models;
//using DBSales.DTOs;

//namespace DBSales.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class DataSyncController : ControllerBase
//    {
//        private readonly ODataService _odataService;
//        private readonly AppDbContext _context;
//        private readonly ILogger<DataSyncController> _logger;
//        private readonly TargetService _targetService;

//        public DataSyncController(
//            ODataService odataService,
//            AppDbContext context,
//            ILogger<DataSyncController> logger,
//            TargetService targetService)
//        {
//            _odataService = odataService;
//            _context = context;
//            _logger = logger;
//            _targetService = targetService;
//        }

//        #region Helpers

//        private bool TryResolveAdvancedDateRange(
//            string? filterMode,
//            int? month,
//            int? year,
//            DateTime? fromDate,
//            DateTime? toDate,
//            out DateTime startDate,
//            out DateTime endDate,
//            out string? resolvedMode,
//            out string? error)
//        {
//            startDate = default;
//            endDate = default;
//            resolvedMode = null;
//            error = null;

//            var mode = (filterMode ?? "").Trim().ToLowerInvariant();

//            if (string.IsNullOrWhiteSpace(mode))
//                return false;

//            if (mode == "monthly" || mode == "month")
//            {
//                if (!month.HasValue || !year.HasValue)
//                {
//                    error = "month and year are required for monthly filter.";
//                    return true;
//                }

//                if (month.Value < 1 || month.Value > 12)
//                {
//                    error = "month must be between 1 and 12.";
//                    return true;
//                }

//                startDate = new DateTime(year.Value, month.Value, 1);
//                endDate = new DateTime(year.Value, month.Value, DateTime.DaysInMonth(year.Value, month.Value));
//                resolvedMode = "monthly";
//                return true;
//            }

//            if (mode == "range")
//            {
//                if (!fromDate.HasValue || !toDate.HasValue)
//                {
//                    error = "fromDate and toDate are required for range filter.";
//                    return true;
//                }

//                var start = fromDate.Value.Date;
//                var end = toDate.Value.Date;

//                if (start > end)
//                {
//                    var temp = start;
//                    start = end;
//                    end = temp;
//                }

//                if (start.Year != end.Year || start.Month != end.Month)
//                {
//                    error = "Range filter must be within the same month only.";
//                    return true;
//                }

//                startDate = start;
//                endDate = end;
//                resolvedMode = "range";
//                return true;
//            }

//            error = "Invalid filterMode. Use monthly or range.";
//            return true;
//        }

//        private (DateTime startDate, DateTime endDate) ResolveLegacyTimeframe(
//            string? timeframe,
//            DateTime? date = null)
//        {
//            var today = DateTime.Today;
//            var tf = (timeframe ?? "Today").Trim();

//            if (tf.Equals("Today", StringComparison.OrdinalIgnoreCase))
//            {
//                var d = (date ?? today).Date;
//                return (d, d);
//            }

//            var startDate = tf switch
//            {
//                "MTD" => new DateTime(today.Year, today.Month, 1),
//                "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                "YTD" => new DateTime(today.Year, 1, 1),
//                _ => today
//            };

//            return (startDate, today);
//        }

//        private IQueryable<ZVA05Entity> ApplyDateAndBranchFilter(
//            IQueryable<ZVA05Entity> query,
//            DateTime startDate,
//            DateTime endDate,
//            string? branchCode = null)
//        {
//            var start = startDate.Date;
//            var endExclusive = endDate.Date.AddDays(1);

//            query = query.Where(x =>
//                x.VbrkErdat.HasValue &&
//                x.VbrkErdat.Value >= start &&
//                x.VbrkErdat.Value < endExclusive);

//            if (!string.IsNullOrWhiteSpace(branchCode))
//            {
//                var bc = branchCode.Trim();
//                query = query.Where(x => (x.Vkbur ?? "").Trim() == bc);
//            }

//            return query;
//        }

//        private async Task<object> BuildSummaryDataAsync(DateTime startDate, DateTime endDate, string? branchCode = null)
//        {
//            var salesLines = ApplyDateAndBranchFilter(
//                    _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                    startDate,
//                    endDate,
//                    branchCode)
//                .AsNoTracking();

//            var invoiceLines = ApplyDateAndBranchFilter(
//                    _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                    startDate,
//                    endDate,
//                    branchCode)
//                .AsNoTracking();

//            var salesDaily = await salesLines
//                .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                .Select(g => new { g.Key.d, Netwr = g.Max(x => x.Netwr ?? 0m) })
//                .GroupBy(x => x.d)
//                .Select(g => new
//                {
//                    date = g.Key.ToString("yyyy-MM-dd"),
//                    sales = Math.Round(g.Sum(x => x.Netwr), 2),
//                    orders = g.Count()
//                })
//                .OrderBy(x => x.date)
//                .ToListAsync();

//            var invoiceDaily = await invoiceLines
//                .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                .Select(g => new { g.Key.d, Netwr = g.Max(x => x.VbrkNetwr ?? 0m) })
//                .GroupBy(x => x.d)
//                .Select(g => new
//                {
//                    date = g.Key.ToString("yyyy-MM-dd"),
//                    invoiceSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                    invoices = g.Count()
//                })
//                .OrderBy(x => x.date)
//                .ToListAsync();

//            var allDates = salesDaily.Select(x => x.date)
//                .Union(invoiceDaily.Select(x => x.date))
//                .Distinct()
//                .OrderBy(x => x)
//                .ToList();

//            var merged = allDates.Select(d =>
//            {
//                var s = salesDaily.FirstOrDefault(x => x.date == d);
//                var i = invoiceDaily.FirstOrDefault(x => x.date == d);

//                return new
//                {
//                    date = d,
//                    day = DateTime.Parse(d).Day,
//                    sales = s?.sales ?? 0m,
//                    invoiceSales = i?.invoiceSales ?? 0m,
//                    orders = s?.orders ?? 0,
//                    invoices = i?.invoices ?? 0
//                };
//            }).ToList();

//            return new
//            {
//                totalSales = Math.Round(salesDaily.Sum(x => x.sales), 2),
//                totalInvoiceSales = Math.Round(invoiceDaily.Sum(x => x.invoiceSales), 2),
//                totalOrders = salesDaily.Sum(x => x.orders),
//                totalInvoices = invoiceDaily.Sum(x => x.invoices),
//                totalDays = allDates.Count,
//                dailyBreakdown = merged
//            };
//        }

//        private async Task<(decimal retail, decimal hospital, decimal cosmetics)> GetSectorTargetsAsync(
//            DateTime startDate,
//            DateTime endDate,
//            string? branchCode,
//            bool hasAdvanced,
//            string? resolvedMode,
//            string? timeframe)
//        {
//            var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

//            async Task<decimal> GetSectorMonthTargetSumAsync(string dchl, DateTime from, DateTime to, string? bc2)
//            {
//                var startYM = from.Year * 100 + from.Month;
//                var endYM = to.Year * 100 + to.Month;

//                IQueryable<Target02Entity> q = _context.Target02
//                    .FromSqlInterpolated($@"
//                        SELECT *
//                        FROM dbo.Target02
//                        WHERE
//                            (
//                                TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
//                                + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
//                            ) BETWEEN {startYM} AND {endYM}
//                            AND LTRIM(RTRIM([DChl])) = {dchl}
//                    ")
//                    .AsNoTracking();

//                if (bc2 != null)
//                    q = q.Where(x => (x.SOff ?? "").Trim() == bc2);

//                return await q.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
//            }

//            async Task<decimal> GetSectorDayRangeTargetAsync(string dchl, DateTime from, DateTime to, string? bc2)
//            {
//                IQueryable<DayTargetDto> q;

//                if (bc2 != null)
//                {
//                    q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                        SELECT
//                            CAST({to.Date} AS date) AS FullDate,
//                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                            CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget,
//                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres
//                        FROM dbo.Calendar2026 tr
//                        JOIN dbo.Target02 tc
//                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                        WHERE tr.[FullDate] >= {from.Date}
//                          AND tr.[FullDate] <= {to.Date}
//                          AND LTRIM(RTRIM(tc.[DChl])) = {dchl}
//                          AND LTRIM(RTRIM(tc.[SOff#])) = {bc2}
//                    ").AsNoTracking();
//                }
//                else
//                {
//                    q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                        SELECT
//                            CAST({to.Date} AS date) AS FullDate,
//                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                            CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget,
//                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres
//                        FROM dbo.Calendar2026 tr
//                        JOIN dbo.Target02 tc
//                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                        WHERE tr.[FullDate] >= {from.Date}
//                          AND tr.[FullDate] <= {to.Date}
//                          AND LTRIM(RTRIM(tc.[DChl])) = {dchl}
//                    ").AsNoTracking();
//                }

//                var row = await q.FirstOrDefaultAsync();
//                return row?.DayTarget ?? 0m;
//            }

//            decimal retail = 0m;
//            decimal hospital = 0m;
//            decimal cosmetics = 0m;

//            if (hasAdvanced)
//            {
//                if (resolvedMode == "monthly")
//                {
//                    retail = await GetSectorMonthTargetSumAsync("10", startDate, endDate, bc);
//                    hospital = await GetSectorMonthTargetSumAsync("20", startDate, endDate, bc);
//                    cosmetics = await GetSectorMonthTargetSumAsync("30", startDate, endDate, bc);
//                }
//                else if (resolvedMode == "range")
//                {
//                    retail = await GetSectorDayRangeTargetAsync("10", startDate, endDate, bc);
//                    hospital = await GetSectorDayRangeTargetAsync("20", startDate, endDate, bc);
//                    cosmetics = await GetSectorDayRangeTargetAsync("30", startDate, endDate, bc);
//                }
//            }
//            else
//            {
//                var tf = (timeframe ?? "").Trim().ToUpperInvariant();

//                if (tf == "TODAY")
//                {
//                    retail = await GetSectorDayRangeTargetAsync("10", startDate, endDate, bc);
//                    hospital = await GetSectorDayRangeTargetAsync("20", startDate, endDate, bc);
//                    cosmetics = await GetSectorDayRangeTargetAsync("30", startDate, endDate, bc);
//                }
//                else
//                {
//                    retail = await GetSectorMonthTargetSumAsync("10", startDate, endDate, bc);
//                    hospital = await GetSectorMonthTargetSumAsync("20", startDate, endDate, bc);
//                    cosmetics = await GetSectorMonthTargetSumAsync("30", startDate, endDate, bc);
//                }
//            }

//            return (retail, hospital, cosmetics);
//        }

//        #endregion

//        #region CLIENTS KPI

//        [HttpGet("widget/kpi/clients")]
//        public async Task<IActionResult> GetClientsKpi(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var start = startDate.Date;
//                var endExclusive = endDate.Date.AddDays(1);

//                var allCustomers = await _context.SoficoCosmetics
//                    .AsNoTracking()
//                    .Where(x => x.Customer != null && x.Customer != "")
//                    .Select(x => x.Customer!.Trim())
//                    .Distinct()
//                    .CountAsync();

//                IQueryable<string> activeQuery = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x =>
//                        x.Kunnr != null &&
//                        x.Kunnr != "" &&
//                        x.VbrkVbeln != null &&
//                        x.VbrkErdat.HasValue &&
//                        x.VbrkErdat.Value >= start &&
//                        x.VbrkErdat.Value < endExclusive)
//                    .Select(x => x.Kunnr!.Trim())
//                    .Distinct();

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    activeQuery = _context.ZVA05Data
//                        .AsNoTracking()
//                        .Where(x =>
//                            x.Kunnr != null &&
//                            x.Kunnr != "" &&
//                            x.VbrkVbeln != null &&
//                            x.VbrkErdat.HasValue &&
//                            x.VbrkErdat.Value >= start &&
//                            x.VbrkErdat.Value < endExclusive &&
//                            (x.Vkbur ?? "").Trim() == bc)
//                        .Select(x => x.Kunnr!.Trim())
//                        .Distinct();
//                }

//                var activeCustomers = await activeQuery.CountAsync();
//                var inactiveCustomers = Math.Max(0, allCustomers - activeCustomers);

//                var activePct = allCustomers == 0
//                    ? 0m
//                    : Math.Round((activeCustomers * 100m) / allCustomers, 2);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data = new
//                    {
//                        all = allCustomers,
//                        active = activeCustomers,
//                        inactive = inactiveCustomers,
//                        activePct
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching Clients KPI");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region OURS

//        [HttpGet("sales/ours")]
//        public async Task<IActionResult> GetOursOnBilling_NoGroupBy(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var codes = new[] { "MC0027", "MC0078", "MD0141", "MD0172", "MD0173", "MD0227", "MD0231" };

//                static decimal SafePct(decimal part, decimal total)
//                    => total <= 0m ? 0m : Math.Round((part * 100m) / total, 2);

//                IQueryable<ZVA05Entity> baseQ = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.VbapMatkl != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var retailNetTotal = await baseQ
//                    .Where(x => (x.Vtweg ?? "").Trim() == "10")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                retailNetTotal = Math.Round(retailNetTotal, 2);

//                var totalInvoice = await baseQ
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                totalInvoice = Math.Round(totalInvoice, 2);

//                var result = new List<(string code, string name, int clients, decimal value, decimal percentage)>();

//                foreach (var raw in codes)
//                {
//                    var code = raw.Trim();
//                    var q = baseQ.Where(x => (x.VbapMatkl ?? "").Trim() == code);

//                    var nameRaw = await q
//                        .Select(x => (x.T023tWgbez ?? "").Trim())
//                        .Where(n => n != "")
//                        .MaxAsync();

//                    var name = string.IsNullOrWhiteSpace(nameRaw) ? code : nameRaw;

//                    var clients = await q
//                        .Where(x => x.Kunnr != null && x.Kunnr != "")
//                        .Select(x => x.Kunnr!.Trim())
//                        .Distinct()
//                        .CountAsync();

//                    var value = await q.SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;
//                    var roundedValue = Math.Round(value, 2);

//                    result.Add((
//                        code: code,
//                        name: name,
//                        clients: clients,
//                        value: roundedValue,
//                        percentage: SafePct(roundedValue, totalInvoice)
//                    ));
//                }

//                var sofilieCodes = new[] { "MD0172", "MD0173", "MD0227" };
//                var sofilieQ = baseQ.Where(x => sofilieCodes.Contains((x.VbapMatkl ?? "").Trim()));

//                var sofilieClients = await sofilieQ
//                    .Where(x => x.Kunnr != null && x.Kunnr != "")
//                    .Select(x => x.Kunnr!.Trim())
//                    .Distinct()
//                    .CountAsync();

//                var sofilieValue = await sofilieQ.SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;
//                var sofilieRounded = Math.Round(sofilieValue, 2);

//                result = result.Where(r => !sofilieCodes.Contains(r.code)).ToList();

//                result.Add((
//                    code: "SOFILIE",
//                    name: "SOFILIE",
//                    clients: sofilieClients,
//                    value: sofilieRounded,
//                    percentage: SafePct(sofilieRounded, totalInvoice)
//                ));

//                var order = new[] { "MC0027", "MC0078", "MD0141", "SOFILIE", "MD0231" };

//                var ordered = order
//                    .Select(c => result.FirstOrDefault(r => r.code == c))
//                    .Where(r => !string.IsNullOrEmpty(r.code))
//                    .Select(r => new
//                    {
//                        code = r.code,
//                        name = r.name,
//                        clients = r.clients,
//                        value = r.value,
//                        percentage = r.percentage
//                    })
//                    .ToList();

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totals = new
//                    {
//                        retailNetTotal,
//                        totalInvoice
//                    },
//                    data = ordered
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching OURS (no groupby)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region statistics

//        [HttpGet("widget/statistics")]
//        public async Task<IActionResult> GetStatisticsWidget(
//            [FromQuery] string timeframe = "Today",
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null,
//            [FromQuery] DateTime? date = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var invoiceLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var totalGross = await salesLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalSales = await salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var totalInvoice = await invoiceLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var totalVendorDiscount = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi2 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalSoficoDiscount = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi4 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalDiscount = totalVendorDiscount + totalSoficoDiscount;

//                static decimal Pct(decimal part, decimal total)
//                    => total == 0m ? 0m : Math.Round((part * 100m) / total, 2);

//                async Task<(decimal gross, decimal sales, decimal bl, decimal vendorDiscount, decimal soficoDiscount, decimal totalDiscount)> SectorAsync(string vtweg)
//                {
//                    var v = vtweg.Trim();

//                    var gross = await salesLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi1 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var sales = await salesLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .GroupBy(x => x.VbrkVbeln!)
//                        .Select(g => g.Max(x => x.Netwr ?? 0m))
//                        .SumAsync(x => (decimal?)x) ?? 0m;

//                    var bl = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .GroupBy(x => x.VbrkVbeln!)
//                        .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                        .SumAsync(x => (decimal?)x) ?? 0m;

//                    var vendorDiscount = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi2 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var soficoDiscount = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi4 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var td = vendorDiscount + soficoDiscount;
//                    return (gross, sales, bl, vendorDiscount, soficoDiscount, td);
//                }

//                var retail = await SectorAsync("10");
//                var hospital = await SectorAsync("20");
//                var cosmetics = await SectorAsync("30");
//                var sd = await SectorAsync("40");
//                var tender = await SectorAsync("50");
//                var clinic = await SectorAsync("70");

//                decimal R(decimal x) => Math.Round(x, 2);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data = new
//                    {
//                        retail = new
//                        {
//                            gross = R(retail.gross),
//                            sales = R(retail.sales),
//                            bl = R(retail.bl),
//                            vendorDiscount = R(retail.vendorDiscount),
//                            soficoDiscount = R(retail.soficoDiscount),
//                            totalDiscount = R(retail.totalDiscount)
//                        },
//                        sd = new
//                        {
//                            gross = R(sd.gross),
//                            sales = R(sd.sales),
//                            bl = R(sd.bl),
//                            vendorDiscount = R(sd.vendorDiscount),
//                            soficoDiscount = R(sd.soficoDiscount),
//                            totalDiscount = R(sd.totalDiscount)
//                        },
//                        cosmetics = new
//                        {
//                            gross = R(cosmetics.gross),
//                            sales = R(cosmetics.sales),
//                            bl = R(cosmetics.bl),
//                            vendorDiscount = R(cosmetics.vendorDiscount),
//                            soficoDiscount = R(cosmetics.soficoDiscount),
//                            totalDiscount = R(cosmetics.totalDiscount)
//                        },
//                        hospital = new
//                        {
//                            gross = R(hospital.gross),
//                            sales = R(hospital.sales),
//                            bl = R(hospital.bl),
//                            vendorDiscount = R(hospital.vendorDiscount),
//                            soficoDiscount = R(hospital.soficoDiscount),
//                            totalDiscount = R(hospital.totalDiscount)
//                        },
//                        tender = new
//                        {
//                            gross = R(tender.gross),
//                            sales = R(tender.sales),
//                            bl = R(tender.bl),
//                            vendorDiscount = R(tender.vendorDiscount),
//                            soficoDiscount = R(tender.soficoDiscount),
//                            totalDiscount = R(tender.totalDiscount)
//                        },
//                        clinic = new
//                        {
//                            gross = R(clinic.gross),
//                            sales = R(clinic.sales),
//                            bl = R(clinic.bl),
//                            vendorDiscount = R(clinic.vendorDiscount),
//                            soficoDiscount = R(clinic.soficoDiscount),
//                            totalDiscount = R(clinic.totalDiscount)
//                        },

//                        retailPct = new
//                        {
//                            gross = Pct(retail.gross, totalGross),
//                            sales = Pct(retail.sales, totalSales),
//                            bl = Pct(retail.bl, totalInvoice),
//                            vendorDiscount = Pct(retail.vendorDiscount, retail.gross),
//                            soficoDiscount = Pct(retail.soficoDiscount, retail.gross),
//                            totalDiscount = Pct(retail.totalDiscount, retail.gross)
//                        },
//                        sdPct = new
//                        {
//                            gross = Pct(sd.gross, totalGross),
//                            sales = Pct(sd.sales, totalSales),
//                            bl = Pct(sd.bl, totalInvoice),
//                            vendorDiscount = Pct(sd.vendorDiscount, sd.gross),
//                            soficoDiscount = Pct(sd.soficoDiscount, sd.gross),
//                            totalDiscount = Pct(sd.totalDiscount, sd.gross)
//                        },
//                        cosmeticsPct = new
//                        {
//                            gross = Pct(cosmetics.gross, totalGross),
//                            sales = Pct(cosmetics.sales, totalSales),
//                            bl = Pct(cosmetics.bl, totalInvoice),
//                            vendorDiscount = Pct(cosmetics.vendorDiscount, cosmetics.gross),
//                            soficoDiscount = Pct(cosmetics.soficoDiscount, cosmetics.gross),
//                            totalDiscount = Pct(cosmetics.totalDiscount, cosmetics.gross)
//                        },
//                        hospitalPct = new
//                        {
//                            gross = Pct(hospital.gross, totalGross),
//                            sales = Pct(hospital.sales, totalSales),
//                            bl = Pct(hospital.bl, totalInvoice),
//                            vendorDiscount = Pct(hospital.vendorDiscount, hospital.gross),
//                            soficoDiscount = Pct(hospital.soficoDiscount, hospital.gross),
//                            totalDiscount = Pct(hospital.totalDiscount, hospital.gross)
//                        },
//                        tenderPct = new
//                        {
//                            gross = Pct(tender.gross, totalGross),
//                            sales = Pct(tender.sales, totalSales),
//                            bl = Pct(tender.bl, totalInvoice),
//                            vendorDiscount = Pct(tender.vendorDiscount, tender.gross),
//                            soficoDiscount = Pct(tender.soficoDiscount, tender.gross),
//                            totalDiscount = Pct(tender.totalDiscount, tender.gross)
//                        },
//                        clinicPct = new
//                        {
//                            gross = Pct(clinic.gross, totalGross),
//                            sales = Pct(clinic.sales, totalSales),
//                            bl = Pct(clinic.bl, totalInvoice),
//                            vendorDiscount = Pct(clinic.vendorDiscount, clinic.gross),
//                            soficoDiscount = Pct(clinic.soficoDiscount, clinic.gross),
//                            totalDiscount = Pct(clinic.totalDiscount, clinic.gross)
//                        },

//                        totals = new
//                        {
//                            totalGross = R(totalGross),
//                            totalSales = R(totalSales),
//                            totalInvoice = R(totalInvoice),
//                            totalVendorDiscount = R(totalVendorDiscount),
//                            totalSoficoDiscount = R(totalSoficoDiscount),
//                            totalDiscount = R(totalDiscount)
//                        }
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching statistics widget (vtweg breakdown)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Sales Card Today MTD QTD YTD

//        [HttpGet("widget/sales/period")]
//        public async Task<IActionResult> GetSalesWidgetPeriod(
//            [FromQuery] string timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                static decimal SafePct(decimal part, decimal total)
//                    => total == 0 ? 0 : Math.Round((part * 100m) / total, 2);

//                IQueryable<ZVA05Entity> salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        bc)
//                    .AsNoTracking();

//                var totalSales = await salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var orderCount = await salesLines
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                IQueryable<ZVA05Entity> invoiceBase = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        bc)
//                    .AsNoTracking();

//                var invoiceTotalSales = await invoiceBase
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var invoiceCount = await invoiceBase
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                var grossSales = await salesLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var subTotalVendor = await invoiceBase
//                    .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi2 ?? 0m) : 0m)) ?? 0m;

//                var subTotalSofico = await invoiceBase
//                    .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi4 ?? 0m) : 0m)) ?? 0m;

//                var totalDiscount = await invoiceBase
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? ((x.VbrpKzwi2 ?? 0m) + (x.VbrpKzwi4 ?? 0m))
//                            : 0m
//                    )) ?? 0m;

//                var discountPercentage = SafePct(Math.Abs(totalDiscount), invoiceTotalSales);

//                var returnValue = await invoiceBase
//                    .Where(x => (x.Vbtyp ?? "").Trim() == "H")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                var returnAbs = Math.Abs(returnValue);
//                var returnPercentage = SafePct(returnAbs, invoiceTotalSales);

//                var expiredValue = await invoiceBase
//                    .Where(x => (x.Vbtyp ?? "").Trim() == "H")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                var expiredAbs = Math.Abs(expiredValue);
//                var returnExpiredPctFromInvoice = SafePct(expiredAbs, invoiceTotalSales);
//                var returnExpiredPctFromReturn = SafePct(expiredAbs, returnAbs);

//                decimal dayTarget = 0m;
//                decimal monthTarget = 0m;
//                decimal target = 0m;

//                if (hasAdvanced)
//                {
//                    if (resolvedMode == "monthly")
//                    {
//                        var startYM = startDate.Year * 100 + startDate.Month;
//                        var endYM = endDate.Year * 100 + endDate.Month;

//                        var targetRows = _context.Target02
//                            .FromSqlInterpolated($@"
//                                SELECT *
//                                FROM dbo.Target02
//                                WHERE
//                                    (
//                                        TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
//                                        + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
//                                    ) BETWEEN {startYM} AND {endYM}
//                            ")
//                            .AsNoTracking();

//                        if (bc != null)
//                            targetRows = targetRows.Where(t => (t.SOff ?? "").Trim() == bc);

//                        monthTarget = await targetRows.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
//                        dayTarget = 0m;
//                        target = monthTarget;
//                    }
//                    else if (resolvedMode == "range")
//                    {
//                        var targetResult = await _targetService.GetTargetAsync(startDate, endDate, bc);
//                        monthTarget = Math.Round(targetResult.monthTarget, 2);
//                        dayTarget = Math.Round(targetResult.dayTarget, 2);
//                        target = dayTarget;
//                    }
//                }
//                else
//                {
//                    var tf = (timeframe ?? "").Trim().ToUpperInvariant();

//                    if (tf == "TODAY")
//                    {
//                        IQueryable<DayTargetDto> q;
//                        var start = startDate.Date;

//                        if (bc != null)
//                        {
//                            q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                                SELECT
//                                    CAST({start} AS date) AS FullDate,
//                                    CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                                    CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
//                                    CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
//                                FROM dbo.Calendar2026 tr
//                                JOIN dbo.Target02 tc
//                                  ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                                 AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                                WHERE tr.[FullDate] = {start}
//                                  AND LTRIM(RTRIM(tc.[SOff#])) = {bc}
//                            ").AsNoTracking();
//                        }
//                        else
//                        {
//                            q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                                SELECT
//                                    CAST({start} AS date) AS FullDate,
//                                    CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                                    CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
//                                    CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
//                                FROM dbo.Calendar2026 tr
//                                JOIN dbo.Target02 tc
//                                  ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                                 AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                                WHERE tr.[FullDate] = {start}
//                            ").AsNoTracking();
//                        }

//                        var row = await q.FirstOrDefaultAsync();
//                        dayTarget = row?.DayTarget ?? 0m;
//                        monthTarget = row?.MonthTarget ?? 0m;
//                        target = dayTarget;
//                    }
//                    else
//                    {
//                        var startYM = startDate.Year * 100 + startDate.Month;
//                        var endYM = endDate.Year * 100 + endDate.Month;

//                        var targetRows = _context.Target02
//                            .FromSqlInterpolated($@"
//                                SELECT *
//                                FROM dbo.Target02
//                                WHERE
//                                    (
//                                        TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
//                                        + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
//                                    ) BETWEEN {startYM} AND {endYM}
//                            ")
//                            .AsNoTracking();

//                        if (bc != null)
//                            targetRows = targetRows.Where(t => (t.SOff ?? "").Trim() == bc);

//                        monthTarget = await targetRows.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
//                        target = monthTarget;
//                    }
//                }

//                var sectorTargets = await GetSectorTargetsAsync(
//                    startDate,
//                    endDate,
//                    bc,
//                    hasAdvanced,
//                    resolvedMode,
//                    timeframe);

//                var targetRetail = Math.Round(sectorTargets.retail, 2);
//                var targetHospital = Math.Round(sectorTargets.hospital, 2);
//                var targetCosmetics = Math.Round(sectorTargets.cosmetics, 2);

//                var retailActual = await invoiceBase
//                    .Where(x => (x.Vtweg ?? "").Trim() == "10")
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var hospitalActual = await invoiceBase
//                    .Where(x => (x.Vtweg ?? "").Trim() == "20")
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var cosmeticsActual = await invoiceBase
//                    .Where(x => (x.Vtweg ?? "").Trim() == "30")
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var pactTargetRetail = SafePct(retailActual, targetRetail);
//                var pactTargetHospital = SafePct(hospitalActual, targetHospital);
//                var pactTargetCosmetics = SafePct(cosmeticsActual, targetCosmetics);

//                var achievedPercentage = SafePct(invoiceTotalSales, target);
//                var remaining = target - invoiceTotalSales;
//                var remainingPercentage = SafePct(Math.Abs(remaining), target);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode = bc,
//                    data = new
//                    {
//                        orderCount,
//                        invoiceCount,

//                        totalSales = Math.Round(totalSales, 2),
//                        grossSales = Math.Round(grossSales, 2),
//                        invoicetotalSales = Math.Round(invoiceTotalSales, 2),
//                        allSales = Math.Round(totalSales, 2),

//                        subTotal2 = Math.Round(subTotalVendor, 2),
//                        subTotal4 = Math.Round(subTotalSofico, 2),

//                        totalDiscount = Math.Round(totalDiscount, 2),
//                        discountPercentage,

//                        @return = Math.Round(returnAbs, 2),
//                        returnPercentage,

//                        returnExpired = Math.Round(expiredAbs, 2),
//                        returnExpiredPctFromInvoice,
//                        returnExpiredPctFromReturn,

//                        dayTarget = Math.Round(dayTarget, 2),
//                        monthTarget = Math.Round(monthTarget, 2),
//                        target = Math.Round(target, 2),

//                        targetRetail = Math.Round(targetRetail, 2),
//                        achievedRetailValue = Math.Round(retailActual, 2),
//                        pactTargetRetail = Math.Round(pactTargetRetail, 2),

//                        targetHospital = Math.Round(targetHospital, 2),
//                        achievedHospitalValue = Math.Round(hospitalActual, 2),
//                        pactTargetHospital = Math.Round(pactTargetHospital, 2),

//                        targetCosmetics = Math.Round(targetCosmetics, 2),
//                        achievedCosmeticsValue = Math.Round(cosmeticsActual, 2),
//                        pactTargetCosmetics = Math.Round(pactTargetCosmetics, 2),

//                        achievedPercentage = Math.Round(achievedPercentage, 2),
//                        remaining = Math.Round(remaining, 2),
//                        remainingPercentage = Math.Round(remainingPercentage, 2),

//                        sd = 0m,
//                        stp = 0m,
//                        stpPercentage = 0m
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching sales widget period");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("sales/by-order")]
//        public async Task<IActionResult> GetSalesByOrder(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                IQueryable<ZVA05Entity> invoiceLines = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkErdat.HasValue && x.VbrkVbeln != null);

//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (hasAdvanced)
//                {
//                    invoiceLines = ApplyDateAndBranchFilter(invoiceLines, startDate, endDate, branchCode);
//                }
//                else
//                {
//                    if (month.HasValue && year.HasValue)
//                    {
//                        invoiceLines = invoiceLines.Where(x =>
//                            x.VbrkErdat!.Value.Year == year.Value &&
//                            x.VbrkErdat!.Value.Month == month.Value);
//                    }
//                    else
//                    {
//                        var targetDate = (date ?? DateTime.Today).Date;
//                        invoiceLines = invoiceLines.Where(x => x.VbrkErdat!.Value.Date == targetDate);
//                    }

//                    if (!string.IsNullOrWhiteSpace(branchCode))
//                    {
//                        var bc = branchCode.Trim();
//                        invoiceLines = invoiceLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                    }

//                    startDate = month.HasValue && year.HasValue
//                        ? new DateTime(year!.Value, month!.Value, 1)
//                        : (date ?? DateTime.Today).Date;

//                    endDate = month.HasValue && year.HasValue
//                        ? new DateTime(year!.Value, month!.Value, DateTime.DaysInMonth(year.Value, month.Value))
//                        : startDate;

//                    resolvedMode = null;
//                }

//                var results = await invoiceLines
//                    .GroupBy(x => new { x.VbrkVbeln, d = x.VbrkErdat!.Value.Date })
//                    .Select(g => new
//                    {
//                        vbrkVbeln = g.Key.VbrkVbeln,
//                        erdat = g.Key.d.ToString("yyyy-MM-dd"),
//                        totalInvoicePerVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
//                        branchCode = g.Max(x => x.Vkbur),
//                        branchName = g.Max(x => x.TvkbtBezei)
//                    })
//                    .ToListAsync();

//                var totalInvoicePerDay = results.Sum(x => x.totalInvoicePerVbrkVbeln);

//                var grossSalesPerDay = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    month,
//                    year,
//                    fromDate = fromDate?.ToString("yyyy-MM-dd"),
//                    toDate = toDate?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalInvoicePerDay = Math.Round(totalInvoicePerDay, 2),
//                    grossSalesPerDay = Math.Round(grossSalesPerDay, 2),
//                    totalInvoices = results.Count,
//                    data = results.OrderBy(x => x.erdat).ThenByDescending(x => x.totalInvoicePerVbrkVbeln).ToList()
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching invoice sales by order");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("invoice-sales/by-invoice")]
//        public async Task<IActionResult> GetInvoiceSalesByInvoice(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> invoiceBase = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var invoiceHeaders = invoiceBase
//                    .GroupBy(x => new { VbrkVbeln = x.VbrkVbeln!, d = x.VbrkErdat!.Value.Date })
//                    .Select(g => new
//                    {
//                        vbrkVbrkVbeln = g.Key.VbrkVbeln,
//                        VbrkErdat = g.Key.d.ToString("yyyy-MM-dd"),
//                        totalSalesPerVbrkVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
//                        branchCode = g.Max(x => x.Vkbur),
//                        branchName = g.Max(x => x.TvkbtBezei)
//                    });

//                var results = await invoiceHeaders
//                    .OrderBy(x => x.VbrkErdat)
//                    .ThenByDescending(x => x.totalSalesPerVbrkVbrkVbeln)
//                    .ToListAsync();

//                var totalSalesPerDay = results.Sum(x => x.totalSalesPerVbrkVbrkVbeln);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalInvoiceSalesPerDay = Math.Round(totalSalesPerDay, 2),
//                    totalInvoices = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching invoice sales by invoice");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Branchs

//        [HttpGet("sales/by-branch")]
//        public async Task<IActionResult> GetSalesByBranch(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                var salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate)
//                    .AsNoTracking();

//                var headersQuery = salesLines
//                    .GroupBy(x => new { Vkbur = x.Vkbur, Name = x.TvkbtBezei, VbrkVbeln = x.VbrkVbeln! })
//                    .Select(g => new
//                    {
//                        g.Key.Vkbur,
//                        BranchName = g.Key.Name,
//                        VbrkVbeln = g.Key.VbrkVbeln,
//                        Netwr = g.Max(x => x.Netwr ?? 0m)
//                    });

//                var headers = await headersQuery.ToListAsync();

//                var results = headers
//                    .GroupBy(x => new { x.Vkbur, x.BranchName })
//                    .Select(g => new
//                    {
//                        branchCode = g.Key.Vkbur,
//                        branchName = g.Key.BranchName,
//                        totalSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                        orderCount = g.Select(x => x.VbrkVbeln).Distinct().Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .ToList();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    totalSales = Math.Round(totalSales, 2),
//                    totalBranches = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching sales by branch");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Summary daily monthly data-range

//        [HttpGet("summary/daily")]
//        public async Task<IActionResult> GetDailySummary(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(startDate, endDate, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching daily summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("summary/monthly")]
//        public async Task<IActionResult> GetMonthlySummary(
//            [FromQuery] int? year = null,
//            [FromQuery] int? month = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var targetYear = year ?? DateTime.Now.Year;
//                    var targetMonth = month ?? DateTime.Now.Month;
//                    startDate = new DateTime(targetYear, targetMonth, 1);
//                    endDate = new DateTime(targetYear, targetMonth, DateTime.DaysInMonth(targetYear, targetMonth));
//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(startDate, endDate, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    year = startDate.Year,
//                    month = startDate.Month,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching monthly summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("summary/date-range")]
//        public async Task<IActionResult> GetDateRangeSummary(
//            [FromQuery] DateTime? startDate = null,
//            [FromQuery] DateTime? endDate = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime resolvedStart;
//                DateTime resolvedEnd;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out resolvedStart, out resolvedEnd, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    if (!startDate.HasValue || !endDate.HasValue)
//                        return BadRequest(new { success = false, error = "startDate and endDate are required." });

//                    resolvedStart = startDate.Value.Date;
//                    resolvedEnd = endDate.Value.Date;

//                    if (resolvedStart > resolvedEnd)
//                        return BadRequest(new { success = false, error = "Start date must be before end date" });

//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(resolvedStart, resolvedEnd, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    startDate = resolvedStart.ToString("yyyy-MM-dd"),
//                    endDate = resolvedEnd.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching date range summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Top vendors and Top items (ON BILLING + VbrpNetwr)

//        [HttpGet("sales/top-items")]
//        public async Task<IActionResult> GetTopItemsOnBilling(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] int top = 10,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> query = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.Matnr != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var results = await query
//                    .GroupBy(x => new { itemCode = x.Matnr, itemName = x.Arktx })
//                    .Select(g => new
//                    {
//                        itemCode = g.Key.itemCode,
//                        itemName = g.Key.itemName,
//                        totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m, 2),
//                        lineCount = g.Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .Take(top)
//                    .ToListAsync();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalSales = Math.Round(totalSales, 2),
//                    topItemsCount = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching top items (billing / VbrpNetwr)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("sales/top-vendors")]
//        public async Task<IActionResult> GetTopVendorsOnBilling(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] int top = 10,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> query = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.VbapMatkl != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var results = await query
//                    .GroupBy(x => new { vendorCode = x.VbapMatkl, vendorName = x.T023tWgbez })
//                    .Select(g => new
//                    {
//                        vendorCode = g.Key.vendorCode,
//                        vendorName = g.Key.vendorName,
//                        totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m, 2),
//                        lineCount = g.Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .Take(top)
//                    .ToListAsync();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalSales = Math.Round(totalSales, 2),
//                    topVendorsCount = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching top vendors (billing / VbrpNetwr)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        [HttpPost("sync")]
//        public async Task<IActionResult> SyncData([FromBody] ODataRequest request)
//        {
//            try
//            {
//                if (request.StartDate > request.EndDate)
//                    return BadRequest(new { success = false, error = "Start date > End date" });

//                if (request.StartDate < new DateTime(2020, 1, 1) || request.EndDate > DateTime.Now.AddDays(1))
//                    return BadRequest(new { success = false, error = "Invalid date range" });

//                _logger.LogInformation($"🔄 Sync: {request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd}");

//                var result = await _odataService.FetchAndSaveDataAsync(request);

//                return result.Success ? Ok(result) : BadRequest(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in sync");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }
//    }
//}
#endregion


#region with filter monthly and from to CONTROLLER
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using DBSales.Services;
//using DBSales.Models;
//using DBSales.DTOs;

//namespace DBSales.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class DataSyncController : ControllerBase
//    {
//        private readonly ODataService _odataService;
//        private readonly AppDbContext _context;
//        private readonly ILogger<DataSyncController> _logger;
//        private readonly TargetService _targetService;

//        public DataSyncController(
//            ODataService odataService,
//            AppDbContext context,
//            ILogger<DataSyncController> logger,
//            TargetService targetService)
//        {
//            _odataService = odataService;
//            _context = context;
//            _logger = logger;
//            _targetService = targetService;
//        }

//        #region Helpers

//        private bool TryResolveAdvancedDateRange(
//            string? filterMode,
//            int? month,
//            int? year,
//            DateTime? fromDate,
//            DateTime? toDate,
//            out DateTime startDate,
//            out DateTime endDate,
//            out string? resolvedMode,
//            out string? error)
//        {
//            startDate = default;
//            endDate = default;
//            resolvedMode = null;
//            error = null;

//            var mode = (filterMode ?? "").Trim().ToLowerInvariant();

//            if (string.IsNullOrWhiteSpace(mode))
//                return false;

//            if (mode == "monthly" || mode == "month")
//            {
//                if (!month.HasValue || !year.HasValue)
//                {
//                    error = "month and year are required for monthly filter.";
//                    return true;
//                }

//                if (month.Value < 1 || month.Value > 12)
//                {
//                    error = "month must be between 1 and 12.";
//                    return true;
//                }

//                startDate = new DateTime(year.Value, month.Value, 1);
//                endDate = new DateTime(year.Value, month.Value, DateTime.DaysInMonth(year.Value, month.Value));
//                resolvedMode = "monthly";
//                return true;
//            }

//            if (mode == "range")
//            {
//                if (!fromDate.HasValue || !toDate.HasValue)
//                {
//                    error = "fromDate and toDate are required for range filter.";
//                    return true;
//                }

//                var start = fromDate.Value.Date;
//                var end = toDate.Value.Date;

//                if (start > end)
//                {
//                    var temp = start;
//                    start = end;
//                    end = temp;
//                }

//                if (start.Year != end.Year || start.Month != end.Month)
//                {
//                    error = "Range filter must be within the same month only.";
//                    return true;
//                }

//                startDate = start;
//                endDate = end;
//                resolvedMode = "range";
//                return true;
//            }

//            error = "Invalid filterMode. Use monthly or range.";
//            return true;
//        }

//        private (DateTime startDate, DateTime endDate) ResolveLegacyTimeframe(
//            string? timeframe,
//            DateTime? date = null)
//        {
//            var today = DateTime.Today;
//            var tf = (timeframe ?? "Today").Trim();

//            if (tf.Equals("Today", StringComparison.OrdinalIgnoreCase))
//            {
//                var d = (date ?? today).Date;
//                return (d, d);
//            }

//            var startDate = tf switch
//            {
//                "MTD" => new DateTime(today.Year, today.Month, 1),
//                "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                "YTD" => new DateTime(today.Year, 1, 1),
//                _ => today
//            };

//            return (startDate, today);
//        }

//        private IQueryable<ZVA05Entity> ApplyDateAndBranchFilter(
//            IQueryable<ZVA05Entity> query,
//            DateTime startDate,
//            DateTime endDate,
//            string? branchCode = null)
//        {
//            var start = startDate.Date;
//            var endExclusive = endDate.Date.AddDays(1);

//            query = query.Where(x =>
//                x.VbrkErdat.HasValue &&
//                x.VbrkErdat.Value >= start &&
//                x.VbrkErdat.Value < endExclusive);

//            if (!string.IsNullOrWhiteSpace(branchCode))
//            {
//                var bc = branchCode.Trim();
//                query = query.Where(x => (x.Vkbur ?? "").Trim() == bc);
//            }

//            return query;
//        }

//        private async Task<object> BuildSummaryDataAsync(DateTime startDate, DateTime endDate, string? branchCode = null)
//        {
//            var salesLines = ApplyDateAndBranchFilter(
//                    _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                    startDate,
//                    endDate,
//                    branchCode)
//                .AsNoTracking();

//            var invoiceLines = ApplyDateAndBranchFilter(
//                    _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                    startDate,
//                    endDate,
//                    branchCode)
//                .AsNoTracking();

//            var salesDaily = await salesLines
//                .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                .Select(g => new { g.Key.d, Netwr = g.Max(x => x.Netwr ?? 0m) })
//                .GroupBy(x => x.d)
//                .Select(g => new
//                {
//                    date = g.Key.ToString("yyyy-MM-dd"),
//                    sales = Math.Round(g.Sum(x => x.Netwr), 2),
//                    orders = g.Count()
//                })
//                .OrderBy(x => x.date)
//                .ToListAsync();

//            var invoiceDaily = await invoiceLines
//                .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                .Select(g => new { g.Key.d, Netwr = g.Max(x => x.VbrkNetwr ?? 0m) })
//                .GroupBy(x => x.d)
//                .Select(g => new
//                {
//                    date = g.Key.ToString("yyyy-MM-dd"),
//                    invoiceSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                    invoices = g.Count()
//                })
//                .OrderBy(x => x.date)
//                .ToListAsync();

//            var allDates = salesDaily.Select(x => x.date)
//                .Union(invoiceDaily.Select(x => x.date))
//                .Distinct()
//                .OrderBy(x => x)
//                .ToList();

//            var merged = allDates.Select(d =>
//            {
//                var s = salesDaily.FirstOrDefault(x => x.date == d);
//                var i = invoiceDaily.FirstOrDefault(x => x.date == d);

//                return new
//                {
//                    date = d,
//                    day = DateTime.Parse(d).Day,
//                    sales = s?.sales ?? 0m,
//                    invoiceSales = i?.invoiceSales ?? 0m,
//                    orders = s?.orders ?? 0,
//                    invoices = i?.invoices ?? 0
//                };
//            }).ToList();

//            return new
//            {
//                totalSales = Math.Round(salesDaily.Sum(x => x.sales), 2),
//                totalInvoiceSales = Math.Round(invoiceDaily.Sum(x => x.invoiceSales), 2),
//                totalOrders = salesDaily.Sum(x => x.orders),
//                totalInvoices = invoiceDaily.Sum(x => x.invoices),
//                totalDays = allDates.Count,
//                dailyBreakdown = merged
//            };
//        }

//        #endregion

//        #region CLIENTS KPI

//        [HttpGet("widget/kpi/clients")]
//        public async Task<IActionResult> GetClientsKpi(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var start = startDate.Date;
//                var endExclusive = endDate.Date.AddDays(1);

//                var allCustomers = await _context.SoficoCosmetics
//                    .AsNoTracking()
//                    .Where(x => x.Customer != null && x.Customer != "")
//                    .Select(x => x.Customer!.Trim())
//                    .Distinct()
//                    .CountAsync();

//                IQueryable<string> activeQuery = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x =>
//                        x.Kunnr != null &&
//                        x.Kunnr != "" &&
//                        x.VbrkVbeln != null &&
//                        x.VbrkErdat.HasValue &&
//                        x.VbrkErdat.Value >= start &&
//                        x.VbrkErdat.Value < endExclusive)
//                    .Select(x => x.Kunnr!.Trim())
//                    .Distinct();

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    activeQuery = _context.ZVA05Data
//                        .AsNoTracking()
//                        .Where(x =>
//                            x.Kunnr != null &&
//                            x.Kunnr != "" &&
//                            x.VbrkVbeln != null &&
//                            x.VbrkErdat.HasValue &&
//                            x.VbrkErdat.Value >= start &&
//                            x.VbrkErdat.Value < endExclusive &&
//                            (x.Vkbur ?? "").Trim() == bc)
//                        .Select(x => x.Kunnr!.Trim())
//                        .Distinct();
//                }

//                var activeCustomers = await activeQuery.CountAsync();
//                var inactiveCustomers = Math.Max(0, allCustomers - activeCustomers);

//                var activePct = allCustomers == 0
//                    ? 0m
//                    : Math.Round((activeCustomers * 100m) / allCustomers, 2);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data = new
//                    {
//                        all = allCustomers,
//                        active = activeCustomers,
//                        inactive = inactiveCustomers,
//                        activePct
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching Clients KPI");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region OURS

//        [HttpGet("sales/ours")]
//        public async Task<IActionResult> GetOursOnBilling_NoGroupBy(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var codes = new[] { "MC0027", "MC0078", "MD0141", "MD0172", "MD0173", "MD0227", "MD0231" };

//                static decimal SafePct(decimal part, decimal total)
//                    => total <= 0m ? 0m : Math.Round((part * 100m) / total, 2);

//                IQueryable<ZVA05Entity> baseQ = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.VbapMatkl != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var retailNetTotal = await baseQ
//                    .Where(x => (x.Vtweg ?? "").Trim() == "10")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                retailNetTotal = Math.Round(retailNetTotal, 2);

//                var totalInvoice = await baseQ
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                totalInvoice = Math.Round(totalInvoice, 2);

//                var result = new List<(string code, string name, int clients, decimal value, decimal percentage)>();

//                foreach (var raw in codes)
//                {
//                    var code = raw.Trim();
//                    var q = baseQ.Where(x => (x.VbapMatkl ?? "").Trim() == code);

//                    var nameRaw = await q
//                        .Select(x => (x.T023tWgbez ?? "").Trim())
//                        .Where(n => n != "")
//                        .MaxAsync();

//                    var name = string.IsNullOrWhiteSpace(nameRaw) ? code : nameRaw;

//                    var clients = await q
//                        .Where(x => x.Kunnr != null && x.Kunnr != "")
//                        .Select(x => x.Kunnr!.Trim())
//                        .Distinct()
//                        .CountAsync();

//                    var value = await q.SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;
//                    var roundedValue = Math.Round(value, 2);

//                    result.Add((
//                        code: code,
//                        name: name,
//                        clients: clients,
//                        value: roundedValue,
//                        percentage: SafePct(roundedValue, totalInvoice)
//                    ));
//                }

//                var sofilieCodes = new[] { "MD0172", "MD0173", "MD0227" };
//                var sofilieQ = baseQ.Where(x => sofilieCodes.Contains((x.VbapMatkl ?? "").Trim()));

//                var sofilieClients = await sofilieQ
//                    .Where(x => x.Kunnr != null && x.Kunnr != "")
//                    .Select(x => x.Kunnr!.Trim())
//                    .Distinct()
//                    .CountAsync();

//                var sofilieValue = await sofilieQ.SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;
//                var sofilieRounded = Math.Round(sofilieValue, 2);

//                result = result.Where(r => !sofilieCodes.Contains(r.code)).ToList();

//                result.Add((
//                    code: "SOFILIE",
//                    name: "SOFILIE",
//                    clients: sofilieClients,
//                    value: sofilieRounded,
//                    percentage: SafePct(sofilieRounded, totalInvoice)
//                ));

//                var order = new[] { "MC0027", "MC0078", "MD0141", "SOFILIE", "MD0231" };

//                var ordered = order
//                    .Select(c => result.FirstOrDefault(r => r.code == c))
//                    .Where(r => !string.IsNullOrEmpty(r.code))
//                    .Select(r => new
//                    {
//                        code = r.code,
//                        name = r.name,
//                        clients = r.clients,
//                        value = r.value,
//                        percentage = r.percentage
//                    })
//                    .ToList();

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totals = new
//                    {
//                        retailNetTotal,
//                        totalInvoice
//                    },
//                    data = ordered
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching OURS (no groupby)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region statistics

//        [HttpGet("widget/statistics")]
//        public async Task<IActionResult> GetStatisticsWidget(
//            [FromQuery] string timeframe = "Today",
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null,
//            [FromQuery] DateTime? date = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var invoiceLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var totalGross = await salesLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalSales = await salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var totalInvoice = await invoiceLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var totalVendorDiscount = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi2 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalSoficoDiscount = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi4 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalDiscount = totalVendorDiscount + totalSoficoDiscount;

//                static decimal Pct(decimal part, decimal total)
//                    => total == 0m ? 0m : Math.Round((part * 100m) / total, 2);

//                async Task<(decimal gross, decimal sales, decimal bl, decimal vendorDiscount, decimal soficoDiscount, decimal totalDiscount)> SectorAsync(string vtweg)
//                {
//                    var v = vtweg.Trim();

//                    var gross = await salesLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi1 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var sales = await salesLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .GroupBy(x => x.VbrkVbeln!)
//                        .Select(g => g.Max(x => x.Netwr ?? 0m))
//                        .SumAsync(x => (decimal?)x) ?? 0m;

//                    var bl = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .GroupBy(x => x.VbrkVbeln!)
//                        .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                        .SumAsync(x => (decimal?)x) ?? 0m;

//                    var vendorDiscount = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi2 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var soficoDiscount = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi4 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var td = vendorDiscount + soficoDiscount;
//                    return (gross, sales, bl, vendorDiscount, soficoDiscount, td);
//                }

//                var retail = await SectorAsync("10");
//                var hospital = await SectorAsync("20");
//                var cosmetics = await SectorAsync("30");
//                var sd = await SectorAsync("40");
//                var tender = await SectorAsync("50");
//                var clinic = await SectorAsync("70");

//                decimal R(decimal x) => Math.Round(x, 2);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data = new
//                    {
//                        retail = new
//                        {
//                            gross = R(retail.gross),
//                            sales = R(retail.sales),
//                            bl = R(retail.bl),
//                            vendorDiscount = R(retail.vendorDiscount),
//                            soficoDiscount = R(retail.soficoDiscount),
//                            totalDiscount = R(retail.totalDiscount)
//                        },
//                        sd = new
//                        {
//                            gross = R(sd.gross),
//                            sales = R(sd.sales),
//                            bl = R(sd.bl),
//                            vendorDiscount = R(sd.vendorDiscount),
//                            soficoDiscount = R(sd.soficoDiscount),
//                            totalDiscount = R(sd.totalDiscount)
//                        },
//                        cosmetics = new
//                        {
//                            gross = R(cosmetics.gross),
//                            sales = R(cosmetics.sales),
//                            bl = R(cosmetics.bl),
//                            vendorDiscount = R(cosmetics.vendorDiscount),
//                            soficoDiscount = R(cosmetics.soficoDiscount),
//                            totalDiscount = R(cosmetics.totalDiscount)
//                        },
//                        hospital = new
//                        {
//                            gross = R(hospital.gross),
//                            sales = R(hospital.sales),
//                            bl = R(hospital.bl),
//                            vendorDiscount = R(hospital.vendorDiscount),
//                            soficoDiscount = R(hospital.soficoDiscount),
//                            totalDiscount = R(hospital.totalDiscount)
//                        },
//                        tender = new
//                        {
//                            gross = R(tender.gross),
//                            sales = R(tender.sales),
//                            bl = R(tender.bl),
//                            vendorDiscount = R(tender.vendorDiscount),
//                            soficoDiscount = R(tender.soficoDiscount),
//                            totalDiscount = R(tender.totalDiscount)
//                        },
//                        clinic = new
//                        {
//                            gross = R(clinic.gross),
//                            sales = R(clinic.sales),
//                            bl = R(clinic.bl),
//                            vendorDiscount = R(clinic.vendorDiscount),
//                            soficoDiscount = R(clinic.soficoDiscount),
//                            totalDiscount = R(clinic.totalDiscount)
//                        },

//                        retailPct = new
//                        {
//                            gross = Pct(retail.gross, totalGross),
//                            sales = Pct(retail.sales, totalSales),
//                            bl = Pct(retail.bl, totalInvoice),
//                            vendorDiscount = Pct(retail.vendorDiscount, retail.gross),
//                            soficoDiscount = Pct(retail.soficoDiscount, retail.gross),
//                            totalDiscount = Pct(retail.totalDiscount, retail.gross)
//                        },
//                        sdPct = new
//                        {
//                            gross = Pct(sd.gross, totalGross),
//                            sales = Pct(sd.sales, totalSales),
//                            bl = Pct(sd.bl, totalInvoice),
//                            vendorDiscount = Pct(sd.vendorDiscount, sd.gross),
//                            soficoDiscount = Pct(sd.soficoDiscount, sd.gross),
//                            totalDiscount = Pct(sd.totalDiscount, sd.gross)
//                        },
//                        cosmeticsPct = new
//                        {
//                            gross = Pct(cosmetics.gross, totalGross),
//                            sales = Pct(cosmetics.sales, totalSales),
//                            bl = Pct(cosmetics.bl, totalInvoice),
//                            vendorDiscount = Pct(cosmetics.vendorDiscount, cosmetics.gross),
//                            soficoDiscount = Pct(cosmetics.soficoDiscount, cosmetics.gross),
//                            totalDiscount = Pct(cosmetics.totalDiscount, cosmetics.gross)
//                        },
//                        hospitalPct = new
//                        {
//                            gross = Pct(hospital.gross, totalGross),
//                            sales = Pct(hospital.sales, totalSales),
//                            bl = Pct(hospital.bl, totalInvoice),
//                            vendorDiscount = Pct(hospital.vendorDiscount, hospital.gross),
//                            soficoDiscount = Pct(hospital.soficoDiscount, hospital.gross),
//                            totalDiscount = Pct(hospital.totalDiscount, hospital.gross)
//                        },
//                        tenderPct = new
//                        {
//                            gross = Pct(tender.gross, totalGross),
//                            sales = Pct(tender.sales, totalSales),
//                            bl = Pct(tender.bl, totalInvoice),
//                            vendorDiscount = Pct(tender.vendorDiscount, tender.gross),
//                            soficoDiscount = Pct(tender.soficoDiscount, tender.gross),
//                            totalDiscount = Pct(tender.totalDiscount, tender.gross)
//                        },
//                        clinicPct = new
//                        {
//                            gross = Pct(clinic.gross, totalGross),
//                            sales = Pct(clinic.sales, totalSales),
//                            bl = Pct(clinic.bl, totalInvoice),
//                            vendorDiscount = Pct(clinic.vendorDiscount, clinic.gross),
//                            soficoDiscount = Pct(clinic.soficoDiscount, clinic.gross),
//                            totalDiscount = Pct(clinic.totalDiscount, clinic.gross)
//                        },

//                        totals = new
//                        {
//                            totalGross = R(totalGross),
//                            totalSales = R(totalSales),
//                            totalInvoice = R(totalInvoice),
//                            totalVendorDiscount = R(totalVendorDiscount),
//                            totalSoficoDiscount = R(totalSoficoDiscount),
//                            totalDiscount = R(totalDiscount)
//                        }
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching statistics widget (vtweg breakdown)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Sales Card Today MTD QTD YTD

//        [HttpGet("widget/sales/period")]
//        public async Task<IActionResult> GetSalesWidgetPeriod(
//            [FromQuery] string timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                static decimal SafePct(decimal part, decimal total)
//                    => total == 0 ? 0 : Math.Round((part * 100m) / total, 2);

//                IQueryable<ZVA05Entity> salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        bc)
//                    .AsNoTracking();

//                var totalSales = await salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var orderCount = await salesLines
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                IQueryable<ZVA05Entity> invoiceBase = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        bc)
//                    .AsNoTracking();

//                var invoiceTotalSales = await invoiceBase
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var invoiceCount = await invoiceBase
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                var grossSales = await salesLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var subTotalVendor = await invoiceBase
//                    .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi2 ?? 0m) : 0m)) ?? 0m;

//                var subTotalSofico = await invoiceBase
//                    .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi4 ?? 0m) : 0m)) ?? 0m;

//                var totalDiscount = await invoiceBase
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? ((x.VbrpKzwi2 ?? 0m) + (x.VbrpKzwi4 ?? 0m))
//                            : 0m
//                    )) ?? 0m;

//                var discountPercentage = SafePct(Math.Abs(totalDiscount), invoiceTotalSales);

//                var returnValue = await invoiceBase
//                    .Where(x => (x.Vbtyp ?? "").Trim() == "H")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                var returnAbs = Math.Abs(returnValue);
//                var returnPercentage = SafePct(returnAbs, invoiceTotalSales);

//                var expiredValue = await invoiceBase
//                    .Where(x => (x.Vbtyp ?? "").Trim() == "H")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                var expiredAbs = Math.Abs(expiredValue);
//                var returnExpiredPctFromInvoice = SafePct(expiredAbs, invoiceTotalSales);
//                var returnExpiredPctFromReturn = SafePct(expiredAbs, returnAbs);

//                decimal dayTarget = 0m;
//                decimal monthTarget = 0m;
//                decimal target = 0m;

//                if (hasAdvanced)
//                {
//                    var targetResult = await _targetService.GetTargetAsync(startDate, endDate, bc);
//                    monthTarget = Math.Round(targetResult.monthTarget, 2);
//                    dayTarget = Math.Round(targetResult.dayTarget, 2);
//                    target = resolvedMode == "monthly" ? monthTarget : dayTarget;
//                }
//                else
//                {
//                    var tf = (timeframe ?? "").Trim().ToUpperInvariant();

//                    if (tf == "TODAY")
//                    {
//                        IQueryable<DayTargetDto> q;
//                        var start = startDate.Date;

//                        if (bc != null)
//                        {
//                            q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                                SELECT
//                                    CAST({start} AS date) AS FullDate,
//                                    CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                                    CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
//                                    CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
//                                FROM dbo.Calendar2026 tr
//                                JOIN dbo.Target02 tc
//                                  ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                                 AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                                WHERE tr.[FullDate] = {start}
//                                  AND LTRIM(RTRIM(tc.[SOff#])) = {bc}
//                            ").AsNoTracking();
//                        }
//                        else
//                        {
//                            q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                                SELECT
//                                    CAST({start} AS date) AS FullDate,
//                                    CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                                    CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
//                                    CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
//                                FROM dbo.Calendar2026 tr
//                                JOIN dbo.Target02 tc
//                                  ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                                 AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                                WHERE tr.[FullDate] = {start}
//                            ").AsNoTracking();
//                        }

//                        var row = await q.FirstOrDefaultAsync();
//                        dayTarget = row?.DayTarget ?? 0m;
//                        monthTarget = row?.MonthTarget ?? 0m;
//                        target = dayTarget;
//                    }
//                    else
//                    {
//                        var startYM = startDate.Year * 100 + startDate.Month;
//                        var endYM = endDate.Year * 100 + endDate.Month;

//                        var targetRows = _context.Target02
//                            .FromSqlInterpolated($@"
//                                SELECT *
//                                FROM dbo.Target02
//                                WHERE
//                                    (
//                                        TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
//                                        + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
//                                    ) BETWEEN {startYM} AND {endYM}
//                            ")
//                            .AsNoTracking();

//                        if (bc != null)
//                            targetRows = targetRows.Where(t => (t.SOff ?? "").Trim() == bc);

//                        monthTarget = await targetRows.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
//                        target = monthTarget;
//                    }
//                }

//                var achievedPercentage = SafePct(invoiceTotalSales, target);
//                var remaining = target - invoiceTotalSales;
//                var remainingPercentage = SafePct(Math.Abs(remaining), target);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode = bc,
//                    data = new
//                    {
//                        orderCount,
//                        invoiceCount,

//                        totalSales = Math.Round(totalSales, 2),
//                        grossSales = Math.Round(grossSales, 2),
//                        invoicetotalSales = Math.Round(invoiceTotalSales, 2),
//                        allSales = Math.Round(totalSales, 2),

//                        subTotal2 = Math.Round(subTotalVendor, 2),
//                        subTotal4 = Math.Round(subTotalSofico, 2),

//                        totalDiscount = Math.Round(totalDiscount, 2),
//                        discountPercentage,

//                        @return = Math.Round(returnAbs, 2),
//                        returnPercentage,

//                        returnExpired = Math.Round(expiredAbs, 2),
//                        returnExpiredPctFromInvoice,
//                        returnExpiredPctFromReturn,

//                        dayTarget = Math.Round(dayTarget, 2),
//                        monthTarget = Math.Round(monthTarget, 2),
//                        target = Math.Round(target, 2),

//                        achievedPercentage = Math.Round(achievedPercentage, 2),
//                        remaining = Math.Round(remaining, 2),
//                        remainingPercentage = Math.Round(remainingPercentage, 2),

//                        sd = 0m,
//                        stp = 0m,
//                        stpPercentage = 0m
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching sales widget period");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("sales/by-order")]
//        public async Task<IActionResult> GetSalesByOrder(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                IQueryable<ZVA05Entity> invoiceLines = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkErdat.HasValue && x.VbrkVbeln != null);

//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (hasAdvanced)
//                {
//                    invoiceLines = ApplyDateAndBranchFilter(invoiceLines, startDate, endDate, branchCode);
//                }
//                else
//                {
//                    if (month.HasValue && year.HasValue)
//                    {
//                        invoiceLines = invoiceLines.Where(x =>
//                            x.VbrkErdat!.Value.Year == year.Value &&
//                            x.VbrkErdat!.Value.Month == month.Value);
//                    }
//                    else
//                    {
//                        var targetDate = (date ?? DateTime.Today).Date;
//                        invoiceLines = invoiceLines.Where(x => x.VbrkErdat!.Value.Date == targetDate);
//                    }

//                    if (!string.IsNullOrWhiteSpace(branchCode))
//                    {
//                        var bc = branchCode.Trim();
//                        invoiceLines = invoiceLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                    }

//                    startDate = month.HasValue && year.HasValue
//                        ? new DateTime(year!.Value, month!.Value, 1)
//                        : (date ?? DateTime.Today).Date;

//                    endDate = month.HasValue && year.HasValue
//                        ? new DateTime(year!.Value, month!.Value, DateTime.DaysInMonth(year.Value, month.Value))
//                        : startDate;

//                    resolvedMode = null;
//                }

//                var results = await invoiceLines
//                    .GroupBy(x => new { x.VbrkVbeln, d = x.VbrkErdat!.Value.Date })
//                    .Select(g => new
//                    {
//                        vbrkVbeln = g.Key.VbrkVbeln,
//                        erdat = g.Key.d.ToString("yyyy-MM-dd"),
//                        totalInvoicePerVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
//                        branchCode = g.Max(x => x.Vkbur),
//                        branchName = g.Max(x => x.TvkbtBezei)
//                    })
//                    .ToListAsync();

//                var totalInvoicePerDay = results.Sum(x => x.totalInvoicePerVbrkVbeln);

//                var grossSalesPerDay = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    month,
//                    year,
//                    fromDate = fromDate?.ToString("yyyy-MM-dd"),
//                    toDate = toDate?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalInvoicePerDay = Math.Round(totalInvoicePerDay, 2),
//                    grossSalesPerDay = Math.Round(grossSalesPerDay, 2),
//                    totalInvoices = results.Count,
//                    data = results.OrderBy(x => x.erdat).ThenByDescending(x => x.totalInvoicePerVbrkVbeln).ToList()
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching invoice sales by order");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("invoice-sales/by-invoice")]
//        public async Task<IActionResult> GetInvoiceSalesByInvoice(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> invoiceBase = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var invoiceHeaders = invoiceBase
//                    .GroupBy(x => new { VbrkVbeln = x.VbrkVbeln!, d = x.VbrkErdat!.Value.Date })
//                    .Select(g => new
//                    {
//                        vbrkVbrkVbeln = g.Key.VbrkVbeln,
//                        VbrkErdat = g.Key.d.ToString("yyyy-MM-dd"),
//                        totalSalesPerVbrkVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
//                        branchCode = g.Max(x => x.Vkbur),
//                        branchName = g.Max(x => x.TvkbtBezei)
//                    });

//                var results = await invoiceHeaders
//                    .OrderBy(x => x.VbrkErdat)
//                    .ThenByDescending(x => x.totalSalesPerVbrkVbrkVbeln)
//                    .ToListAsync();

//                var totalSalesPerDay = results.Sum(x => x.totalSalesPerVbrkVbrkVbeln);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalInvoiceSalesPerDay = Math.Round(totalSalesPerDay, 2),
//                    totalInvoices = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching invoice sales by invoice");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Branchs

//        [HttpGet("sales/by-branch")]
//        public async Task<IActionResult> GetSalesByBranch(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                var salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate)
//                    .AsNoTracking();

//                var headersQuery = salesLines
//                    .GroupBy(x => new { Vkbur = x.Vkbur, Name = x.TvkbtBezei, VbrkVbeln = x.VbrkVbeln! })
//                    .Select(g => new
//                    {
//                        g.Key.Vkbur,
//                        BranchName = g.Key.Name,
//                        VbrkVbeln = g.Key.VbrkVbeln,
//                        Netwr = g.Max(x => x.Netwr ?? 0m)
//                    });

//                var headers = await headersQuery.ToListAsync();

//                var results = headers
//                    .GroupBy(x => new { x.Vkbur, x.BranchName })
//                    .Select(g => new
//                    {
//                        branchCode = g.Key.Vkbur,
//                        branchName = g.Key.BranchName,
//                        totalSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                        orderCount = g.Select(x => x.VbrkVbeln).Distinct().Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .ToList();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    totalSales = Math.Round(totalSales, 2),
//                    totalBranches = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching sales by branch");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Summary daily monthly data-range

//        [HttpGet("summary/daily")]
//        public async Task<IActionResult> GetDailySummary(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(startDate, endDate, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching daily summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("summary/monthly")]
//        public async Task<IActionResult> GetMonthlySummary(
//            [FromQuery] int? year = null,
//            [FromQuery] int? month = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var targetYear = year ?? DateTime.Now.Year;
//                    var targetMonth = month ?? DateTime.Now.Month;
//                    startDate = new DateTime(targetYear, targetMonth, 1);
//                    endDate = new DateTime(targetYear, targetMonth, DateTime.DaysInMonth(targetYear, targetMonth));
//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(startDate, endDate, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    year = startDate.Year,
//                    month = startDate.Month,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching monthly summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("summary/date-range")]
//        public async Task<IActionResult> GetDateRangeSummary(
//            [FromQuery] DateTime? startDate = null,
//            [FromQuery] DateTime? endDate = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime resolvedStart;
//                DateTime resolvedEnd;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out resolvedStart, out resolvedEnd, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    if (!startDate.HasValue || !endDate.HasValue)
//                        return BadRequest(new { success = false, error = "startDate and endDate are required." });

//                    resolvedStart = startDate.Value.Date;
//                    resolvedEnd = endDate.Value.Date;

//                    if (resolvedStart > resolvedEnd)
//                        return BadRequest(new { success = false, error = "Start date must be before end date" });

//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(resolvedStart, resolvedEnd, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    startDate = resolvedStart.ToString("yyyy-MM-dd"),
//                    endDate = resolvedEnd.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching date range summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Top vendors and Top items (ON BILLING + VbrpNetwr)

//        [HttpGet("sales/top-items")]
//        public async Task<IActionResult> GetTopItemsOnBilling(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] int top = 10,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> query = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.Matnr != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var results = await query
//                    .GroupBy(x => new { itemCode = x.Matnr, itemName = x.Arktx })
//                    .Select(g => new
//                    {
//                        itemCode = g.Key.itemCode,
//                        itemName = g.Key.itemName,
//                        totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m, 2),
//                        lineCount = g.Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .Take(top)
//                    .ToListAsync();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalSales = Math.Round(totalSales, 2),
//                    topItemsCount = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching top items (billing / VbrpNetwr)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("sales/top-vendors")]
//        public async Task<IActionResult> GetTopVendorsOnBilling(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] int top = 10,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> query = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.VbapMatkl != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var results = await query
//                    .GroupBy(x => new { vendorCode = x.VbapMatkl, vendorName = x.T023tWgbez })
//                    .Select(g => new
//                    {
//                        vendorCode = g.Key.vendorCode,
//                        vendorName = g.Key.vendorName,
//                        totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m, 2),
//                        lineCount = g.Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .Take(top)
//                    .ToListAsync();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalSales = Math.Round(totalSales, 2),
//                    topVendorsCount = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching top vendors (billing / VbrpNetwr)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        [HttpPost("sync")]
//        public async Task<IActionResult> SyncData([FromBody] ODataRequest request)
//        {
//            try
//            {
//                if (request.StartDate > request.EndDate)
//                    return BadRequest(new { success = false, error = "Start date > End date" });

//                if (request.StartDate < new DateTime(2020, 1, 1) || request.EndDate > DateTime.Now.AddDays(1))
//                    return BadRequest(new { success = false, error = "Invalid date range" });

//                _logger.LogInformation($"🔄 Sync: {request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd}");

//                var result = await _odataService.FetchAndSaveDataAsync(request);

//                return result.Success ? Ok(result) : BadRequest(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in sync");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }
//    }
//}
#endregion



#region with expired 21042026

//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using DBSales.Services;
//using DBSales.Models;
//using DBSales.DTOs;

//namespace DBSales.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class DataSyncController : ControllerBase
//    {
//        private readonly ODataService _odataService;
//        private readonly AppDbContext _context;
//        private readonly ILogger<DataSyncController> _logger;
//        private readonly TargetService _targetService;

//        public DataSyncController(
//            ODataService odataService,
//            AppDbContext context,
//            ILogger<DataSyncController> logger,
//            TargetService targetService)
//        {
//            _odataService = odataService;
//            _context = context;
//            _logger = logger;
//            _targetService = targetService;
//        }

//        #region Helpers

//        private bool TryResolveAdvancedDateRange(
//            string? filterMode,
//            int? month,
//            int? year,
//            DateTime? fromDate,
//            DateTime? toDate,
//            out DateTime startDate,
//            out DateTime endDate,
//            out string? resolvedMode,
//            out string? error)
//        {
//            startDate = default;
//            endDate = default;
//            resolvedMode = null;
//            error = null;

//            var mode = (filterMode ?? "").Trim().ToLowerInvariant();

//            if (string.IsNullOrWhiteSpace(mode))
//                return false;

//            if (mode == "monthly" || mode == "month")
//            {
//                if (!month.HasValue || !year.HasValue)
//                {
//                    error = "month and year are required for monthly filter.";
//                    return true;
//                }

//                if (month.Value < 1 || month.Value > 12)
//                {
//                    error = "month must be between 1 and 12.";
//                    return true;
//                }

//                startDate = new DateTime(year.Value, month.Value, 1);
//                endDate = new DateTime(year.Value, month.Value, DateTime.DaysInMonth(year.Value, month.Value));
//                resolvedMode = "monthly";
//                return true;
//            }

//            if (mode == "range")
//            {
//                if (!fromDate.HasValue || !toDate.HasValue)
//                {
//                    error = "fromDate and toDate are required for range filter.";
//                    return true;
//                }

//                var start = fromDate.Value.Date;
//                var end = toDate.Value.Date;

//                if (start > end)
//                {
//                    var temp = start;
//                    start = end;
//                    end = temp;
//                }

//                if (start.Year != end.Year || start.Month != end.Month)
//                {
//                    error = "Range filter must be within the same month only.";
//                    return true;
//                }

//                startDate = start;
//                endDate = end;
//                resolvedMode = "range";
//                return true;
//            }

//            error = "Invalid filterMode. Use monthly or range.";
//            return true;
//        }

//        private (DateTime startDate, DateTime endDate) ResolveLegacyTimeframe(
//            string? timeframe,
//            DateTime? date = null)
//        {
//            var today = DateTime.Today;
//            var tf = (timeframe ?? "Today").Trim();

//            if (tf.Equals("Today", StringComparison.OrdinalIgnoreCase))
//            {
//                var d = (date ?? today).Date;
//                return (d, d);
//            }

//            var startDate = tf switch
//            {
//                "MTD" => new DateTime(today.Year, today.Month, 1),
//                "QTD" => new DateTime(today.Year, ((today.Month - 1) / 3) * 3 + 1, 1),
//                "YTD" => new DateTime(today.Year, 1, 1),
//                _ => today
//            };

//            return (startDate, today);
//        }

//        private IQueryable<ZVA05Entity> ApplyDateAndBranchFilter(
//            IQueryable<ZVA05Entity> query,
//            DateTime startDate,
//            DateTime endDate,
//            string? branchCode = null)
//        {
//            var start = startDate.Date;
//            var endExclusive = endDate.Date.AddDays(1);

//            query = query.Where(x =>
//                x.VbrkErdat.HasValue &&
//                x.VbrkErdat.Value >= start &&
//                x.VbrkErdat.Value < endExclusive);

//            if (!string.IsNullOrWhiteSpace(branchCode))
//            {
//                var bc = branchCode.Trim();
//                query = query.Where(x => (x.Vkbur ?? "").Trim() == bc);
//            }

//            return query;
//        }

//        private async Task<object> BuildSummaryDataAsync(DateTime startDate, DateTime endDate, string? branchCode = null)
//        {
//            var salesLines = ApplyDateAndBranchFilter(
//                    _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                    startDate,
//                    endDate,
//                    branchCode)
//                .AsNoTracking();

//            var invoiceLines = ApplyDateAndBranchFilter(
//                    _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                    startDate,
//                    endDate,
//                    branchCode)
//                .AsNoTracking();

//            var salesDaily = await salesLines
//                .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                .Select(g => new { g.Key.d, Netwr = g.Max(x => x.Netwr ?? 0m) })
//                .GroupBy(x => x.d)
//                .Select(g => new
//                {
//                    date = g.Key.ToString("yyyy-MM-dd"),
//                    sales = Math.Round(g.Sum(x => x.Netwr), 2),
//                    orders = g.Count()
//                })
//                .OrderBy(x => x.date)
//                .ToListAsync();

//            var invoiceDaily = await invoiceLines
//                .GroupBy(x => new { d = x.VbrkErdat!.Value.Date, v = x.VbrkVbeln! })
//                .Select(g => new { g.Key.d, Netwr = g.Max(x => x.VbrkNetwr ?? 0m) })
//                .GroupBy(x => x.d)
//                .Select(g => new
//                {
//                    date = g.Key.ToString("yyyy-MM-dd"),
//                    invoiceSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                    invoices = g.Count()
//                })
//                .OrderBy(x => x.date)
//                .ToListAsync();

//            var allDates = salesDaily.Select(x => x.date)
//                .Union(invoiceDaily.Select(x => x.date))
//                .Distinct()
//                .OrderBy(x => x)
//                .ToList();

//            var merged = allDates.Select(d =>
//            {
//                var s = salesDaily.FirstOrDefault(x => x.date == d);
//                var i = invoiceDaily.FirstOrDefault(x => x.date == d);

//                return new
//                {
//                    date = d,
//                    day = DateTime.Parse(d).Day,
//                    sales = s?.sales ?? 0m,
//                    invoiceSales = i?.invoiceSales ?? 0m,
//                    orders = s?.orders ?? 0,
//                    invoices = i?.invoices ?? 0
//                };
//            }).ToList();

//            return new
//            {
//                totalSales = Math.Round(salesDaily.Sum(x => x.sales), 2),
//                totalInvoiceSales = Math.Round(invoiceDaily.Sum(x => x.invoiceSales), 2),
//                totalOrders = salesDaily.Sum(x => x.orders),
//                totalInvoices = invoiceDaily.Sum(x => x.invoices),
//                totalDays = allDates.Count,
//                dailyBreakdown = merged
//            };
//        }

//        private async Task<(decimal retail, decimal hospital, decimal cosmetics)> GetSectorTargetsAsync(
//            DateTime startDate,
//            DateTime endDate,
//            string? branchCode,
//            bool hasAdvanced,
//            string? resolvedMode,
//            string? timeframe)
//        {
//            var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

//            async Task<decimal> GetSectorMonthTargetSumAsync(string dchl, DateTime from, DateTime to, string? bc2)
//            {
//                var startYM = from.Year * 100 + from.Month;
//                var endYM = to.Year * 100 + to.Month;

//                IQueryable<Target02Entity> q = _context.Target02
//                    .FromSqlInterpolated($@"
//                        SELECT *
//                        FROM dbo.Target02
//                        WHERE
//                            (
//                                TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
//                                + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
//                            ) BETWEEN {startYM} AND {endYM}
//                            AND LTRIM(RTRIM([DChl])) = {dchl}
//                    ")
//                    .AsNoTracking();

//                if (bc2 != null)
//                    q = q.Where(x => (x.SOff ?? "").Trim() == bc2);

//                return await q.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
//            }

//            async Task<decimal> GetSectorDayRangeTargetAsync(string dchl, DateTime from, DateTime to, string? bc2)
//            {
//                IQueryable<DayTargetDto> q;

//                if (bc2 != null)
//                {
//                    q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                        SELECT
//                            CAST({to.Date} AS date) AS FullDate,
//                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                            CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget,
//                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres
//                        FROM dbo.Calendar2026 tr
//                        JOIN dbo.Target02 tc
//                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                        WHERE tr.[FullDate] >= {from.Date}
//                          AND tr.[FullDate] <= {to.Date}
//                          AND LTRIM(RTRIM(tc.[DChl])) = {dchl}
//                          AND LTRIM(RTRIM(tc.[SOff#])) = {bc2}
//                    ").AsNoTracking();
//                }
//                else
//                {
//                    q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                        SELECT
//                            CAST({to.Date} AS date) AS FullDate,
//                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                            CAST(COALESCE(SUM(tc.[Target] * TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget,
//                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres
//                        FROM dbo.Calendar2026 tr
//                        JOIN dbo.Target02 tc
//                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                        WHERE tr.[FullDate] >= {from.Date}
//                          AND tr.[FullDate] <= {to.Date}
//                          AND LTRIM(RTRIM(tc.[DChl])) = {dchl}
//                    ").AsNoTracking();
//                }

//                var row = await q.FirstOrDefaultAsync();
//                return row?.DayTarget ?? 0m;
//            }

//            decimal retail = 0m;
//            decimal hospital = 0m;
//            decimal cosmetics = 0m;

//            if (hasAdvanced)
//            {
//                if (resolvedMode == "monthly")
//                {
//                    retail = await GetSectorMonthTargetSumAsync("10", startDate, endDate, bc);
//                    hospital = await GetSectorMonthTargetSumAsync("20", startDate, endDate, bc);
//                    cosmetics = await GetSectorMonthTargetSumAsync("30", startDate, endDate, bc);
//                }
//                else if (resolvedMode == "range")
//                {
//                    retail = await GetSectorDayRangeTargetAsync("10", startDate, endDate, bc);
//                    hospital = await GetSectorDayRangeTargetAsync("20", startDate, endDate, bc);
//                    cosmetics = await GetSectorDayRangeTargetAsync("30", startDate, endDate, bc);
//                }
//            }
//            else
//            {
//                var tf = (timeframe ?? "").Trim().ToUpperInvariant();

//                if (tf == "TODAY")
//                {
//                    retail = await GetSectorDayRangeTargetAsync("10", startDate, endDate, bc);
//                    hospital = await GetSectorDayRangeTargetAsync("20", startDate, endDate, bc);
//                    cosmetics = await GetSectorDayRangeTargetAsync("30", startDate, endDate, bc);
//                }
//                else
//                {
//                    retail = await GetSectorMonthTargetSumAsync("10", startDate, endDate, bc);
//                    hospital = await GetSectorMonthTargetSumAsync("20", startDate, endDate, bc);
//                    cosmetics = await GetSectorMonthTargetSumAsync("30", startDate, endDate, bc);
//                }
//            }

//            return (retail, hospital, cosmetics);
//        }

//        #endregion

//        #region CLIENTS KPI

//        [HttpGet("widget/kpi/clients")]
//        public async Task<IActionResult> GetClientsKpi(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var start = startDate.Date;
//                var endExclusive = endDate.Date.AddDays(1);

//                var allCustomers = await _context.SoficoCosmetics
//                    .AsNoTracking()
//                    .Where(x => x.Customer != null && x.Customer != "")
//                    .Select(x => x.Customer!.Trim())
//                    .Distinct()
//                    .CountAsync();

//                IQueryable<string> activeQuery = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x =>
//                        x.Kunnr != null &&
//                        x.Kunnr != "" &&
//                        x.VbrkVbeln != null &&
//                        x.VbrkErdat.HasValue &&
//                        x.VbrkErdat.Value >= start &&
//                        x.VbrkErdat.Value < endExclusive)
//                    .Select(x => x.Kunnr!.Trim())
//                    .Distinct();

//                if (!string.IsNullOrWhiteSpace(branchCode))
//                {
//                    var bc = branchCode.Trim();
//                    activeQuery = _context.ZVA05Data
//                        .AsNoTracking()
//                        .Where(x =>
//                            x.Kunnr != null &&
//                            x.Kunnr != "" &&
//                            x.VbrkVbeln != null &&
//                            x.VbrkErdat.HasValue &&
//                            x.VbrkErdat.Value >= start &&
//                            x.VbrkErdat.Value < endExclusive &&
//                            (x.Vkbur ?? "").Trim() == bc)
//                        .Select(x => x.Kunnr!.Trim())
//                        .Distinct();
//                }

//                var activeCustomers = await activeQuery.CountAsync();
//                var inactiveCustomers = Math.Max(0, allCustomers - activeCustomers);

//                var activePct = allCustomers == 0
//                    ? 0m
//                    : Math.Round((activeCustomers * 100m) / allCustomers, 2);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data = new
//                    {
//                        all = allCustomers,
//                        active = activeCustomers,
//                        inactive = inactiveCustomers,
//                        activePct
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching Clients KPI");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region OURS

//        [HttpGet("sales/ours")]
//        public async Task<IActionResult> GetOursOnBilling_NoGroupBy(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var codes = new[] { "MC0027", "MC0078", "MD0141", "MD0172", "MD0173", "MD0227", "MD0231" };

//                static decimal SafePct(decimal part, decimal total)
//                    => total <= 0m ? 0m : Math.Round((part * 100m) / total, 2);

//                IQueryable<ZVA05Entity> baseQ = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.VbapMatkl != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var retailNetTotal = await baseQ
//                    .Where(x => (x.Vtweg ?? "").Trim() == "10")
//                    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                retailNetTotal = Math.Round(retailNetTotal, 2);

//                var totalInvoice = await baseQ
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                totalInvoice = Math.Round(totalInvoice, 2);

//                var result = new List<(string code, string name, int clients, decimal value, decimal percentage)>();

//                foreach (var raw in codes)
//                {
//                    var code = raw.Trim();
//                    var q = baseQ.Where(x => (x.VbapMatkl ?? "").Trim() == code);

//                    var nameRaw = await q
//                        .Select(x => (x.T023tWgbez ?? "").Trim())
//                        .Where(n => n != "")
//                        .MaxAsync();

//                    var name = string.IsNullOrWhiteSpace(nameRaw) ? code : nameRaw;

//                    var clients = await q
//                        .Where(x => x.Kunnr != null && x.Kunnr != "")
//                        .Select(x => x.Kunnr!.Trim())
//                        .Distinct()
//                        .CountAsync();

//                    var value = await q.SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;
//                    var roundedValue = Math.Round(value, 2);

//                    result.Add((
//                        code: code,
//                        name: name,
//                        clients: clients,
//                        value: roundedValue,
//                        percentage: SafePct(roundedValue, totalInvoice)
//                    ));
//                }

//                var sofilieCodes = new[] { "MD0172", "MD0173", "MD0227" };
//                var sofilieQ = baseQ.Where(x => sofilieCodes.Contains((x.VbapMatkl ?? "").Trim()));

//                var sofilieClients = await sofilieQ
//                    .Where(x => x.Kunnr != null && x.Kunnr != "")
//                    .Select(x => x.Kunnr!.Trim())
//                    .Distinct()
//                    .CountAsync();

//                var sofilieValue = await sofilieQ.SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;
//                var sofilieRounded = Math.Round(sofilieValue, 2);

//                result = result.Where(r => !sofilieCodes.Contains(r.code)).ToList();

//                result.Add((
//                    code: "SOFILIE",
//                    name: "SOFILIE",
//                    clients: sofilieClients,
//                    value: sofilieRounded,
//                    percentage: SafePct(sofilieRounded, totalInvoice)
//                ));

//                var order = new[] { "MC0027", "MC0078", "MD0141", "SOFILIE", "MD0231" };

//                var ordered = order
//                    .Select(c => result.FirstOrDefault(r => r.code == c))
//                    .Where(r => !string.IsNullOrEmpty(r.code))
//                    .Select(r => new
//                    {
//                        code = r.code,
//                        name = r.name,
//                        clients = r.clients,
//                        value = r.value,
//                        percentage = r.percentage
//                    })
//                    .ToList();

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totals = new
//                    {
//                        retailNetTotal,
//                        totalInvoice
//                    },
//                    data = ordered
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching OURS (no groupby)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region statistics

//        [HttpGet("widget/statistics")]
//        public async Task<IActionResult> GetStatisticsWidget(
//            [FromQuery] string timeframe = "Today",
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null,
//            [FromQuery] DateTime? date = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                var salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var invoiceLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var totalGross = await salesLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalSales = await salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var totalInvoice = await invoiceLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var totalVendorDiscount = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi2 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalSoficoDiscount = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi4 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var totalDiscount = totalVendorDiscount + totalSoficoDiscount;

//                static decimal Pct(decimal part, decimal total)
//                    => total == 0m ? 0m : Math.Round((part * 100m) / total, 2);

//                async Task<(decimal gross, decimal sales, decimal bl, decimal vendorDiscount, decimal soficoDiscount, decimal totalDiscount)> SectorAsync(string vtweg)
//                {
//                    var v = vtweg.Trim();

//                    var gross = await salesLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi1 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var sales = await salesLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .GroupBy(x => x.VbrkVbeln!)
//                        .Select(g => g.Max(x => x.Netwr ?? 0m))
//                        .SumAsync(x => (decimal?)x) ?? 0m;

//                    var bl = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .GroupBy(x => x.VbrkVbeln!)
//                        .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                        .SumAsync(x => (decimal?)x) ?? 0m;

//                    var vendorDiscount = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi2 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var soficoDiscount = await invoiceLines
//                        .Where(x => (x.Vtweg ?? "").Trim() == v)
//                        .SumAsync(x => (decimal?)(
//                            ((x.VbrpPrsfd ?? "").Trim() == "X")
//                                ? (x.VbrpKzwi4 ?? 0m)
//                                : 0m
//                        )) ?? 0m;

//                    var td = vendorDiscount + soficoDiscount;
//                    return (gross, sales, bl, vendorDiscount, soficoDiscount, td);
//                }

//                var retail = await SectorAsync("10");
//                var hospital = await SectorAsync("20");
//                var cosmetics = await SectorAsync("30");
//                var sd = await SectorAsync("40");
//                var tender = await SectorAsync("50");
//                var clinic = await SectorAsync("70");

//                decimal R(decimal x) => Math.Round(x, 2);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data = new
//                    {
//                        retail = new
//                        {
//                            gross = R(retail.gross),
//                            sales = R(retail.sales),
//                            bl = R(retail.bl),
//                            vendorDiscount = R(retail.vendorDiscount),
//                            soficoDiscount = R(retail.soficoDiscount),
//                            totalDiscount = R(retail.totalDiscount)
//                        },
//                        sd = new
//                        {
//                            gross = R(sd.gross),
//                            sales = R(sd.sales),
//                            bl = R(sd.bl),
//                            vendorDiscount = R(sd.vendorDiscount),
//                            soficoDiscount = R(sd.soficoDiscount),
//                            totalDiscount = R(sd.totalDiscount)
//                        },
//                        cosmetics = new
//                        {
//                            gross = R(cosmetics.gross),
//                            sales = R(cosmetics.sales),
//                            bl = R(cosmetics.bl),
//                            vendorDiscount = R(cosmetics.vendorDiscount),
//                            soficoDiscount = R(cosmetics.soficoDiscount),
//                            totalDiscount = R(cosmetics.totalDiscount)
//                        },
//                        hospital = new
//                        {
//                            gross = R(hospital.gross),
//                            sales = R(hospital.sales),
//                            bl = R(hospital.bl),
//                            vendorDiscount = R(hospital.vendorDiscount),
//                            soficoDiscount = R(hospital.soficoDiscount),
//                            totalDiscount = R(hospital.totalDiscount)
//                        },
//                        tender = new
//                        {
//                            gross = R(tender.gross),
//                            sales = R(tender.sales),
//                            bl = R(tender.bl),
//                            vendorDiscount = R(tender.vendorDiscount),
//                            soficoDiscount = R(tender.soficoDiscount),
//                            totalDiscount = R(tender.totalDiscount)
//                        },
//                        clinic = new
//                        {
//                            gross = R(clinic.gross),
//                            sales = R(clinic.sales),
//                            bl = R(clinic.bl),
//                            vendorDiscount = R(clinic.vendorDiscount),
//                            soficoDiscount = R(clinic.soficoDiscount),
//                            totalDiscount = R(clinic.totalDiscount)
//                        },

//                        retailPct = new
//                        {
//                            gross = Pct(retail.gross, totalGross),
//                            sales = Pct(retail.sales, totalSales),
//                            bl = Pct(retail.bl, totalInvoice),
//                            vendorDiscount = Pct(retail.vendorDiscount, retail.gross),
//                            soficoDiscount = Pct(retail.soficoDiscount, retail.gross),
//                            totalDiscount = Pct(retail.totalDiscount, retail.gross)
//                        },
//                        sdPct = new
//                        {
//                            gross = Pct(sd.gross, totalGross),
//                            sales = Pct(sd.sales, totalSales),
//                            bl = Pct(sd.bl, totalInvoice),
//                            vendorDiscount = Pct(sd.vendorDiscount, sd.gross),
//                            soficoDiscount = Pct(sd.soficoDiscount, sd.gross),
//                            totalDiscount = Pct(sd.totalDiscount, sd.gross)
//                        },
//                        cosmeticsPct = new
//                        {
//                            gross = Pct(cosmetics.gross, totalGross),
//                            sales = Pct(cosmetics.sales, totalSales),
//                            bl = Pct(cosmetics.bl, totalInvoice),
//                            vendorDiscount = Pct(cosmetics.vendorDiscount, cosmetics.gross),
//                            soficoDiscount = Pct(cosmetics.soficoDiscount, cosmetics.gross),
//                            totalDiscount = Pct(cosmetics.totalDiscount, cosmetics.gross)
//                        },
//                        hospitalPct = new
//                        {
//                            gross = Pct(hospital.gross, totalGross),
//                            sales = Pct(hospital.sales, totalSales),
//                            bl = Pct(hospital.bl, totalInvoice),
//                            vendorDiscount = Pct(hospital.vendorDiscount, hospital.gross),
//                            soficoDiscount = Pct(hospital.soficoDiscount, hospital.gross),
//                            totalDiscount = Pct(hospital.totalDiscount, hospital.gross)
//                        },
//                        tenderPct = new
//                        {
//                            gross = Pct(tender.gross, totalGross),
//                            sales = Pct(tender.sales, totalSales),
//                            bl = Pct(tender.bl, totalInvoice),
//                            vendorDiscount = Pct(tender.vendorDiscount, tender.gross),
//                            soficoDiscount = Pct(tender.soficoDiscount, tender.gross),
//                            totalDiscount = Pct(tender.totalDiscount, tender.gross)
//                        },
//                        clinicPct = new
//                        {
//                            gross = Pct(clinic.gross, totalGross),
//                            sales = Pct(clinic.sales, totalSales),
//                            bl = Pct(clinic.bl, totalInvoice),
//                            vendorDiscount = Pct(clinic.vendorDiscount, clinic.gross),
//                            soficoDiscount = Pct(clinic.soficoDiscount, clinic.gross),
//                            totalDiscount = Pct(clinic.totalDiscount, clinic.gross)
//                        },

//                        totals = new
//                        {
//                            totalGross = R(totalGross),
//                            totalSales = R(totalSales),
//                            totalInvoice = R(totalInvoice),
//                            totalVendorDiscount = R(totalVendorDiscount),
//                            totalSoficoDiscount = R(totalSoficoDiscount),
//                            totalDiscount = R(totalDiscount)
//                        }
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching statistics widget (vtweg breakdown)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Sales Card Today MTD QTD YTD
//        [HttpGet("widget/sales/period")]
//        public async Task<IActionResult> GetSalesWidgetPeriod(
//            [FromQuery] string timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                var bc = string.IsNullOrWhiteSpace(branchCode) ? null : branchCode.Trim();

//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                static decimal SafePct(decimal part, decimal total)
//                    => total == 0 ? 0 : Math.Round((part * 100m) / total, 2);

//                IQueryable<ZVA05Entity> salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        bc)
//                    .AsNoTracking();

//                var totalSales = await salesLines
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.Netwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var orderCount = await salesLines
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                IQueryable<ZVA05Entity> invoiceBase = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        bc)
//                    .AsNoTracking();

//                var invoiceTotalSales = await invoiceBase
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var invoiceCount = await invoiceBase
//                    .Select(x => x.VbrkVbeln!)
//                    .Distinct()
//                    .CountAsync();

//                var grossSales = await salesLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                var subTotalVendor = await invoiceBase
//                    .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi2 ?? 0m) : 0m)) ?? 0m;

//                var subTotalSofico = await invoiceBase
//                    .SumAsync(x => (decimal?)(((x.VbrpPrsfd ?? "").Trim() == "X") ? (x.VbrpKzwi4 ?? 0m) : 0m)) ?? 0m;

//                var totalDiscount = await invoiceBase
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? ((x.VbrpKzwi2 ?? 0m) + (x.VbrpKzwi4 ?? 0m))
//                            : 0m
//                    )) ?? 0m;

//                var discountPercentage = SafePct(Math.Abs(totalDiscount), invoiceTotalSales);
//                // ========== NORMAL RETURN (All H documents) ==========
//                var normalReturnValue = await invoiceBase
//                    .Where(x => (x.Vbtyp ?? "").Trim() == "H")
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var normalReturnAbs = Math.Abs(normalReturnValue);
//                var normalReturnPercentage = SafePct(normalReturnAbs, invoiceTotalSales);

//                // ========== EXPIRED RETURN (ZR06, ZR07, ZR13, ZR14) ==========
//                var expiredDocumentTypes = new[] { "ZR06", "ZR07", "ZR13", "ZR14" };

//                var expiredReturnValue = await invoiceBase
//                    .Where(x => (x.Vbtyp ?? "").Trim() == "H"
//                                && x.Auart != null
//                                && expiredDocumentTypes.Contains(x.Auart.Trim()))
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var expiredReturnAbs = Math.Abs(expiredReturnValue);
//                var expiredReturnPctFromInvoice = SafePct(expiredReturnAbs, invoiceTotalSales);

//                //// ========== NORMAL RETURN (All H documents) ==========
//                //var normalReturnValue = await invoiceBase
//                //    .Where(x => (x.Vbtyp ?? "").Trim() == "H")
//                //    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                //var normalReturnAbs = Math.Abs(normalReturnValue);
//                //var normalReturnPercentage = SafePct(normalReturnAbs, invoiceTotalSales);

//                //// ========== EXPIRED RETURN (ZR06, ZR07, ZR13, ZR14) ==========
//                //var expiredDocumentTypes = new[] { "ZR06", "ZR07", "ZR13", "ZR14" };

//                //var expiredReturnValue = await invoiceBase
//                //    .Where(x => (x.Vbtyp ?? "").Trim() == "H"
//                //                && x.Auart != null
//                //                && expiredDocumentTypes.Contains(x.Auart.Trim()))
//                //    .SumAsync(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m;

//                //var expiredReturnAbs = Math.Abs(expiredReturnValue);
//                //var expiredReturnPctFromInvoice = SafePct(expiredReturnAbs, invoiceTotalSales);

//                decimal dayTarget = 0m;
//                decimal monthTarget = 0m;
//                decimal target = 0m;

//                if (hasAdvanced)
//                {
//                    if (resolvedMode == "monthly")
//                    {
//                        var startYM = startDate.Year * 100 + startDate.Month;
//                        var endYM = endDate.Year * 100 + endDate.Month;

//                        var targetRows = _context.Target02
//                            .FromSqlInterpolated($@"
//                        SELECT *
//                        FROM dbo.Target02
//                        WHERE
//                            (
//                                TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
//                                + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
//                            ) BETWEEN {startYM} AND {endYM}
//                    ")
//                            .AsNoTracking();

//                        if (bc != null)
//                            targetRows = targetRows.Where(t => (t.SOff ?? "").Trim() == bc);

//                        monthTarget = await targetRows.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
//                        dayTarget = 0m;
//                        target = monthTarget;
//                    }
//                    else if (resolvedMode == "range")
//                    {
//                        var targetResult = await _targetService.GetTargetAsync(startDate, endDate, bc);
//                        monthTarget = Math.Round(targetResult.monthTarget, 2);
//                        dayTarget = Math.Round(targetResult.dayTarget, 2);
//                        target = dayTarget;
//                    }
//                }
//                else
//                {
//                    var tf = (timeframe ?? "").Trim().ToUpperInvariant();

//                    if (tf == "TODAY")
//                    {
//                        IQueryable<DayTargetDto> q;
//                        var start = startDate.Date;

//                        if (bc != null)
//                        {
//                            q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                        SELECT
//                            CAST({start} AS date) AS FullDate,
//                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
//                            CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
//                        FROM dbo.Calendar2026 tr
//                        JOIN dbo.Target02 tc
//                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                        WHERE tr.[FullDate] = {start}
//                          AND LTRIM(RTRIM(tc.[SOff#])) = {bc}
//                    ").AsNoTracking();
//                        }
//                        else
//                        {
//                            q = _context.Set<DayTargetDto>().FromSqlInterpolated($@"
//                        SELECT
//                            CAST({start} AS date) AS FullDate,
//                            CAST(COALESCE(SUM(tc.[Target]),0) AS decimal(18,3)) AS MonthTarget,
//                            CAST(COALESCE(MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,6)) AS Pres,
//                            CAST(COALESCE(SUM(tc.[Target]) * MAX(TRY_CONVERT(decimal(18,6), tr.[Pres])),0) AS decimal(18,3)) AS DayTarget
//                        FROM dbo.Calendar2026 tr
//                        JOIN dbo.Target02 tc
//                          ON TRY_CONVERT(int, LTRIM(RTRIM(tc.[MONTHT]))) = tr.[MonthNumber]
//                         AND TRY_CONVERT(int, LTRIM(RTRIM(tc.[YEAR])))   = tr.[YearNumber]
//                        WHERE tr.[FullDate] = {start}
//                    ").AsNoTracking();
//                        }

//                        var row = await q.FirstOrDefaultAsync();
//                        dayTarget = row?.DayTarget ?? 0m;
//                        monthTarget = row?.MonthTarget ?? 0m;
//                        target = dayTarget;
//                    }
//                    else
//                    {
//                        var startYM = startDate.Year * 100 + startDate.Month;
//                        var endYM = endDate.Year * 100 + endDate.Month;

//                        var targetRows = _context.Target02
//                            .FromSqlInterpolated($@"
//                        SELECT *
//                        FROM dbo.Target02
//                        WHERE
//                            (
//                                TRY_CONVERT(int, LTRIM(RTRIM([YEAR]))) * 100
//                                + TRY_CONVERT(int, LTRIM(RTRIM([MONTHT])))
//                            ) BETWEEN {startYM} AND {endYM}
//                    ")
//                            .AsNoTracking();

//                        if (bc != null)
//                            targetRows = targetRows.Where(t => (t.SOff ?? "").Trim() == bc);

//                        monthTarget = await targetRows.SumAsync(x => (decimal?)(x.Target ?? 0m)) ?? 0m;
//                        target = monthTarget;
//                    }
//                }

//                var sectorTargets = await GetSectorTargetsAsync(
//                    startDate,
//                    endDate,
//                    bc,
//                    hasAdvanced,
//                    resolvedMode,
//                    timeframe);

//                var targetRetail = Math.Round(sectorTargets.retail, 2);
//                var targetHospital = Math.Round(sectorTargets.hospital, 2);
//                var targetCosmetics = Math.Round(sectorTargets.cosmetics, 2);

//                var retailActual = await invoiceBase
//                    .Where(x => (x.Vtweg ?? "").Trim() == "10")
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var hospitalActual = await invoiceBase
//                    .Where(x => (x.Vtweg ?? "").Trim() == "20")
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var cosmeticsActual = await invoiceBase
//                    .Where(x => (x.Vtweg ?? "").Trim() == "30")
//                    .GroupBy(x => x.VbrkVbeln!)
//                    .Select(g => g.Max(x => x.VbrkNetwr ?? 0m))
//                    .SumAsync(x => (decimal?)x) ?? 0m;

//                var pactTargetRetail = SafePct(retailActual, targetRetail);
//                var pactTargetHospital = SafePct(hospitalActual, targetHospital);
//                var pactTargetCosmetics = SafePct(cosmeticsActual, targetCosmetics);

//                var achievedPercentage = SafePct(invoiceTotalSales, target);
//                var remaining = target - invoiceTotalSales;
//                var remainingPercentage = SafePct(Math.Abs(remaining), target);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode = bc,
//                    data = new
//                    {
//                        orderCount,
//                        invoiceCount,

//                        totalSales = Math.Round(totalSales, 2),
//                        grossSales = Math.Round(grossSales, 2),
//                        invoicetotalSales = Math.Round(invoiceTotalSales, 2),
//                        allSales = Math.Round(totalSales, 2),

//                        subTotal2 = Math.Round(subTotalVendor, 2),
//                        subTotal4 = Math.Round(subTotalSofico, 2),

//                        totalDiscount = Math.Round(totalDiscount, 2),
//                        discountPercentage,

//                        // Normal Return
//                        @return = Math.Round(normalReturnAbs, 2),
//                        returnPercentage = normalReturnPercentage,

//                        // Expired Return
//                        expiredReturn = Math.Round(expiredReturnAbs, 2),
//                        expiredReturnPctFromInvoice,

//                        dayTarget = Math.Round(dayTarget, 2),
//                        monthTarget = Math.Round(monthTarget, 2),
//                        target = Math.Round(target, 2),

//                        targetRetail = Math.Round(targetRetail, 2),
//                        achievedRetailValue = Math.Round(retailActual, 2),
//                        pactTargetRetail = Math.Round(pactTargetRetail, 2),

//                        targetHospital = Math.Round(targetHospital, 2),
//                        achievedHospitalValue = Math.Round(hospitalActual, 2),
//                        pactTargetHospital = Math.Round(pactTargetHospital, 2),

//                        targetCosmetics = Math.Round(targetCosmetics, 2),
//                        achievedCosmeticsValue = Math.Round(cosmeticsActual, 2),
//                        pactTargetCosmetics = Math.Round(pactTargetCosmetics, 2),

//                        achievedPercentage = Math.Round(achievedPercentage, 2),
//                        remaining = Math.Round(remaining, 2),
//                        remainingPercentage = Math.Round(remainingPercentage, 2),

//                        sd = 0m,
//                        stp = 0m,
//                        stpPercentage = 0m
//                    }
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching sales widget period");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }



//        [HttpGet("sales/by-order")]
//        public async Task<IActionResult> GetSalesByOrder(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                IQueryable<ZVA05Entity> invoiceLines = _context.ZVA05Data
//                    .AsNoTracking()
//                    .Where(x => x.VbrkErdat.HasValue && x.VbrkVbeln != null);

//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (hasAdvanced)
//                {
//                    invoiceLines = ApplyDateAndBranchFilter(invoiceLines, startDate, endDate, branchCode);
//                }
//                else
//                {
//                    if (month.HasValue && year.HasValue)
//                    {
//                        invoiceLines = invoiceLines.Where(x =>
//                            x.VbrkErdat!.Value.Year == year.Value &&
//                            x.VbrkErdat!.Value.Month == month.Value);
//                    }
//                    else
//                    {
//                        var targetDate = (date ?? DateTime.Today).Date;
//                        invoiceLines = invoiceLines.Where(x => x.VbrkErdat!.Value.Date == targetDate);
//                    }

//                    if (!string.IsNullOrWhiteSpace(branchCode))
//                    {
//                        var bc = branchCode.Trim();
//                        invoiceLines = invoiceLines.Where(x => (x.Vkbur ?? "").Trim() == bc);
//                    }

//                    startDate = month.HasValue && year.HasValue
//                        ? new DateTime(year!.Value, month!.Value, 1)
//                        : (date ?? DateTime.Today).Date;

//                    endDate = month.HasValue && year.HasValue
//                        ? new DateTime(year!.Value, month!.Value, DateTime.DaysInMonth(year.Value, month.Value))
//                        : startDate;

//                    resolvedMode = null;
//                }

//                var results = await invoiceLines
//                    .GroupBy(x => new { x.VbrkVbeln, d = x.VbrkErdat!.Value.Date })
//                    .Select(g => new
//                    {
//                        vbrkVbeln = g.Key.VbrkVbeln,
//                        erdat = g.Key.d.ToString("yyyy-MM-dd"),
//                        totalInvoicePerVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
//                        branchCode = g.Max(x => x.Vkbur),
//                        branchName = g.Max(x => x.TvkbtBezei)
//                    })
//                    .ToListAsync();

//                var totalInvoicePerDay = results.Sum(x => x.totalInvoicePerVbrkVbeln);

//                var grossSalesPerDay = await invoiceLines
//                    .SumAsync(x => (decimal?)(
//                        ((x.VbrpPrsfd ?? "").Trim() == "X")
//                            ? (x.VbrpKzwi1 ?? 0m)
//                            : 0m
//                    )) ?? 0m;

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    month,
//                    year,
//                    fromDate = fromDate?.ToString("yyyy-MM-dd"),
//                    toDate = toDate?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalInvoicePerDay = Math.Round(totalInvoicePerDay, 2),
//                    grossSalesPerDay = Math.Round(grossSalesPerDay, 2),
//                    totalInvoices = results.Count,
//                    data = results.OrderBy(x => x.erdat).ThenByDescending(x => x.totalInvoicePerVbrkVbeln).ToList()
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching invoice sales by order");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("invoice-sales/by-invoice")]
//        public async Task<IActionResult> GetInvoiceSalesByInvoice(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> invoiceBase = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var invoiceHeaders = invoiceBase
//                    .GroupBy(x => new { VbrkVbeln = x.VbrkVbeln!, d = x.VbrkErdat!.Value.Date })
//                    .Select(g => new
//                    {
//                        vbrkVbrkVbeln = g.Key.VbrkVbeln,
//                        VbrkErdat = g.Key.d.ToString("yyyy-MM-dd"),
//                        totalSalesPerVbrkVbrkVbeln = Math.Round(g.Max(x => x.VbrkNetwr ?? 0m), 2),
//                        branchCode = g.Max(x => x.Vkbur),
//                        branchName = g.Max(x => x.TvkbtBezei)
//                    });

//                var results = await invoiceHeaders
//                    .OrderBy(x => x.VbrkErdat)
//                    .ThenByDescending(x => x.totalSalesPerVbrkVbrkVbeln)
//                    .ToListAsync();

//                var totalSalesPerDay = results.Sum(x => x.totalSalesPerVbrkVbrkVbeln);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalInvoiceSalesPerDay = Math.Round(totalSalesPerDay, 2),
//                    totalInvoices = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching invoice sales by invoice");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Branchs

//        [HttpGet("sales/by-branch")]
//        public async Task<IActionResult> GetSalesByBranch(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                var salesLines = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null),
//                        startDate,
//                        endDate)
//                    .AsNoTracking();

//                var headersQuery = salesLines
//                    .GroupBy(x => new { Vkbur = x.Vkbur, Name = x.TvkbtBezei, VbrkVbeln = x.VbrkVbeln! })
//                    .Select(g => new
//                    {
//                        g.Key.Vkbur,
//                        BranchName = g.Key.Name,
//                        VbrkVbeln = g.Key.VbrkVbeln,
//                        Netwr = g.Max(x => x.Netwr ?? 0m)
//                    });

//                var headers = await headersQuery.ToListAsync();

//                var results = headers
//                    .GroupBy(x => new { x.Vkbur, x.BranchName })
//                    .Select(g => new
//                    {
//                        branchCode = g.Key.Vkbur,
//                        branchName = g.Key.BranchName,
//                        totalSales = Math.Round(g.Sum(x => x.Netwr), 2),
//                        orderCount = g.Select(x => x.VbrkVbeln).Distinct().Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .ToList();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    totalSales = Math.Round(totalSales, 2),
//                    totalBranches = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching sales by branch");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Summary daily monthly data-range

//        [HttpGet("summary/daily")]
//        public async Task<IActionResult> GetDailySummary(
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    startDate = (date ?? DateTime.Today).Date;
//                    endDate = startDate;
//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(startDate, endDate, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    date = date?.ToString("yyyy-MM-dd"),
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching daily summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("summary/monthly")]
//        public async Task<IActionResult> GetMonthlySummary(
//            [FromQuery] int? year = null,
//            [FromQuery] int? month = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var targetYear = year ?? DateTime.Now.Year;
//                    var targetMonth = month ?? DateTime.Now.Month;
//                    startDate = new DateTime(targetYear, targetMonth, 1);
//                    endDate = new DateTime(targetYear, targetMonth, DateTime.DaysInMonth(targetYear, targetMonth));
//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(startDate, endDate, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    year = startDate.Year,
//                    month = startDate.Month,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching monthly summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("summary/date-range")]
//        public async Task<IActionResult> GetDateRangeSummary(
//            [FromQuery] DateTime? startDate = null,
//            [FromQuery] DateTime? endDate = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime resolvedStart;
//                DateTime resolvedEnd;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out resolvedStart, out resolvedEnd, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    if (!startDate.HasValue || !endDate.HasValue)
//                        return BadRequest(new { success = false, error = "startDate and endDate are required." });

//                    resolvedStart = startDate.Value.Date;
//                    resolvedEnd = endDate.Value.Date;

//                    if (resolvedStart > resolvedEnd)
//                        return BadRequest(new { success = false, error = "Start date must be before end date" });

//                    resolvedMode = null;
//                }

//                var data = await BuildSummaryDataAsync(resolvedStart, resolvedEnd, branchCode);

//                return Ok(new
//                {
//                    success = true,
//                    filterMode = resolvedMode,
//                    startDate = resolvedStart.ToString("yyyy-MM-dd"),
//                    endDate = resolvedEnd.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    data
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching date range summary");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        #region Top vendors and Top items (ON BILLING + VbrpNetwr)

//        [HttpGet("sales/top-items")]
//        public async Task<IActionResult> GetTopItemsOnBilling(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] int top = 10,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> query = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.Matnr != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var results = await query
//                    .GroupBy(x => new { itemCode = x.Matnr, itemName = x.Arktx })
//                    .Select(g => new
//                    {
//                        itemCode = g.Key.itemCode,
//                        itemName = g.Key.itemName,
//                        totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m, 2),
//                        lineCount = g.Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .Take(top)
//                    .ToListAsync();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalSales = Math.Round(totalSales, 2),
//                    topItemsCount = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching top items (billing / VbrpNetwr)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        [HttpGet("sales/top-vendors")]
//        public async Task<IActionResult> GetTopVendorsOnBilling(
//            [FromQuery] string? timeframe = "Today",
//            [FromQuery] DateTime? date = null,
//            [FromQuery] string? branchCode = null,
//            [FromQuery] int top = 10,
//            [FromQuery] string? filterMode = null,
//            [FromQuery] int? month = null,
//            [FromQuery] int? year = null,
//            [FromQuery] DateTime? fromDate = null,
//            [FromQuery] DateTime? toDate = null)
//        {
//            try
//            {
//                DateTime startDate;
//                DateTime endDate;
//                string? resolvedMode;

//                var hasAdvanced = TryResolveAdvancedDateRange(
//                    filterMode, month, year, fromDate, toDate,
//                    out startDate, out endDate, out resolvedMode, out var error);

//                if (hasAdvanced && error != null)
//                    return BadRequest(new { success = false, error });

//                if (!hasAdvanced)
//                {
//                    var range = ResolveLegacyTimeframe(timeframe, date);
//                    startDate = range.startDate;
//                    endDate = range.endDate;
//                    resolvedMode = null;
//                }

//                IQueryable<ZVA05Entity> query = ApplyDateAndBranchFilter(
//                        _context.ZVA05Data.Where(x => x.VbrkVbeln != null && x.VbapMatkl != null),
//                        startDate,
//                        endDate,
//                        branchCode)
//                    .AsNoTracking();

//                var results = await query
//                    .GroupBy(x => new { vendorCode = x.VbapMatkl, vendorName = x.T023tWgbez })
//                    .Select(g => new
//                    {
//                        vendorCode = g.Key.vendorCode,
//                        vendorName = g.Key.vendorName,
//                        totalSales = Math.Round(g.Sum(x => (decimal?)(x.VbrpNetwr ?? 0m)) ?? 0m, 2),
//                        lineCount = g.Count()
//                    })
//                    .OrderByDescending(x => x.totalSales)
//                    .Take(top)
//                    .ToListAsync();

//                var totalSales = results.Sum(x => x.totalSales);

//                return Ok(new
//                {
//                    success = true,
//                    timeframe,
//                    filterMode = resolvedMode,
//                    startDate = startDate.ToString("yyyy-MM-dd"),
//                    endDate = endDate.ToString("yyyy-MM-dd"),
//                    branchCode,
//                    totalSales = Math.Round(totalSales, 2),
//                    topVendorsCount = results.Count,
//                    data = results
//                });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error fetching top vendors (billing / VbrpNetwr)");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }

//        #endregion

//        [HttpPost("sync")]
//        public async Task<IActionResult> SyncData([FromBody] ODataRequest request)
//        {
//            try
//            {
//                if (request.StartDate > request.EndDate)
//                    return BadRequest(new { success = false, error = "Start date > End date" });

//                if (request.StartDate < new DateTime(2020, 1, 1) || request.EndDate > DateTime.Now.AddDays(1))
//                    return BadRequest(new { success = false, error = "Invalid date range" });

//                _logger.LogInformation($"🔄 Sync: {request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd}");

//                var result = await _odataService.FetchAndSaveDataAsync(request);

//                return result.Success ? Ok(result) : BadRequest(result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error in sync");
//                return BadRequest(new { success = false, error = ex.Message });
//            }
//        }
//    }
//}
#endregion


using Microsoft.AspNetCore.Mvc;
using DBSales.Services;

namespace DBSales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataSyncController : ControllerBase
    {
        private readonly ODataService _odataService;
        private readonly DashboardSnapshotService _snapshotService;
        private readonly ILogger<DataSyncController> _logger;

        public DataSyncController(
            ODataService odataService,
            DashboardSnapshotService snapshotService,
            ILogger<DataSyncController> logger)
        {
            _odataService = odataService;
            _snapshotService = snapshotService;
            _logger = logger;
        }

        #region CLIENTS KPI

        [HttpGet("widget/kpi/clients")]
        public async Task<IActionResult> GetClientsKpi(
            [FromQuery] string? timeframe = "Today",
            [FromQuery] DateTime? date = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetClientsKpiAsync(
                    timeframe,
                    date,
                    branchCode,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Clients KPI from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        #endregion

        #region OURS

        [HttpGet("sales/ours")]
        public async Task<IActionResult> GetOursOnBilling_NoGroupBy(
            [FromQuery] string? timeframe = "Today",
            [FromQuery] DateTime? date = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetOursAsync(
                    timeframe,
                    date,
                    branchCode,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching OURS from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        #endregion

        #region STATISTICS

        [HttpGet("widget/statistics")]
        public async Task<IActionResult> GetStatisticsWidget(
            [FromQuery] string timeframe = "Today",
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null,
            [FromQuery] DateTime? date = null)
        {
            try
            {
                var result = await _snapshotService.GetStatisticsAsync(
                    timeframe,
                    date,
                    branchCode,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching statistics widget from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        #endregion

        #region Sales Card Today MTD QTD YTD

        [HttpGet("widget/sales/period")]
        public async Task<IActionResult> GetSalesWidgetPeriod(
            [FromQuery] string timeframe = "Today",
            [FromQuery] DateTime? date = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetSalesPeriodAsync(
                    timeframe,
                    date,
                    branchCode,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales widget period from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpGet("sales/by-order")]
        public async Task<IActionResult> GetSalesByOrder(
            [FromQuery] DateTime? date = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetSalesByOrderAsync(
                    date,
                    month,
                    year,
                    branchCode,
                    filterMode,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoice sales by order from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }
        [HttpGet("chart/sales-target")]
        public async Task<IActionResult> GetSalesTargetChart(
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
                {
                    try
                    {
                        var result = await _snapshotService.GetSalesTargetChartAsync(
                            month,
                            year,
                            branchCode,
                            filterMode,
                            fromDate,
                            toDate);

                        return Ok(result);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error fetching sales target chart from snapshot");
                        return BadRequest(new { success = false, error = ex.Message });
                    }
        }
        [HttpGet("invoice-sales/by-invoice")]
        public async Task<IActionResult> GetInvoiceSalesByInvoice(
            [FromQuery] DateTime? date = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetInvoiceSalesByInvoiceAsync(
                    date,
                    branchCode,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoice sales by invoice from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        #endregion

        #region Branches

        [HttpGet("sales/by-branch")]
        public async Task<IActionResult> GetSalesByBranch(
            [FromQuery] DateTime? date = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetSalesByBranchAsync(
                    date,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales by branch from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        #endregion

        #region Summary daily monthly data-range

        [HttpGet("summary/daily")]
        public async Task<IActionResult> GetDailySummary(
            [FromQuery] DateTime? date = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetDailySummaryAsync(
                    date,
                    branchCode,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching daily summary from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpGet("summary/monthly")]
        public async Task<IActionResult> GetMonthlySummary(
            [FromQuery] int? year = null,
            [FromQuery] int? month = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetMonthlySummaryAsync(
                    year,
                    month,
                    branchCode,
                    filterMode,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching monthly summary from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpGet("summary/date-range")]
        public async Task<IActionResult> GetDateRangeSummary(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetDateRangeSummaryAsync(
                    startDate,
                    endDate,
                    branchCode,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching date range summary from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        #endregion

        #region Top vendors and Top items (ON BILLING + VbrpNetwr)

        [HttpGet("sales/top-items")]
        public async Task<IActionResult> GetTopItemsOnBilling(
            [FromQuery] string? timeframe = "Today",
            [FromQuery] DateTime? date = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] int top = 10,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetTopItemsAsync(
                    timeframe,
                    date,
                    branchCode,
                    top,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching top items from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpGet("sales/top-vendors")]
        public async Task<IActionResult> GetTopVendorsOnBilling(
            [FromQuery] string? timeframe = "Today",
            [FromQuery] DateTime? date = null,
            [FromQuery] string? branchCode = null,
            [FromQuery] int top = 10,
            [FromQuery] string? filterMode = null,
            [FromQuery] int? month = null,
            [FromQuery] int? year = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _snapshotService.GetTopVendorsAsync(
                    timeframe,
                    date,
                    branchCode,
                    top,
                    filterMode,
                    month,
                    year,
                    fromDate,
                    toDate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching top vendors from snapshot");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        #endregion
        [HttpPost("sync")]
        public async Task<IActionResult> SyncData([FromBody] ODataRequest request)
        {
            try
            {
                if (request.StartDate > request.EndDate)
                    return BadRequest(new { success = false, error = "Start date > End date" });

                if (request.StartDate < new DateTime(2020, 1, 1) || request.EndDate > DateTime.Now.AddDays(1))
                    return BadRequest(new { success = false, error = "Invalid date range" });

                _logger.LogInformation($"🔄 Manual Sync: {request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd}");

                var result = await _odataService.FetchAndSaveDataAsync(request);

                // مهم بعد أي manual sync
                _snapshotService.ClearAllSnapshots();
                await _snapshotService.WarmDefaultSnapshotsAsync();

                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in manual sync");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }
    }
}