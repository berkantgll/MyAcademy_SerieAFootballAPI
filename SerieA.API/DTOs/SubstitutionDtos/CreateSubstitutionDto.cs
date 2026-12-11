using System.ComponentModel.DataAnnotations;

namespace SerieA.API.DTOs.SubstitutionDtos
{
    public class CreateSubstitutionDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Maç seçilmelidir.")]
        public int MatchId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Takım seçilmelidir.")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Giren oyuncunun adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Oyuncu adı 100 karakteri geçemez.")]
        public string PlayerIn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Çıkan oyuncunun adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Oyuncu adı 100 karakteri geçemez.")]
        public string PlayerOut { get; set; } = string.Empty;

        [Range(1, 120, ErrorMessage = "Değişiklik dakikası 1 ile 120 arasında olmalıdır.")]
        public int Minute { get; set; }
    }
}