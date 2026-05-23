namespace Eczane.Mobile.Models;

public class Satis : BaseEntity
{
    public int IlacId { get; set; }
    public Ilac? Ilac { get; set; }
    public int Adet { get; set; }
    public decimal ToplamFiyat { get; set; }
    public DateTime SatisTarihi { get; set; } = DateTime.Now;
    public string? EczaneAdi { get; set; }

}