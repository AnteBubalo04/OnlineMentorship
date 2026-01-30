using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Mentor> Mentori => Set<Mentor>();
        public DbSet<Podrucje> Podrucja => Set<Podrucje>();
        public DbSet<MentorPodrucje> MentorPodrucja => Set<MentorPodrucje>();
        public DbSet<VrstaDjelatnosti> VrsteDjelatnosti => Set<VrstaDjelatnosti>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // MENTOR
            modelBuilder.Entity<Mentor>(e =>
            {
                e.ToTable("Mentor");
                e.HasKey(x => x.Id);
                e.Property(x => x.Ime).IsRequired().HasMaxLength(100);
                e.Property(x => x.Prezime).IsRequired().HasMaxLength(100);
                e.Property(x => x.Email).HasMaxLength(200);
                e.Property(x => x.Opis);
                e.HasOne(m => m.VrstaDjelatnosti)
                    .WithMany(v => v.Mentori)
                    .HasForeignKey(m => m.VrstaDjelatnostiId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // PODRUCJE
            modelBuilder.Entity<Podrucje>(e =>
            {
                e.ToTable("Podrucje");
                e.HasKey(x => x.Id);
                e.Property(x => x.Naziv).IsRequired().HasMaxLength(150);
                e.Property(x => x.Opis);
                e.HasOne(p => p.VrstaDjelatnosti)
                    .WithMany(v => v.Podrucja)
                    .HasForeignKey(p => p.VrstaDjelatnostiId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // MENTOR-PODRUCJE (M:N)
            modelBuilder.Entity<MentorPodrucje>(e =>
            {
                e.ToTable("MentorPodrucje");
                e.HasKey(x => new { x.MentorId, x.PodrucjeId });

                e.HasOne(mp => mp.Mentor)
                    .WithMany(m => m.MentorPodrucja)
                    .HasForeignKey(mp => mp.MentorId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(mp => mp.Podrucje)
                    .WithMany(p => p.MentorPodrucja)
                    .HasForeignKey(mp => mp.PodrucjeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // VRSTA DJELATNOSTI
            modelBuilder.Entity<VrstaDjelatnosti>(e =>
            {
                e.ToTable("VrstaDjelatnosti");
                e.HasKey(x => x.Id);
                e.Property(x => x.Naziv).IsRequired().HasMaxLength(150);
            });
        }
    }
}
