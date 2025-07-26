using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TodoProject.Controllers
{
    [Route("api/[controller]")]     // will provide the routing  will discuss later 
    [ApiController] // This is to define it as an API controller insted of normal controloler in MVC
    public class ValueController : ControllerBase //To use ValueController we nee dto inherit ControllerBase is used for API controllers 
    {
        // below methods is tremed as end POINT ***
        [HttpGet(Name = "GetWeatherForecasts")]


        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                
            })
            .ToArray();
        }
    }
}
