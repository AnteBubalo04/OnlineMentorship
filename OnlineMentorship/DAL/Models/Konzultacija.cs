using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    [Table("Konzultacija")]
    public class Konzultacija
    {
        public int Id { get; set; }
        public DAL.Enums.Status Status { get; set; }
        public int KorisnikId { get; set; }
        public Korisnik? Korisnik { get; set; }

        public int MentorId { get; set; }
        public Mentor? Mentor { get; set; }
        public string? Opis { get; set; }
        public int TrajanjeMin { get; set; } = 90;

        public string? Napomena { get; set; }

        public DateTime DatumVrijeme { get; set; }
        public string? UrlSesije { get; set; }
       

        public OcjenaKonzultacije? Ocjena { get; set; }
    }

}
