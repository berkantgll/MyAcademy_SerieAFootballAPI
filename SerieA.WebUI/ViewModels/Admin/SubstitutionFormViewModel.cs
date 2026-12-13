using System.ComponentModel.DataAnnotations;

namespace SerieA.WebUI.ViewModels.Admin
{
    public class SubstitutionFormViewModel
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Maç seçilmelidir.")]
        public int MatchId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Takım seçilmelidir.")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Giren oyuncu adı zorunludur.")]
        [StringLength(100)]
        public string PlayerIn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Çıkan oyuncu adı zorunludur.")]
        [StringLength(100)]
        public string PlayerOut { get; set; } = string.Empty;

        [Range(1, 120,
            ErrorMessage = "Dakika 1 ile 120 arasında olmalıdır.")]
        public int Minute { get; set; }
    }
}