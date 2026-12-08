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
                return NotFound("Takım Bulunamadı");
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