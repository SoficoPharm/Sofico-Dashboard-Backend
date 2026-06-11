using DBSales.Services;
using Microsoft.AspNetCore.Mvc;

namespace DBSales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockSummaryController : ControllerBase
    {
        private readonly StockSummaryService _service;

        public StockSummaryController(StockSummaryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentMonth()
        {
            var data = await _service.GetCurrentMonthAsync();

            if (data == null)
                return Ok(new { message = "No data found for current month" });

            return Ok(data);
        }
    }
}