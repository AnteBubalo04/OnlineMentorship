namespace OnlineMentorship.WebApi.DTOs.Podrucje
{
    public class PodrucjeCreateDTO
    {
        public string Naziv { get; set; } = string.Empty;
        public string? Opis { get; set; }
        public int VrstaDjelatnostiId { get; set; }
    }
}
