using Eczane.Mobile.Models;

namespace Eczane.Mobile.Services.Interfaces;

public interface ITedarikciService
{
    Task<List<Tedarikci>> GetTedarikcilerAsync();
    Task<bool> TedarikciEkleAsync(Tedarikci yeni);
}