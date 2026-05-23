namespace Eczane.Mobile.Models;

public class Kullanici : BaseEntity
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public string Sifre { get; set; } = string.Empty;
    public string Rol { get; set; } = "Admin";
    public bool OnayliMi { get; set; } = false;

    public string? EczaneAdi { get; set; }
}