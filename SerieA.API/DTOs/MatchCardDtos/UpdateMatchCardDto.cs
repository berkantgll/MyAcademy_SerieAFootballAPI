using SerieA.API.Enums;

namespace SerieA.API.DTOs.MatchCardDtos
{
    public class UpdateMatchCardDto
    {
        public int MatchId { get; set; }
        public int TeamId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public int Minute { get; set; }
        public CardType CardType { get; set; }
    }
}