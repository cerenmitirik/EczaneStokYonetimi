namespace Eczane.API.Models;

public class Tedarikci : BaseEntity
{
    public string FirmaAdi { get; set; } = string.Empty;
    public string YetkiliKisi { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;

    // İlişki: Bir tedarikçinin birçok ilacı olabilir
    public List<Ilac> Ilaclar { get; set; } = new();
}