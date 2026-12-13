using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SerieA.WebUI.Helpers;
using SerieA.WebUI.ViewModels;
using SerieA.WebUI.ViewModels.Admin;

namespace SerieA.WebUI.Controllers.Admin
{
    public class AdminMatchesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminMatchesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync("api/Matches");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    await ApiErrorHelper.GetErrorMessageAsync(response));
            }

            var matches = await response.Content
                .ReadFromJsonAsync<List<ResultMatchViewModel>>();

            return View(matches ?? new List<ResultMatchViewModel>());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadTeamsAsync();

            return View(new MatchFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MatchFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadTeamsAsync();

                return View(model);
            }

            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.PostAsJsonAsync(
                "api/Matches", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    string.Empty,
                    await ApiErrorHelper.GetErrorMessageAsync(response));

                await LoadTeamsAsync();

                return View(model);
            }

            TempData["SuccessMessage"] = "Maç başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync($"api/Matches/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    await ApiErrorHelper.GetErrorMessageAsync(response));
            }

            var match = await response.Content
                .ReadFromJsonAsync<ResultMatchDetailViewModel>();

            if (match == null)
            {
                return NotFound("Maç bulunamadı.");
            }

            var model = new MatchFormViewModel
            {
                Id = match.Id,
                HomeTeamId = match.HomeTeamId,
                AwayTeamId = match.AwayTeamId,
                Week = match.Week,
                MatchDate = match.MatchDate,
                HomeScore = match.HomeScore,
                AwayScore = match.AwayScore,
                Status = match.Status,
                Stadium = match.Stadium
            };

            await LoadTeamsAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, MatchFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest("Geçersiz maç numarası.");
            }

            if (!ModelState.IsValid)
            {
                await LoadTeamsAsync();

                return View(model);
            }

            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.PutAsJsonAsync(
                $"api/Matches/{id}", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    string.Empty,
                    await ApiErrorHelper.GetErrorMessageAsync(response));

                await LoadTeamsAsync();

                return View(model);
            }

            TempData["SuccessMessage"] = "Maç başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.DeleteAsync($"api/Matches/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = await ApiErrorHelper
                    .GetErrorMessageAsync(response);
            }
            else
            {
                TempData["SuccessMessage"] = "Maç başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync($"api/Matches/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    await ApiErrorHelper.GetErrorMessageAsync(response));
            }

            var match = await response.Content
                .ReadFromJsonAsync<ResultMatchDetailViewModel>();

            if (match == null)
            {
                return NotFound("Maç bulunamadı.");
            }

            return View(match);
        }

        private async Task LoadTeamsAsync()
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync("api/Teams");

            var teams = new List<ResultTeamViewModel>();

            if (response.IsSuccessStatusCode)
            {
                teams = await response.Content
                    .ReadFromJsonAsync<List<ResultTeamViewModel>>()
                    ?? new List<ResultTeamViewModel>();
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    await ApiErrorHelper.GetErrorMessageAsync(response));
            }

            ViewBag.Teams = new SelectList(
                teams.OrderBy(x => x.Name),
                "Id",
                "Name");
        }
    }
}