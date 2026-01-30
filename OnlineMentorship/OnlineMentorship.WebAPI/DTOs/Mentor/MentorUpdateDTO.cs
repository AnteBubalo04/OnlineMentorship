namespace OnlineMentorship.WebApi.DTOs.Mentor
{
    public class MentorUpdateDTO
    {
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Opis { get; set; }
        public int VrstaDjelatnostiId { get; set; }
        public List<int>? PodrucjeIds { get; set; }
    }
}
