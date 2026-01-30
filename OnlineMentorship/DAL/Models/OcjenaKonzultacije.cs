using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class OcjenaKonzultacije
    {
        public int Id { get; set; }

        public int KonzultacijaId { get; set; }
        public Konzultacija? Konzultacija { get; set; }

        public int Ocjena { get; set; }
        public string Komentar { get; set; }
    }

}
