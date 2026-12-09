using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchDtos;
using SerieA.API.Entities;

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

            var homeTeamExists = await _context.Teams
                .AnyAsync(x => x.Id == createMatchDto.HomeTeamId);

            var awayTeamExists = await _context.Teams
                .AnyAsync(x => x.Id == createMatchDto.AwayTeamId);

            if (!homeTeamExists || !awayTeamExists)
            {
                return BadRequest("Takımlardan biri bulunamadı.");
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
                .Include(x=>x.Goals).ThenInclude(x=>x.Team)
                .Include(x=>x.Cards).ThenInclude(x=>x.Team)
                .Include(x=>x.Substitutions).ThenInclude(x=>x.Team)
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

            var homeTeamExists = await _context.Teams
                .AnyAsync(x => x.Id == updateMatchDto.HomeTeamId);

            var awayTeamExists = await _context.Teams
                .AnyAsync(x => x.Id == updateMatchDto.AwayTeamId);

            if (!homeTeamExists || !awayTeamExists)
            {
                return BadRequest("Takımlardan biri bulunamadı.");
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