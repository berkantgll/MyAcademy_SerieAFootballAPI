using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchDtos;
using SerieA.API.Entities;
using SerieA.API.Enums;

namespace SerieA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchesController : ControllerBase
    {
        private readonly SerieAContext _context;
        private readonly IMapper _mapper;

        public MatchesController(SerieAContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetMatches()
        {
            var matches = await _context.Matches
                .Include(x => x.HomeTeam)
                .Include(x => x.AwayTeam)
                .ToListAsync();

            var result = _mapper.Map<List<ResultMatchDto>>(matches);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatch(CreateMatchDto createMatchDto)
        {
            if (createMatchDto.HomeTeamId == createMatchDto.AwayTeamId)
            {
                return BadRequest("Bir takım kendisiyle maç yapamaz.");
            }

            if (createMatchDto.Status == MatchStatus.Completed
                && (createMatchDto.HomeScore == null
                || createMatchDto.AwayScore == null))
            {
                return BadRequest("Tamamlanan maçlarda skor bilgileri zorunludur.");
            }

            if (createMatchDto.MatchDate == default)
            {
                return BadRequest("Maç tarihi girilmelidir.");
            }

            var homeTeamExists = await _context.Teams
                .AnyAsync(x => x.Id == createMatchDto.HomeTeamId);

            var awayTeamExists = await _context.Teams
                .AnyAsync(x => x.Id == createMatchDto.AwayTeamId);

            if (!homeTeamExists || !awayTeamExists)
            {
                return BadRequest("Takımlardan biri bulunamadı.");
            }

            // YENİ: Haftalık maç çakışması kontrolü
            var matchExists = await _context.Matches
                .AnyAsync(x => x.Week == createMatchDto.Week
                    && (x.HomeTeamId == createMatchDto.HomeTeamId
                    || x.AwayTeamId == createMatchDto.HomeTeamId
                    || x.HomeTeamId == createMatchDto.AwayTeamId
                    || x.AwayTeamId == createMatchDto.AwayTeamId));

            if (matchExists)
            {
                return BadRequest("Takımlardan birinin bu haftada zaten maçı bulunmaktadır.");
            }

            var match = _mapper.Map<Match>(createMatchDto);

            await _context.Matches.AddAsync(match);

            await _context.SaveChangesAsync();

            return Ok("Maç başarıyla oluşturuldu.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMatchById(int id)
        {
            var match = await _context.Matches
                .Include(x => x.HomeTeam)
                .Include(x => x.AwayTeam)
                .Include(x => x.Goals)
                    .ThenInclude(x => x.Team)
                .Include(x => x.Cards)
                    .ThenInclude(x => x.Team)
                .Include(x => x.Substitutions)
                    .ThenInclude(x => x.Team)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (match == null)
            {
                return NotFound("Maç bulunamadı.");
            }

            var result = _mapper.Map<ResultMatchDetailDto>(match);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMatch(int id, UpdateMatchDto updateMatchDto)
        {
            var match = await _context.Matches.FindAsync(id);

            if (match == null)
            {
                return NotFound("Maç bulunamadı.");
            }

            if (updateMatchDto.HomeTeamId == updateMatchDto.AwayTeamId)
            {
                return BadRequest("Bir takım kendisiyle maç yapamaz.");
            }

            if (updateMatchDto.Status == MatchStatus.Completed
                && (updateMatchDto.HomeScore == null
                || updateMatchDto.AwayScore == null))
            {
                return BadRequest("Tamamlanan maçlarda skor bilgileri zorunludur.");
            }

            if (updateMatchDto.MatchDate == default)
            {
                return BadRequest("Maç tarihi girilmelidir.");
            }

            var homeTeamExists = await _context.Teams
                .AnyAsync(x => x.Id == updateMatchDto.HomeTeamId);

            var awayTeamExists = await _context.Teams
                .AnyAsync(x => x.Id == updateMatchDto.AwayTeamId);

            if (!homeTeamExists || !awayTeamExists)
            {
                return BadRequest("Takımlardan biri bulunamadı.");
            }

            // haftalık maç çakışması kontrolü
            var matchExists = await _context.Matches
                .AnyAsync(x => x.Id != id
                    && x.Week == updateMatchDto.Week
                    && (x.HomeTeamId == updateMatchDto.HomeTeamId
                    || x.AwayTeamId == updateMatchDto.HomeTeamId
                    || x.HomeTeamId == updateMatchDto.AwayTeamId
                    || x.AwayTeamId == updateMatchDto.AwayTeamId));

            if (matchExists)
            {
                return BadRequest("Takımlardan birinin bu haftada zaten maçı bulunmaktadır.");
            }

               bool teamsChanged =
                    match.HomeTeamId != updateMatchDto.HomeTeamId
                    || match.AwayTeamId != updateMatchDto.AwayTeamId;

            if (teamsChanged)
            {
                bool hasGoals = await _context.MatchGoals
                    .AnyAsync(x => x.MatchId == id);

                bool hasCards = await _context.MatchCards
                    .AnyAsync(x => x.MatchId == id);

                bool hasSubstitutions = await _context.Substitutions
                    .AnyAsync(x => x.MatchId == id);

                if (hasGoals || hasCards || hasSubstitutions)
                {
                    return BadRequest("Maç olayları bulunan maçın takımları değiştirilemez.");
                }
            }

            _mapper.Map(updateMatchDto, match);

            await _context.SaveChangesAsync();

            return Ok("Maç başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatch(int id)
        {
            var match = await _context.Matches.FindAsync(id);

            if (match == null)
            {
                return NotFound("Maç bulunamadı.");
            }

            _context.Matches.Remove(match);

            await _context.SaveChangesAsync();

            return Ok("Maç başarıyla silindi.");
        }

        [HttpGet("week/{week}")]
        public async Task<IActionResult> GetMatchesByWeek(int week)
        {
            if (week < 1 || week > 38)
            {
                return BadRequest("Geçersiz hafta numarası.");
            }

            var matches = await _context.Matches
                .Where(x => x.Week == week)
                .Include(x => x.HomeTeam)
                .Include(x => x.AwayTeam)
                .ToListAsync();

            var result = _mapper.Map<List<ResultMatchDto>>(matches);

            return Ok(result);
        }
    }
}