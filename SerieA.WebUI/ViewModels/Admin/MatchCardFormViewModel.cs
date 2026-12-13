using System.ComponentModel.DataAnnotations;

namespace SerieA.WebUI.ViewModels.Admin
{
    public class MatchCardFormViewModel
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Maç seçilmelidir.")]
        public int MatchId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Takım seçilmelidir.")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Oyuncu adı zorunludur.")]
        [StringLength(100)]
        public string PlayerName { get; set; } = string.Empty;

        [Range(1, 120,
            ErrorMessage = "Dakika 1 ile 120 arasında olmalıdır.")]
        public int Minute { get; set; }

        [Required(ErrorMessage = "Kart türü seçilmelidir.")]
        [Range(0, 1,
            ErrorMessage = "Geçersiz kart türü.")]
        public int? CardType { get; set; }
    }
}