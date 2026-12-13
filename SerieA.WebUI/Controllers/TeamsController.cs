using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.ViewModels;
using System.Net.Http.Json;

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

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode,
                    "Takım bilgileri alınamadı.");
            }

            var teams = await response.Content
                .ReadFromJsonAsync<List<ResultTeamViewModel>>();

            return View(teams ?? new List<ResultTeamViewModel>());
        }
    }
}