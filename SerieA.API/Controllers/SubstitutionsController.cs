using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.SubstitutionDtos;
using SerieA.API.Entities;

namespace SerieA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubstitutionsController : ControllerBase
    {
        private readonly SerieAContext _context;
        private readonly IMapper _mapper;

        public SubstitutionsController(SerieAContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetSubstitutions()
        {
            var substitutions = await _context.Substitutions
                .Include(x => x.Team)
                .ToListAsync();

            var result = _mapper.Map<List<ResultSubstitutionDto>>(substitutions);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubstitutionById(int id)
        {
            var substitution = await _context.Substitutions
                .Include(x => x.Team)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (substitution == null)
            {
                return NotFound("Oyuncu değişikliği bulunamadı.");
            }

            var result = _mapper.Map<ResultSubstitutionDto>(substitution);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSubstitution(CreateSubstitutionDto createSubstitutionDto)
        {
            var match = await _context.Matches
                .FindAsync(createSubstitutionDto.MatchId);

            if (match == null)
            {
                return BadRequest("Maç bulunamadı.");
            }

            if (createSubstitutionDto.TeamId != match.HomeTeamId &&
                createSubstitutionDto.TeamId != match.AwayTeamId)
            {
                return BadRequest("Bu takım ilgili maçta oynamıyor.");
            }

            if (createSubstitutionDto.Minute < 1 ||
                createSubstitutionDto.Minute > 120)
            {
                return BadRequest("Geçersiz oyuncu değişikliği dakikası.");
            }

            if (string.IsNullOrWhiteSpace(createSubstitutionDto.PlayerIn) ||
                string.IsNullOrWhiteSpace(createSubstitutionDto.PlayerOut))
            {
                return BadRequest("Oyuncu isimleri boş bırakılamaz.");
            }

            if (string.Equals(
                createSubstitutionDto.PlayerIn.Trim(),
                createSubstitutionDto.PlayerOut.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Giren ve çıkan oyuncu aynı olamaz.");
            }

            var substitution = _mapper.Map<Substitution>(createSubstitutionDto);

            await _context.Substitutions.AddAsync(substitution);
            await _context.SaveChangesAsync();

            return Ok("Oyuncu değişikliği başarıyla eklendi.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubstitution(int id, UpdateSubstitutionDto updateSubstitutionDto)
        {
            var substitution = await _context.Substitutions.FindAsync(id);

            if (substitution == null)
            {
                return NotFound("Oyuncu değişikliği bulunamadı.");
            }

            var match = await _context.Matches
                .FindAsync(updateSubstitutionDto.MatchId);

            if (match == null)
            {
                return BadRequest("Maç bulunamadı.");
            }

            if (updateSubstitutionDto.TeamId != match.HomeTeamId &&
                updateSubstitutionDto.TeamId != match.AwayTeamId)
            {
                return BadRequest("Bu takım ilgili maçta oynamıyor.");
            }

            if (updateSubstitutionDto.Minute < 1 ||
                updateSubstitutionDto.Minute > 120)
            {
                return BadRequest("Geçersiz oyuncu değişikliği dakikası.");
            }

            if (string.IsNullOrWhiteSpace(updateSubstitutionDto.PlayerIn) ||
                string.IsNullOrWhiteSpace(updateSubstitutionDto.PlayerOut))
            {
                return BadRequest("Oyuncu isimleri boş bırakılamaz.");
            }

            if (string.Equals(
                updateSubstitutionDto.PlayerIn.Trim(),
                updateSubstitutionDto.PlayerOut.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Giren ve çıkan oyuncu aynı olamaz.");
            }

            _mapper.Map(updateSubstitutionDto, substitution);

            await _context.SaveChangesAsync();

            return Ok("Oyuncu değişikliği başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubstitution(int id)
        {
            var substitution = await _context.Substitutions.FindAsync(id);

            if (substitution == null)
            {
                return NotFound("Oyuncu değişikliği bulunamadı.");
            }

            _context.Substitutions.Remove(substitution);

            await _context.SaveChangesAsync();

            return Ok("Oyuncu değişikliği başarıyla silindi.");
        }
    }
}