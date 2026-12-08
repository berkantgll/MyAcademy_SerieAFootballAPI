using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchGoalDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchGoalsController : ControllerBase
    {
        private readonly SerieAContext _context;
        private readonly IMapper _mapper;

        public MatchGoalsController(SerieAContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetMatchGoals()
        {
            var goals = await _context.MatchGoals
                .Include(x => x.Team)
                .ToListAsync();

            var result = _mapper.Map<List<ResultMatchGoalDto>>(goals);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMatchGoalById(int id)
        {
            var goal = await _context.MatchGoals
                .Include(x => x.Team)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (goal == null)
            {
                return NotFound("Gol bulunamadı.");
            }

            var result = _mapper.Map<ResultMatchGoalDto>(goal);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatchGoal(CreateMatchGoalDto createMatchGoalDto)
        {
            var match = await _context.Matches
                .FindAsync(createMatchGoalDto.MatchId);

            if (match == null)
            {
                return BadRequest("Maç bulunamadı.");
            }

            if (createMatchGoalDto.TeamId != match.HomeTeamId &&
                createMatchGoalDto.TeamId != match.AwayTeamId)
            {
                return BadRequest("Bu takım ilgili maçta oynamıyor.");
            }

            if (createMatchGoalDto.Minute < 1 ||
                createMatchGoalDto.Minute > 120)
            {
                return BadRequest("Geçersiz gol dakikası.");
            }

            var goal = _mapper.Map<MatchGoal>(createMatchGoalDto);

            await _context.MatchGoals.AddAsync(goal);
            await _context.SaveChangesAsync();

            return Ok("Gol başarıyla eklendi.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMatchGoal(int id, UpdateMatchGoalDto updateMatchGoalDto)
        {
            var goal = await _context.MatchGoals.FindAsync(id);

            if (goal == null)
            {
                return NotFound("Gol bulunamadı.");
            }

            var match = await _context.Matches
                .FindAsync(updateMatchGoalDto.MatchId);

            if (match == null)
            {
                return BadRequest("Maç bulunamadı.");
            }

            if (updateMatchGoalDto.TeamId != match.HomeTeamId &&
                updateMatchGoalDto.TeamId != match.AwayTeamId)
            {
                return BadRequest("Bu takım ilgili maçta oynamıyor.");
            }

            if (updateMatchGoalDto.Minute < 1 ||
                updateMatchGoalDto.Minute > 120)
            {
                return BadRequest("Geçersiz gol dakikası.");
            }

            _mapper.Map(updateMatchGoalDto, goal);

            await _context.SaveChangesAsync();

            return Ok("Gol başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatchGoal(int id)
        {
            var goal = await _context.MatchGoals.FindAsync(id);

            if (goal == null)
            {
                return NotFound("Gol bulunamadı.");
            }

            _context.MatchGoals.Remove(goal);

            await _context.SaveChangesAsync();

            return Ok("Gol başarıyla silindi.");
        }
    }
}