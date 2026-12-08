using SerieA.API.Enums;

namespace SerieA.API.DTOs.MatchDtos
{
    public class ResultMatchDto
    {
        public int Id { get; set; }
        public int HomeTeamId { get; set; }
        public string HomeTeamName { get; set; } = string.Empty;
        public string HomeTeamLogoUrl { get; set; } = string.Empty;
        public int AwayTeamId { get; set; }
        public string AwayTeamName { get; set; } = string.Empty;
        public string AwayTeamLogoUrl { get; set; } = string.Empty;
        public int Week { get; set; }
        public DateTime MatchDate { get; set; }
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public MatchStatus Status { get; set; }
        public string Stadium { get; set; } = string.Empty;
    }
}