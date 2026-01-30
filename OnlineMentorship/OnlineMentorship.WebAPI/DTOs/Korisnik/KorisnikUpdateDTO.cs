namespace OnlineMentorship.WebApi.DTOs.Korisnik
{
    public class KorisnikUpdateDTO
    {
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Uloga { get; set; }
    }
}
