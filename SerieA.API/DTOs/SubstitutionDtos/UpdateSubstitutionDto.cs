namespace SerieA.API.DTOs.SubstitutionDtos
{
    public class UpdateSubstitutionDto
    {
        public int MatchId { get; set; }
        public int TeamId { get; set; }
        public string PlayerIn { get; set; } = string.Empty;
        public string PlayerOut { get; set; } = string.Empty;
        public int Minute { get; set; }
    }
}