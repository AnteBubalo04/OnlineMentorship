using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    [Table("Podrucje")]
    public class Podrucje
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public string? Opis { get; set; }

        public int VrstaDjelatnostiId { get; set; }
        public virtual VrstaDjelatnosti? VrstaDjelatnosti { get; set; }
        public virtual ICollection<MentorPodrucje>? MentorPodrucja { get; set; }
    }

}
