using Eczane.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Eczane.API.Data;

/// <summary>
/// Bu sınıf veritabanı ile C# kodun arasındaki ana bağlantıdır (İster 4).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Veritabanı Tablolarımız
    public DbSet<Ilac> Ilaclar { get; set; }
    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Tedarikci> Tedarikciler { get; set; }
    public DbSet<Satis> Satislar { get; set; } // Yeni eklenen satış tablosu

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- İLAÇ TABLOSU YAPILANDIRMASI ---
        // İster 23: Veri Doğrulama
        modelBuilder.Entity<Ilac>().Property(x => x.Ad)
            .IsRequired()
            .HasMaxLength(100);

        // Fiyat alanı için para birimi hassasiyeti (Warning'leri engeller)
        modelBuilder.Entity<Ilac>().Property(x => x.Fiyat)
            .HasPrecision(18, 2);


        // --- SATIŞ TABLOSU YAPILANDIRMASI ---
        // ToplamFiyat alanı için hassasiyet ayarı (Az önceki uyarıyı çözen kısım)
        modelBuilder.Entity<Satis>().Property(x => x.ToplamFiyat)
            .HasPrecision(18, 2);

        // İlaç ve Satış arasındaki ilişkiyi netleştiriyoruz (Opsiyonel ama sağlam olur)
        modelBuilder.Entity<Satis>()
            .HasOne(s => s.Ilac)
            .WithMany()
            .HasForeignKey(s => s.IlacId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}