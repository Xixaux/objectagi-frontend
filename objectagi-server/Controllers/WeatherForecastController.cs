using Microsoft.AspNetCore.Mvc;


namespace FrontEndObjectAGI.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {

		public static string MainUserComment;


        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        [HttpGet]
        public IActionResult Get()
        {
            var rng = new Random();
            var weather = new
            {
                Date = DateTime.Now.ToString("yyyy-MM-dd"),
                TemperatureC = rng.Next(-20, 55),
                Summary = Summaries[rng.Next(Summaries.Length)]
            };
            return Ok(weather);
        }

        [HttpPost]
        public IActionResult Post([FromBody] WeatherInput input)
        {





            if (string.IsNullOrEmpty(input.UserComment))
            {
                return BadRequest("Query cannot be empty");
            }




			return Ok(new { Message = "(AI Name):" + " " +  input.UserComment });


			

        }
    }

    public class WeatherInput
    {
        public string UserComment { get; set; }
    }
}