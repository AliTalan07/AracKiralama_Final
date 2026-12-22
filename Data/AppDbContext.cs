using AracKiralama.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Data;

/// <summary>
/// FİNAL: DbContext artık IdentityDbContext'ten türüyor.
/// Böylece Identity'nin kullanıcı, rol, kullanıcı-rol tabloları da bu veritabanında oluşuyor.
/// </summary>
public class AppDbContext : IdentityDbContext<Kullanici, Rol, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Sube> Subeler => Set<Sube>();
    public DbSet<Arac> Araclar => Set<Arac>();
    public DbSet<Kiralama> Kiralamalar => Set<Kiralama>();
    // Kullanicilar ve Roller DbSet'leri IdentityDbContext'ten geliyor (Users, Roles)

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity tablolarının yapılandırması için önce base çağrılmalı
        base.OnModelCreating(modelBuilder);

        // ---------- Identity tablolarına Türkçe isim ----------
        modelBuilder.Entity<Kullanici>(e =>
        {
            e.ToTable("Kullanicilar");
            e.Property(x => x.AdSoyad).HasMaxLength(100).IsRequired();
        });
        modelBuilder.Entity<Rol>(e =>
        {
            e.ToTable("Roller");
            e.Property(x => x.Aciklama).HasMaxLength(250);
        });
        modelBuilder.Entity<IdentityUserRole<int>>().ToTable("KullaniciRolleri");
        modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("KullaniciClaimleri");
        modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("KullaniciGirisleri");
        modelBuilder.Entity<IdentityUserToken<int>>().ToTable("KullaniciTokenlari");
        modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("RolClaimleri");

        // ---------- Uygulama tabloları ----------
        modelBuilder.Entity<Kategori>(e =>
        {
            e.ToTable("Kategoriler");
            e.HasIndex(x => x.Ad).IsUnique();
        });

        modelBuilder.Entity<Sube>(e =>
        {
            e.ToTable("Subeler");
        });

        modelBuilder.Entity<Arac>(e =>
        {
            e.ToTable("Araclar");
            e.HasIndex(x => x.Plaka).IsUnique();
            e.Property(x => x.GunlukFiyat).HasPrecision(18, 2);

            // Aracı olan kategori / şube silinemesin
            e.HasOne(x => x.Kategori)
             .WithMany(k => k.Araclar)
             .HasForeignKey(x => x.KategoriId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Sube)
             .WithMany(s => s.Araclar)
             .HasForeignKey(x => x.SubeId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Kiralama>(e =>
        {
            e.ToTable("Kiralamalar");
            e.Property(x => x.ToplamTutar).HasPrecision(18, 2);

            e.HasOne(x => x.Arac)
             .WithMany(a => a.Kiralamalar)
             .HasForeignKey(x => x.AracId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Kullanici)
             .WithMany(k => k.Kiralamalar)
             .HasForeignKey(x => x.KullaniciId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
