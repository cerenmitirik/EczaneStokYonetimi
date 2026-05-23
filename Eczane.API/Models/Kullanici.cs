namespace Eczane.API.Models;

public class Kullanici : BaseEntity
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;

    // Rolleri ayırıyoruz: "SuperAdmin" veya "Admin"
    public string Rol { get; set; } = "Admin";

    // Süper adminin diğer adminleri onaylaması için (İsterlere ek vizyon)
    public bool OnayliMi { get; set; } = false;

    public string? EczaneAdi { get; set; } // Veri tabanında bu alanı tutacağız
}