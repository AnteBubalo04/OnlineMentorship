namespace OnlineMentorship.WebAPI.DTOs.Konzultacija
{
    public class CreateKonzultacijaDto
    {
        public int MentorId { get; set; }
        public DateTime DatumVrijeme { get; set; }
        public string Opis { get; set; } = "";
        public string? Napomena { get; set; }

        public int TrajanjeMin { get; set; } = 90; // 30/60/90
    }
}
