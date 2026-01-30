// File: DAL/Models/OnlineMentorshipDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

public sealed class OnlineMentorshipDbContext : DbContext
{
    public OnlineMentorshipDbContext(DbContextOptions<OnlineMentorshipDbContext> options) : base(options) { }

    public DbSet<Korisnik> Korisnici => Set<Korisnik>();
    public DbSet<Konzultacija> Konzultacije => Set<Konzultacija>();
    public DbSet<Log> Logs => Set<Log>();
    public DbSet<Mentor> Mentori => Set<Mentor>();
    public DbSet<MentorPodrucje> MentorPodrucja => Set<MentorPodrucje>();
    public DbSet<OcjenaKonzultacije> OcjeneKonzultacije => Set<OcjenaKonzultacije>();
    public DbSet<Podrucje> Podrucja => Set<Podrucje>();
    public DbSet<VrstaDjelatnosti> VrsteDjelatnosti => Set<VrstaDjelatnosti>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Log>()
            .Property(e => e.Timestamp)
            .HasDefaultValueSql("(getdate())");

        modelBuilder.Entity<Mentor>()
            .HasOne(d => d.VrstaDjelatnosti)
            .WithMany(p => p.Mentori)
            .HasForeignKey(d => d.VrstaDjelatnostiId)
            .HasConstraintName("FK_Mentor_VrstaDjelatnosti");

        modelBuilder.Entity<Podrucje>()
            .HasOne(d => d.VrstaDjelatnosti)
            .WithMany(p => p.Podrucja)
            .HasForeignKey(d => d.VrstaDjelatnostiId)
            .HasConstraintName("FK_Podrucje_VrstaDjelatnosti");

        modelBuilder.Entity<MentorPodrucje>()
            .HasKey(x => new { x.MentorId, x.PodrucjeId });

        modelBuilder.Entity<MentorPodrucje>()
            .HasOne(d => d.Mentor)
            .WithMany(p => p.MentorPodrucja)
            .HasForeignKey(d => d.MentorId)
            .HasConstraintName("FK_MentorPodrucje_Mentor");

        modelBuilder.Entity<MentorPodrucje>()
            .HasOne(d => d.Podrucje)
            .WithMany(p => p.MentorPodrucja)
            .HasForeignKey(d => d.PodrucjeId)
            .HasConstraintName("FK_MentorPodrucje_Podrucje");

        modelBuilder.Entity<Konzultacija>()
            .HasOne(d => d.Korisnik)
            .WithMany(p => p.Konzultacije)
            .HasForeignKey(d => d.KorisnikId)
            .HasConstraintName("FK_Konzultacija_Korisnik");

        modelBuilder.Entity<Konzultacija>()
            .HasOne(d => d.Mentor)
            .WithMany(p => p.Konzultacije)
            .HasForeignKey(d => d.MentorId)
            .HasConstraintName("FK_Konzultacija_Mentor");

        modelBuilder.Entity<OcjenaKonzultacije>()
            .HasOne(d => d.Konzultacija)
            .WithMany(p => p.OcjeneKonzultacije)
            .HasForeignKey(d => d.KonzultacijaId)
            .HasConstraintName("FK_OcjenaKonzultacije_Konzultacija");
    }
}