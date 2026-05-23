using Eczane.Mobile.Models;

namespace Eczane.Mobile.Services.Interfaces;

public interface ISatisService
{
    Task<bool> SatisYapAsync(int ilacId, int adet);
    Task<List<Satis>> GetSatisGecmisiAsync();
}