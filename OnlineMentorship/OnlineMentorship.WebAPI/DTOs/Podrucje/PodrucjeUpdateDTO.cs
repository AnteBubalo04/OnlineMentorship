namespace OnlineMentorship.WebApi.DTOs.Podrucje
{
    public class PodrucjeUpdateDTO
    {
        public string Naziv { get; set; } = string.Empty;
        public string? Opis { get; set; }
        public int VrstaDjelatnostiId { get; set; }
    }
}
