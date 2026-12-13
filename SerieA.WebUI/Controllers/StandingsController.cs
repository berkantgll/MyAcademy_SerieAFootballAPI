using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.ViewModels;
using System.Net.Http.Json;

namespace SerieA.WebUI.Controllers
{
    public class StandingsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StandingsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync("api/Standings");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode,
                    "Puan durumu alınamadı.");
            }

            var standings = await response.Content
                .ReadFromJsonAsync<List<ResultStandingViewModel>>();

            return View(standings ?? new List<ResultStandingViewModel>());
        }
    }
}