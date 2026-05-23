namespace Eczane.Mobile.Models;

public class Ilac : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string Barkod { get; set; } = string.Empty;
    public string Kategori { get; set; } = "Genel"; // Yeni eklendi
    public int StokAdedi { get; set; }
    public decimal Fiyat { get; set; }
    public DateTime SonKullanmaTarihi { get; set; } = DateTime.Now;
    public bool ReceteliMi { get; set; }
    public int TedarikciId { get; set; }
    public Tedarikci? Tedarikci { get; set; }
    public string? EczaneAdi { get; set; }
}