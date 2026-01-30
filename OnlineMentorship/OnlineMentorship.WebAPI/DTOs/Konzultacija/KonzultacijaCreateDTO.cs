using System;
using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Konzultacije
{
    public class KonzultacijaCreateDto
    {
        [Required]
        public int KorisnikId { get; set; }

        [Required]
        public int MentorId { get; set; }

        [Required]
        public DateTime DatumVrijeme { get; set; }
    }
}