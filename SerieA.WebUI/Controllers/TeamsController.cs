using Microsoft.AspNetCore.Mvc;

namespace SerieA.WebUI.Controllers
{
    public class TeamsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TeamsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync("api/Teams");

            var jsonData = await response.Content.ReadAsStringAsync();

            return Content(jsonData, "application/json");
        }
    }
}