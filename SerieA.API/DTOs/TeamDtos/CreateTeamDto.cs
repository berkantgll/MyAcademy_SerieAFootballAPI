using System.ComponentModel.DataAnnotations;

namespace SerieA.API.DTOs.TeamDtos
{
    public class CreateTeamDto
    {
        [Required(ErrorMessage = "Takım adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Takım adı 100 karakteri geçemez.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Logo adresi zorunludur.")]
        [StringLength(500, ErrorMessage = "Logo adresi 500 karakteri geçemez.")]
        public string LogoUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Şehir adı 100 karakteri geçemez.")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Stadyum adı zorunludur.")]
        [StringLength(150, ErrorMessage = "Stadyum adı 150 karakteri geçemez.")]
        public string Stadium { get; set; } = string.Empty;
    }
}