using System.ComponentModel.DataAnnotations;

namespace SerieA.WebUI.ViewModels.Admin
{
    public class TeamFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Takım adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Logo adresi zorunludur.")]
        [StringLength(500)]
        public string LogoUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir bilgisi zorunludur.")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Stadyum bilgisi zorunludur.")]
        [StringLength(150)]
        public string Stadium { get; set; } = string.Empty;
    }
}