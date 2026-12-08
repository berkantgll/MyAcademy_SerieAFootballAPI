using SerieA.API.Enums;

namespace SerieA.API.DTOs.MatchCardDtos
{
    public class ResultMatchCardDto
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string PlayerName { get; set; } = string.Empty;
        public int Minute { get; set; }
        public CardType CardType { get; set; }
    }
}