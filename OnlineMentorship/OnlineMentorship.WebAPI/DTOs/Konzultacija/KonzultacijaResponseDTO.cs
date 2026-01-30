namespace OnlineMentorship.WebApi.DTOs.Konzultacija
{
    public class KonzultacijaResponseDTO
    {
        public int Id { get; set; }

        public int MentorId { get; set; }
        public string MentorImePrezime { get; set; } = string.Empty;
        public string MentorEmail { get; set; } = string.Empty;

        public int KorisnikId { get; set; }
        public string KorisnikImePrezime { get; set; } = string.Empty;
        public string KorisnikEmail { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
        public string? Opis { get; set; }
        public string? Napomena { get; set; }

        public int TrajanjeMin { get; set; }
        public DateTime DatumVrijeme { get; set; }
        public string? UrlSesije { get; set; }

        public OcjenaResponseDTO? Ocjena { get; set; }
    }

    public class OcjenaResponseDTO
    {
        public int Id { get; set; }
        public int Ocjena { get; set; }
        public string? Komentar { get; set; }
    }
}
