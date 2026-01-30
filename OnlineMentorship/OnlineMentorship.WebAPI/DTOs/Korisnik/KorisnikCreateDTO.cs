namespace OnlineMentorship.WebApi.DTOs.Korisnik
{
    public class KorisnikCreateDTO
    {
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? Uloga { get; set; }
    }
}
