using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SerieA.WebUI.Helpers;
using SerieA.WebUI.ViewModels;
using SerieA.WebUI.ViewModels.Admin;
using System.Net.Http.Json;

namespace SerieA.WebUI.Controllers.Admin
{
    public class AdminMatchCardsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminMatchCardsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int matchId)
        {
            if (!await LoadMatchTeamsAsync(matchId))
            {
                return NotFound("Maç bilgileri alınamadı.");
            }

            var model = new MatchCardFormViewModel
            {
                MatchId = matchId
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            MatchCardFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadMatchTeamsAsync(model.MatchId);

                return View(model);
            }

            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.PostAsJsonAsync(
                "api/MatchCards", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    string.Empty,
                    await ApiErrorHelper.GetErrorMessageAsync(response));

                await LoadMatchTeamsAsync(model.MatchId);

                return View(model);
            }

            TempData["SuccessMessage"] = "Kart başarıyla eklendi.";

            return RedirectToAction(
                "Detail",
                "AdminMatches",
                new { id = model.MatchId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync($"api/MatchCards/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(
                    (int)response.StatusCode,
                    await ApiErrorHelper.GetErrorMessageAsync(response));
            }

            var card = await response.Content
                .ReadFromJsonAsync<ResultMatchCardViewModel>();

            if (card == null)
            {
                return NotFound("Kart kaydı bulunamadı.");
            }

            var model = new MatchCardFormViewModel
            {
                Id = card.Id,
                MatchId = card.MatchId,
                TeamId = card.TeamId,
                PlayerName = card.PlayerName,
                Minute = card.Minute,
                CardType = card.CardType
            };

            if (!await LoadMatchTeamsAsync(model.MatchId))
            {
                return NotFound("Maç bilgileri alınamadı.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, MatchCardFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest("Geçersiz kart numarası.");
            }

            if (!ModelState.IsValid)
            {
                await LoadMatchTeamsAsync(model.MatchId);

                return View(model);
            }

            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.PutAsJsonAsync(
                $"api/MatchCards/{id}", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    string.Empty,
                    await ApiErrorHelper.GetErrorMessageAsync(response));

                await LoadMatchTeamsAsync(model.MatchId);

                return View(model);
            }

            TempData["SuccessMessage"] = "Kart başarıyla güncellendi.";

            return RedirectToAction(
                "Detail",
                "AdminMatches",
                new { id = model.MatchId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int matchId)
        {
            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.DeleteAsync(
                $"api/MatchCards/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = await ApiErrorHelper
                    .GetErrorMessageAsync(response);
            }
            else
            {
                TempData["SuccessMessage"] = "Kart başarıyla silindi.";
            }

            return RedirectToAction(
                "Detail",
                "AdminMatches",
                new { id = matchId });
        }

        private async Task<bool> LoadMatchTeamsAsync(int matchId)
        {
            ViewBag.Teams = new SelectList(
                new List<ResultTeamViewModel>(), "Id", "Name");

            var client = _httpClientFactory.CreateClient("SerieAApi");

            var response = await client.GetAsync(
                $"api/Matches/{matchId}");

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(
                    string.Empty,
                    await ApiErrorHelper.GetErrorMessageAsync(response));

                return false;
            }

            var match = await response.Content
                .ReadFromJsonAsync<ResultMatchDetailViewModel>();

            if (match == null)
            {
                ModelState.AddModelError(
                    string.Empty, "Maç bulunamadı.");

                return false;
            }

            var teams = new List<ResultTeamViewModel>
            {
                new ResultTeamViewModel
                {
                    Id = match.HomeTeamId,
                    Name = match.HomeTeamName
                },
                new ResultTeamViewModel
                {
                    Id = match.AwayTeamId,
                    Name = match.AwayTeamName
                }
            };

            ViewBag.Teams = new SelectList(teams, "Id", "Name");

            ViewBag.MatchTitle =
                $"{match.HomeTeamName} - {match.AwayTeamName}";

            return true;
        }
    }
}