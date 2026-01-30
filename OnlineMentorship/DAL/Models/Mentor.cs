using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL.Models
{
    [Table("Mentor")]
    public class Mentor
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string? Email { get; set; }
        public string? Opis { get; set; }

        public int? VrstaDjelatnostiId { get; set; }
        public virtual VrstaDjelatnosti? VrstaDjelatnosti { get; set; }
        [NotMapped]
        public List<Podrucje> Podrucja { get; set; } = new();

        public virtual ICollection<MentorPodrucje>? MentorPodrucja { get; set; }
        public ICollection<Konzultacija>? Konzultacije { get; set; }
    }

}
