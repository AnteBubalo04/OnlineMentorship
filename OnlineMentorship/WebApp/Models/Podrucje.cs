using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class Podrucje
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Područje")]
        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        [Required]
        [Display(Name = "Vrsta djelatnosti")]
        public int VrstaDjelatnostiId { get; set; }

        [ValidateNever]
        public VrstaDjelatnosti VrstaDjelatnosti { get; set; } = null!;

        public ICollection<MentorPodrucje> MentorPodrucja { get; set; } = new List<MentorPodrucje>();
    }
}
