namespace OnlineMentorship.WebApi.DTOs.Konzultacija
{
    public class CreateOcjenaDto
    {
        public int Ocjena { get; set; } // 1-5
        public string? Komentar { get; set; }
    }
}
