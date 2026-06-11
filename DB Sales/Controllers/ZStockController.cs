using DBSales.Services;
using Microsoft.AspNetCore.Mvc;

namespace DBSales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZStockController : ControllerBase
    {
        private readonly ZStockService _service;

        public ZStockController(ZStockService service)
        {
            _service = service;
        }

        [HttpGet("total-wavrage")]
        public async Task<IActionResult> GetTotalWavrage()
        {
            var total = await _service.GetTotalWavrageAsync();

            return Ok(total);
        }
    }
}