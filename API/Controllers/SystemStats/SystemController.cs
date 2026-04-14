using Application.Contracts.Stats;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.SystemStats
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemController(IPublicSystemService _systemService) : ControllerBase
    {
        [HttpGet("public-stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _systemService.GetPublicSystemStatsAsync();
            return Ok(stats);
        }
    }
}
