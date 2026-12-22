using Microsoft.AspNetCore.Mvc;

namespace lab16_kalinichenkoIKM_724a.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Sunny", "Cloudy", "Rainy", "Stormy", "Windy", "Snowy"
        };

        [HttpGet]
        public IEnumerable<string> Get()
        {
            return Summaries;
        }
    }
}