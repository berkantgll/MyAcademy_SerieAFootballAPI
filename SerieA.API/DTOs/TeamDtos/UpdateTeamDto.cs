namespace SerieA.API.DTOs.TeamDtos
{
    public class UpdateTeamDto
    {
        public string Name { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Stadium { get; set; } = string.Empty;
    }
}