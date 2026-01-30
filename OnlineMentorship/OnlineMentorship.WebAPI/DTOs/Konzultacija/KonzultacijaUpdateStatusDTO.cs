using System.ComponentModel.DataAnnotations;
using DAL.Enums;

namespace WebApi.DTOs.Konzultacije
{
    public class KonzultacijaStatusDto
    {
        [Required]
        public Status Status { get; set; }
    }
}