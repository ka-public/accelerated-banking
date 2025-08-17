using Microsoft.AspNetCore.Mvc;

namespace AcceleratedBanking.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var response = new
            {
                status = "ok",
                time = DateTime.UtcNow.ToString("o"),
                // convert time to PST
                pstTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "Pacific Standard Time").ToString("o")
            };
            return Ok(response);
        }
    }
}
