using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.TeamDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly SerieAContext _context;
        private readonly IMapper _mapper;

        public TeamsController(SerieAContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetTeams()
        {
            var teams = await _context.Teams.ToListAsync();

            var result = _mapper.Map<List<ResultTeamDto>>(teams);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeam(CreateTeamDto createTeamDto)
        {
            bool teamExists = await _context.Teams
                .AnyAsync(x => x.Name == createTeamDto.Name);

            if (teamExists)
            {
                return BadRequest("Bu takım zaten kayıtlı.");
            }

            var team = _mapper.Map<Team>(createTeamDto);

            await _context.Teams.AddAsync(team);

            await _context.SaveChangesAsync();

            return Ok("Takım başarıyla eklendi.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeam(int id, UpdateTeamDto updateTeamDto)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team == null)
            {
                return NotFound("Takım bulunamadı.");
            }

            bool teamExists = await _context.Teams
                .AnyAsync(x => x.Name == updateTeamDto.Name
                    && x.Id != id);

            if (teamExists)
            {
                return BadRequest("Bu takım adı zaten kayıtlı.");
            }

            _mapper.Map(updateTeamDto, team);

            await _context.SaveChangesAsync();

            return Ok("Takım başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team == null)
            {
                return NotFound("Takım bulunamadı.");
            }

            bool hasMatches = await _context.Matches
                .AnyAsync(x => x.HomeTeamId == id
                    || x.AwayTeamId == id);

            if (hasMatches)
            {
                return BadRequest("Maç kaydı bulunan takım silinemez.");
            }

            _context.Teams.Remove(team);

            await _context.SaveChangesAsync();

            return Ok("Takım başarıyla silindi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeamById(int id)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team == null)
            {
                return NotFound("Takım bulunamadı.");
            }

            var result = _mapper.Map<ResultTeamDto>(team);

            return Ok(result);
        }
    }
}