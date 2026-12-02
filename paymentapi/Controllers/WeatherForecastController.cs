using Microsoft.AspNetCore.Mvc;

namespace paymentapi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("payments")]
        public IActionResult GetPayment()
        {
            return Ok(new
            {
                PaymentId = "PAY-10001",
                OrderId = 1001,
                Amount = 5000,
                Currency = "PKR",
                Status = "Successful",
                TransactionReference = "TXN-987654"
            });
        }
    }
}
