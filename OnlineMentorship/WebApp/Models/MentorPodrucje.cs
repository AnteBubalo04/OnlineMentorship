using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class MentorPodrucje
    {
        [Display(Name = "Mentor")]
        public int MentorId { get; set; }
        public Mentor? Mentor { get; set; }

        [Display(Name = "Područje")]
        public int PodrucjeId { get; set; }
        public Podrucje? Podrucje { get; set; }
    }
}
