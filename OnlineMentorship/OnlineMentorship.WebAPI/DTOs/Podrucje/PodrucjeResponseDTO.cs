namespace OnlineMentorship.WebApi.DTOs.Podrucje
{
    public class PodrucjeResponseDTO
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string? Opis { get; set; }
        public int VrstaDjelatnostiId { get; set; }
        public string VrstaDjelatnosti { get; set; } = string.Empty;
    }
}
