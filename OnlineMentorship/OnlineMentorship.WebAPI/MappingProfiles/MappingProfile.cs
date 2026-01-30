// File: WebApi/MappingProfiles/MappingProfile.cs
using AutoMapper;
using DAL.Models;
using OnlineMentorship.WebApi.DTOs.Konzultacija;
using OnlineMentorship.WebApi.DTOs.Korisnik;
using OnlineMentorship.WebApi.DTOs.Logs;
using OnlineMentorship.WebApi.DTOs.Mentor;
using OnlineMentorship.WebApi.DTOs.MentorPodrucje;
using OnlineMentorship.WebApi.DTOs.Podrucje;
using OnlineMentorship.WebApi.DTOs.VrstaDjelatnosti;
using WebApi.DTOs.Konzultacija;
using WebApi.DTOs.Korisnik;
using WebApi.DTOs.Logs;
using WebApi.DTOs.Mentor;
using WebApi.DTOs.MentorPodrucje;
using WebApi.DTOs.Podrucje;
using WebApi.DTOs.VrstaDjelatnosti;

namespace WebApi.MappingProfiles;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Log, LogResponseDTO>();

        CreateMap<VrstaDjelatnosti, VrstaDjelatnostiResponseDTO>();
        CreateMap<VrstaDjelatnostiCreateDTO, VrstaDjelatnosti>();
        CreateMap<VrstaDjelatnostiUpdateDTO, VrstaDjelatnosti>();

        CreateMap<Podrucje, PodrucjeResponseDTO>()
            .ForMember(d => d.VrstaDjelatnosti,
                o => o.MapFrom(s => s.VrstaDjelatnosti != null ? s.VrstaDjelatnosti.Naziv : string.Empty));
        CreateMap<PodrucjeCreateDTO, Podrucje>();
        CreateMap<PodrucjeUpdateDTO, Podrucje>();

        CreateMap<MentorPodrucje, MentorPodrucjeResponseDTO>()
            .ForMember(d => d.MentorImePrezime,
                o => o.MapFrom(s => s.Mentor != null ? $"{s.Mentor.Ime} {s.Mentor.Prezime}" : string.Empty))
            .ForMember(d => d.PodrucjeNaziv,
                o => o.MapFrom(s => s.Podrucje != null ? s.Podrucje.Naziv : string.Empty));
        CreateMap<MentorPodrucjeCreateDTO, MentorPodrucje>();

        CreateMap<Mentor, MentorResponseDTO>()
            .ForMember(d => d.VrstaDjelatnosti,
                o => o.MapFrom(s => s.VrstaDjelatnosti != null ? s.VrstaDjelatnosti.Naziv : string.Empty))
            .ForMember(d => d.Podrucja,
                o => o.MapFrom(s =>
                    s.MentorPodrucja != null
                        ? s.MentorPodrucja.Where(mp => mp.Podrucje != null).Select(mp => mp.Podrucje!.Naziv).ToList()
                        : new List<string>()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email));

        CreateMap<MentorCreateDTO, Mentor>();
        CreateMap<MentorUpdateDTO, Mentor>();

        CreateMap<Korisnik, KorisnikResponseDTO>();
        CreateMap<KorisnikCreateDTO, Korisnik>();
        CreateMap<KorisnikUpdateDTO, Korisnik>();

        CreateMap<OcjenaKonzultacije, OcjenaResponseDTO>();

        CreateMap<Konzultacija, KonzultacijaResponseDTO>()
            .ForMember(d => d.MentorImePrezime,
                o => o.MapFrom(s => s.Mentor != null ? $"{s.Mentor.Ime} {s.Mentor.Prezime}" : string.Empty))
            .ForMember(d => d.MentorEmail,
                o => o.MapFrom(s => s.Mentor != null ? s.Mentor.Email : null))
            .ForMember(d => d.KorisnikImePrezime,
                o => o.MapFrom(s => s.Korisnik != null ? $"{s.Korisnik.Ime} {s.Korisnik.Prezime}" : string.Empty))
            .ForMember(d => d.KorisnikEmail,
                o => o.MapFrom(s => s.Korisnik != null ? s.Korisnik.Email : null))
            .ForMember(d => d.Status,
                o => o.MapFrom(s => s.Status.ToString()));
    }
}