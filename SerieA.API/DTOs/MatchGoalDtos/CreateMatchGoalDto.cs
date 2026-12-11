using System.ComponentModel.DataAnnotations;

namespace SerieA.API.DTOs.MatchGoalDtos
{
    public class CreateMatchGoalDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Maç seçilmelidir.")]
        public int MatchId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Takım seçilmelidir.")]
        public int TeamId { get; set; }

        [Required(ErrorMessage = "Oyuncu adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Oyuncu adı 100 karakteri geçemez.")]
        public string PlayerName { get; set; } = string.Empty;

        [Range(1, 120, ErrorMessage = "Gol dakikası 1 ile 120 arasında olmalıdır.")]
        public int Minute { get; set; }
    }
}