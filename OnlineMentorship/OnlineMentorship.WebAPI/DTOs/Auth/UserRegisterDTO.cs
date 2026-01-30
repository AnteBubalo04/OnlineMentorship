// DTOs/Auth/UserRegisterDto.cs
namespace OnlineMentorship.WebApi.DTOs.Auth
{
    public class UserRegisterDto
    {
        public string? Ime { get; set; }
        public string? Prezime { get; set; }
        public string? Email { get; set; }
        public string? Lozinka { get; set; }
    }
}
