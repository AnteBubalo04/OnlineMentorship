using System.ComponentModel.DataAnnotations;

namespace OnlineMentorship.WebApi.DTOs.MentorPodrucje
{
    public class MentorPodrucjeCreateDTO
    {
        [Required]
        public int MentorId { get; set; }

        [Required]
        public int PodrucjeId { get; set; }
    }
}
