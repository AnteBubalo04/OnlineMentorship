using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class VrstaDjelatnosti
    {
        public int Id { get; set; }
        public string Naziv { get; set; }

        public ICollection<Mentor>? Mentori { get; set; }
    }

}
