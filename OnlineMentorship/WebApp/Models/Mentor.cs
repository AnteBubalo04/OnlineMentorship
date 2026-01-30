using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class Mentor
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Ime { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Prezime { get; set; } = string.Empty;

        [EmailAddress, StringLength(200)]
        public string? Email { get; set; }

        public string? Opis { get; set; }

        [Required(ErrorMessage = "Vrsta djelatnosti je obavezna.")]
        [Display(Name = "Vrsta djelatnosti")]
        public int VrstaDjelatnostiId { get; set; }

        [ValidateNever]
        public VrstaDjelatnosti VrstaDjelatnosti { get; set; } = null!;

        public ICollection<MentorPodrucje> MentorPodrucja { get; set; } = new List<MentorPodrucje>();
    }
}
