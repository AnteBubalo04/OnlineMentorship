using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace DAL.Models
{
    public class OnlineMentorshipContext : DbContext
    {
        public OnlineMentorshipContext(DbContextOptions<OnlineMentorshipContext> options) : base(options) { }

        public DbSet<Korisnik> Korisnici { get; set; }
        public DbSet<Mentor> Mentori { get; set; }
        public DbSet<VrstaDjelatnosti> VrsteDjelatnosti { get; set; }
        public DbSet<Podrucje> Podrucja { get; set; }
        public DbSet<Konzultacija> Konzultacije { get; set; }
        public DbSet<OcjenaKonzultacije> OcjeneKonzultacija { get; set; }
        public DbSet<MentorPodrucje> MentorPodrucja { get; set; }
        public DbSet<Log> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mentor>().ToTable("Mentor");
            modelBuilder.Entity<Korisnik>().ToTable("Korisnik");
            modelBuilder.Entity<Konzultacija>().ToTable("Konzultacija");
            modelBuilder.Entity<VrstaDjelatnosti>().ToTable("VrstaDjelatnosti");
            modelBuilder.Entity<Podrucje>().ToTable("Podrucje");
            modelBuilder.Entity<MentorPodrucje>().ToTable("MentorPodrucje");
            modelBuilder.Entity<OcjenaKonzultacije>().ToTable("OcjenaKonzultacije");

         
            modelBuilder.Entity<MentorPodrucje>()
                .HasKey(mp => new { mp.MentorId, mp.PodrucjeId });

            modelBuilder.Entity<MentorPodrucje>()
                .HasOne(mp => mp.Mentor)
                .WithMany(m => m.MentorPodrucja)
                .HasForeignKey(mp => mp.MentorId);

            modelBuilder.Entity<MentorPodrucje>()
                .HasOne(mp => mp.Podrucje)
                .WithMany(p => p.MentorPodrucja)
                .HasForeignKey(mp => mp.PodrucjeId);

            modelBuilder.Entity<Konzultacija>()
                .HasOne(k => k.Ocjena)
                .WithOne(o => o.Konzultacija)
                .HasForeignKey<OcjenaKonzultacije>(o => o.KonzultacijaId);
        }

    }
}
