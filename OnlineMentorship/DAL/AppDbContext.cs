using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Korisnik> Korisnici { get; set; }
        public DbSet<Mentor> Mentori { get; set; }
        public DbSet<Konzultacija> Konzultacije { get; set; }
        public DbSet<OcjenaKonzultacije> OcjeneKonzultacija { get; set; }
        public DbSet<MentorPodrucje> MentorPodrucje { get; set; }
        public DbSet<Podrucje> Podrucja { get; set; }
        public DbSet<VrstaDjelatnosti> VrsteDjelatnosti { get; set; }
        public DbSet<Log> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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
        }
    }
}
