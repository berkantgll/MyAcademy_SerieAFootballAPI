using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.StandingDtos;
using SerieA.API.Enums;

namespace SerieA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StandingsController : ControllerBase
    {
        private readonly SerieAContext _context;

        public StandingsController(SerieAContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetStandings()
        {
            var teams = await _context.Teams.ToListAsync();

            var matches = await _context.Matches
                   .Where(x => x.Status == MatchStatus.Completed
                     && x.HomeScore != null
                     && x.AwayScore != null)
                   .ToListAsync();

            var standings = new List<ResultStandingDto>();

            foreach (var team in teams)
            {
                var teamMatches = matches
                    .Where(x => x.AwayTeamId == team.Id || x.HomeTeamId == team.Id).ToList();

                int played = teamMatches.Count;

                int homeWins = teamMatches.Count(x => x.HomeTeamId == team.Id && x.HomeScore > x.AwayScore);

                int awayWins = teamMatches.Count(x => x.AwayTeamId == team.Id && x.AwayScore > x.HomeScore);

                int wins = homeWins + awayWins;

                int draws = teamMatches.Count(x => x.AwayScore == x.HomeScore);

                int losses = played - (wins + draws);

                int homeGoals = teamMatches
                    .Where(x => x.HomeTeamId == team.Id)
                    .Sum(x => x.HomeScore ?? 0);

                int awayGoals = teamMatches
                    .Where(x => x.AwayTeamId == team.Id)
                    .Sum(x => x.AwayScore ?? 0);

                int totalGoals = homeGoals + awayGoals;

                int homeGoalsAgainst = teamMatches
                    .Where(x => x.HomeTeamId == team.Id)
                    .Sum(x => x.AwayScore ?? 0);

                int awayGoalsAgainst = teamMatches
                    .Where(x => x.AwayTeamId == team.Id)
                    .Sum(x => x.HomeScore ?? 0);

                int goalsAgainst = homeGoalsAgainst + awayGoalsAgainst;

                int goalDifference = totalGoals - goalsAgainst;

                int points = (wins * 3) + draws;

                var standing = new ResultStandingDto
                {
                    TeamId = team.Id,
                    TeamName = team.Name,
                    TeamLogoUrl = team.LogoUrl,
                    Played = played,
                    Wins = wins,
                    Draws = draws,
                    Losses = losses,
                    GoalsFor = totalGoals,
                    GoalsAgainst = goalsAgainst,
                    GoalDifference = goalDifference,
                    Points = points
                };

                standings.Add(standing);

            }

            var orderedStandings = standings
                .OrderByDescending(x => x.Points)
                .ThenByDescending(x => x.GoalDifference)
                .ThenByDescending(x => x.GoalsFor)
                .ToList();

            for (int i = 0; i < orderedStandings.Count; i++)
            {
                orderedStandings[i].Rank = i + 1;
            }

            return Ok(orderedStandings);
        }
    }
}
