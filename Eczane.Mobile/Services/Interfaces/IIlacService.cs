using Eczane.Mobile.Models;

namespace Eczane.Mobile.Services.Interfaces;

public interface IIlacService
{
    Task<List<Ilac>> GetIlaclarAsync();
    Task<bool> IlacEkleAsync(Ilac yeni);
    Task<bool> IlacSilAsync(int id);
    Task<bool> IlacGuncelleAsync(int id, Ilac guncel); // Güncelleme için
    Task<List<Ilac>> GetKritikStokAsync(); // LINQ İsteri
    Task<List<Ilac>> GetYakinTarihliAsync();
}