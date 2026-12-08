using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using SerieA.API.DTOs.MatchCardDtos;
using SerieA.API.Entities;
using SerieA.API.Enums;

namespace SerieA.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchCardsController : ControllerBase
    {
        private readonly SerieAContext _context;
        private readonly IMapper _mapper;

        public MatchCardsController(SerieAContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetMatchCards()
        {
            var cards = await _context.MatchCards
                .Include(x => x.Team)
                .ToListAsync();

            var result = _mapper.Map<List<ResultMatchCardDto>>(cards);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMatchCardById(int id)
        {
            var card = await _context.MatchCards
                .Include(x => x.Team)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (card == null)
            {
                return NotFound("Kart bulunamadı.");
            }

            var result = _mapper.Map<ResultMatchCardDto>(card);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatchCard(CreateMatchCardDto createMatchCardDto)
        {
            var match = await _context.Matches
                .FindAsync(createMatchCardDto.MatchId);

            if (match == null)
            {
                return BadRequest("Maç bulunamadı.");
            }

            if (createMatchCardDto.TeamId != match.HomeTeamId &&
                createMatchCardDto.TeamId != match.AwayTeamId)
            {
                return BadRequest("Bu takım ilgili maçta oynamıyor.");
            }

            if (createMatchCardDto.Minute < 1 ||
                createMatchCardDto.Minute > 120)
            {
                return BadRequest("Geçersiz kart dakikası.");
            }

            if (!Enum.IsDefined(createMatchCardDto.CardType))
            {
                return BadRequest("Geçersiz kart türü.");
            }

            var card = _mapper.Map<MatchCard>(createMatchCardDto);

            await _context.MatchCards.AddAsync(card);
            await _context.SaveChangesAsync();

            return Ok("Kart başarıyla eklendi.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMatchCard(int id, UpdateMatchCardDto updateMatchCardDto)
        {
            var card = await _context.MatchCards.FindAsync(id);

            if (card == null)
            {
                return NotFound("Kart bulunamadı.");
            }

            var match = await _context.Matches
                .FindAsync(updateMatchCardDto.MatchId);

            if (match == null)
            {
                return BadRequest("Maç bulunamadı.");
            }

            if (updateMatchCardDto.TeamId != match.HomeTeamId &&
                updateMatchCardDto.TeamId != match.AwayTeamId)
            {
                return BadRequest("Bu takım ilgili maçta oynamıyor.");
            }

            if (updateMatchCardDto.Minute < 1 ||
                updateMatchCardDto.Minute > 120)
            {
                return BadRequest("Geçersiz kart dakikası.");
            }

            if (!Enum.IsDefined(updateMatchCardDto.CardType))
            {
                return BadRequest("Geçersiz kart türü.");
            }

            _mapper.Map(updateMatchCardDto, card);

            await _context.SaveChangesAsync();

            return Ok("Kart başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatchCard(int id)
        {
            var card = await _context.MatchCards.FindAsync(id);

            if (card == null)
            {
                return NotFound("Kart bulunamadı.");
            }

            _context.MatchCards.Remove(card);

            await _context.SaveChangesAsync();

            return Ok("Kart başarıyla silindi.");
        }
    }
}