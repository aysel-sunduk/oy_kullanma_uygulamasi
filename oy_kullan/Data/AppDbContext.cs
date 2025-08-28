
using oy_kullan.Models;
using Microsoft.EntityFrameworkCore;

namespace oy_kullan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
     : base(options)
        {
        }
        public DbSet<Kullanicilar> Kullanicilar { get; set; } = null!;
        public DbSet<Roller> Roller { get; set; } = null!;
        public DbSet<Adaylar> Adaylar { get; set; } = null!;
        public DbSet<Oylar> Oylar { get; set; } = null!;

     

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Kullanıcılar
            modelBuilder.Entity<Kullanicilar>(entity =>
            {
                entity.ToTable("Kullanicilar");
                entity.HasKey(k => k.KullaniciId);
                entity.Property(k => k.Eposta).IsRequired();
                entity.HasIndex(k => k.Eposta).IsUnique();

                entity.HasOne(k => k.Rol)
                      .WithMany(r => r.Kullanicilar)
                      .HasForeignKey(k => k.RolId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(k => k.AdayProfili)
                      .WithOne(a => a.Kullanici)
                      .HasForeignKey<Adaylar>(a => a.KullaniciId);

                entity.HasOne(k => k.Oy)
                      .WithOne(o => o.OyKullanan)
                      .HasForeignKey<Oylar>(o => o.OyKullananId);
            });

            // Roller
            modelBuilder.Entity<Roller>(entity =>
            {
                entity.ToTable("Roller");
                entity.HasKey(r => r.RolId);
                entity.Property(r => r.RolAdi).IsRequired();
                entity.HasIndex(r => r.RolAdi).IsUnique();

                entity.HasData(
                    new Roller { RolId = 1, RolAdi = "ogrenci" },
                    new Roller { RolId = 2, RolAdi = "aday" },
                    new Roller { RolId = 3, RolAdi = "admin" }
                );
            });

            // Adaylar
            modelBuilder.Entity<Adaylar>(entity =>
            {
                entity.ToTable("Adaylar");
                entity.HasKey(a => a.AdayId);

                entity.HasOne(a => a.Kullanici)
                      .WithOne(k => k.AdayProfili)
                      .HasForeignKey<Adaylar>(a => a.KullaniciId);

                entity.HasMany(a => a.Oylar)
                      .WithOne(o => o.Adaylar)
                      .HasForeignKey(o => o.AdayId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Oylar
            modelBuilder.Entity<Oylar>(entity =>
            {
                entity.ToTable("Oylar");
                entity.HasKey(o => o.OyId);
                entity.HasIndex(o => o.OyKullananId).IsUnique();
            });
        }
    }
}
