using Microsoft.AspNetCore.Mvc;
using LoomaBackend.Services.Interfaces;

namespace LoomaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly IProductService _productService;

        public SearchController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest(new { message = "Search term is required" });

            var products = await _productService.SearchProductsAsync(q);
            return Ok(products);
        }

        [HttpGet("suggestions")]
        public async Task<IActionResult> GetSuggestions([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
                return Ok(new string[] { });

            var products = await _productService.SearchProductsAsync(q);
            var suggestions = products
                .Select(p => p.Name)
                .Distinct()
                .Take(5)
                .ToList();

            return Ok(suggestions);
        }
    }
}
