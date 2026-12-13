using System.ComponentModel.DataAnnotations;

namespace SerieA.WebUI.ViewModels.Admin
{
    public class MatchFormViewModel
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Ev sahibi takım seçilmelidir.")]
        public int HomeTeamId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Deplasman takımı seçilmelidir.")]
        public int AwayTeamId { get; set; }

        [Range(1, 38,
            ErrorMessage = "Hafta 1 ile 38 arasında olmalıdır.")]
        public int Week { get; set; } = 1;

        [Required(ErrorMessage = "Maç tarihi zorunludur.")]
        public DateTime MatchDate { get; set; } = DateTime.Now;

        [Range(0, int.MaxValue,
            ErrorMessage = "Skor negatif olamaz.")]
        public int? HomeScore { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Skor negatif olamaz.")]
        public int? AwayScore { get; set; }

        [Range(0, 4,
            ErrorMessage = "Geçersiz maç durumu.")]
        public int Status { get; set; }

        [Required(ErrorMessage = "Stadyum bilgisi zorunludur.")]
        [StringLength(150)]
        public string Stadium { get; set; } = string.Empty;
    }
}