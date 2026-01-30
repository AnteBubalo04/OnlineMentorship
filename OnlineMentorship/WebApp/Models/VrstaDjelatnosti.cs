using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class VrstaDjelatnosti
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Naziv { get; set; } = string.Empty;

       

        [ValidateNever]
        public ICollection<Podrucje> Podrucja { get; set; } = new List<Podrucje>();

        [ValidateNever]
        public ICollection<Mentor> Mentori { get; set; } = new List<Mentor>();
    }
}
