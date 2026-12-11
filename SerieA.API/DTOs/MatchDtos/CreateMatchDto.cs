using System.ComponentModel.DataAnnotations;
using SerieA.API.Enums;

namespace SerieA.API.DTOs.MatchDtos
{
    public class CreateMatchDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Ev sahibi takım seçilmelidir.")]
        public int HomeTeamId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Deplasman takımı seçilmelidir.")]
        public int AwayTeamId { get; set; }

        [Range(1, 38, ErrorMessage = "Hafta 1 ile 38 arasında olmalıdır.")]
        public int Week { get; set; }

        public DateTime MatchDate { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Skor negatif olamaz.")]
        public int? HomeScore { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Skor negatif olamaz.")]
        public int? AwayScore { get; set; }

        [EnumDataType(typeof(MatchStatus), ErrorMessage = "Geçersiz maç durumu.")]
        public MatchStatus Status { get; set; } = MatchStatus.Scheduled;

        [Required(ErrorMessage = "Stadyum adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Stadyum adı 150 karakteri geçemez.")]
        public string Stadium { get; set; } = string.Empty;
    }
}