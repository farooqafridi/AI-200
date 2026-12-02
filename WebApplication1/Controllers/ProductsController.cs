using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Entities;
using Microsoft.EntityFrameworkCore;


namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _client;

        public ProductsController(AppDbContext context, IHttpClientFactory factory)
        {
            _context = context;

            _client = factory.CreateClient("MyExternalApi");

        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Products.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok(product);
        }

        [HttpGet("DoPayment")]
        public async Task<IActionResult> DoPayment()
        {

            var response = await _client.GetAsync("WeatherForecast/payments");

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<object>();

            return Ok(result);
        }
    }
}
