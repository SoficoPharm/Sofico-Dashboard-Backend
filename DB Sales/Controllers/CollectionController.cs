using Microsoft.AspNetCore.Mvc;
using DBSales.Services;
using DBSales.DTOs;

namespace DBSales.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CollectionController : ControllerBase
    {
        private readonly CollectionService _service;

        public CollectionController(CollectionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCollections(
            [FromQuery] string timeframe = "Today",
            [FromQuery] DateTime? date = null)
        {
            var result = await _service.GetCollectionsAsync(timeframe, date ?? DateTime.Today);
            return Ok(result);
        }
    }
}