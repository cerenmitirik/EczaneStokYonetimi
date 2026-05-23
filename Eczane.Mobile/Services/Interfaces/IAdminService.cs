using Eczane.Mobile.Models;

namespace Eczane.Mobile.Services.Interfaces;

public interface IAdminService
{
    Task<List<Kullanici>> GetOnayBekleyenlerAsync();
    Task<bool> KullaniciOnaylaAsync(int id);
}