using Microsoft.AspNetCore.Mvc;
using SerieA.WebUI.Helpers;
using SerieA.WebUI.ViewModels;
using SerieA.WebUI.ViewModels.Admin;
using System.Net.Http.Json;

namespace SerieA.WebUI.Controllers.Admin
{
    public class AdminTeamsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminTeamsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync("api/Teams");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    await ApiErrorHelper.GetErrorMessageAsync(response));
            }

            var teams = await response.Content
                .ReadFromJsonAsync<List<ResultTeamViewModel>>();

            return View(teams ?? new List<ResultTeamViewModel>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TeamFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TeamFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.PostAsJsonAsync("api/Teams", model);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await ApiErrorHelper
                    .GetErrorMessageAsync(response);

                ModelState.AddModelError(string.Empty, errorMessage);

                return View(model);
            }

            TempData["SuccessMessage"] = "Takım başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync($"api/Teams/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    await ApiErrorHelper.GetErrorMessageAsync(response));
            }

            var team = await response.Content
                .ReadFromJsonAsync<ResultTeamViewModel>();

            if (team == null)
            {
                return NotFound("Takım bulunamadı.");
            }

            var model = new TeamFormViewModel
            {
                Id = team.Id,
                Name = team.Name,
                LogoUrl = team.LogoUrl,
                City = team.City,
                Stadium = team.Stadium
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TeamFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest("Geçersiz takım numarası.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.PutAsJsonAsync(
                $"api/Teams/{id}", model);

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await ApiErrorHelper
                    .GetErrorMessageAsync(response);

                ModelState.AddModelError(string.Empty, errorMessage);

                return View(model);
            }

            TempData["SuccessMessage"] = "Takım başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.DeleteAsync($"api/Teams/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = await ApiErrorHelper
                    .GetErrorMessageAsync(response);
            }
            else
            {
                TempData["SuccessMessage"] = "Takım başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}