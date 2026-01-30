using System;
using System.ComponentModel.DataAnnotations;
using DAL.Enums;

namespace WebApi.DTOs.Konzultacije
{
    public class KonzultacijaUpdateDto
    {
        [Required]
        public DateTime DatumVrijeme { get; set; }

        [Required]
        public Status Status { get; set; }
    }
}