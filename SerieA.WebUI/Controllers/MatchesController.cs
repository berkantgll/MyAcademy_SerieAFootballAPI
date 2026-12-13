using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.ViewModels;
using System.Net.Http.Json;

namespace SerieA.WebUI.Controllers
{
    public class MatchesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MatchesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int week = 1)
        {
            if (week < 1 || week > 38)
            {
                return BadRequest("Geçersiz hafta numarası.");
            }

            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync($"api/Matches/week/{week}");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode,
                    "Fikstür bilgileri alınamadı.");
            }

            var matches = await response.Content
                .ReadFromJsonAsync<List<ResultMatchViewModel>>();

            ViewBag.CurrentWeek = week;

            return View(matches ?? new List<ResultMatchViewModel>());
        }

        public async Task<IActionResult> Detail(int id)
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync($"api/Matches/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode,
                    "Maç bilgileri alınamadı.");
            }

            var match = await response.Content
                .ReadFromJsonAsync<ResultMatchDetailViewModel>();

            if (match == null)
            {
                return NotFound("Maç bulunamadı.");
            }

            return View(match);
        }
    }
}