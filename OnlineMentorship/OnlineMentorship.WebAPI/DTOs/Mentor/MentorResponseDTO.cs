// File: WebApi/DTOs/Mentor/MentorResponseDTO.cs
namespace WebApi.DTOs.Mentor;

public sealed class MentorResponseDTO
{
    public int Id { get; set; }
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Opis { get; set; }
    public int VrstaDjelatnostiId { get; set; }
    public string VrstaDjelatnosti { get; set; } = string.Empty;
    public List<string> Podrucja { get; set; } = new();
}