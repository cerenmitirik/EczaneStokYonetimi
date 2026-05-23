using Eczane.Mobile.Models; // Hataları çözen sihirli satır

namespace Eczane.Mobile.Services.Interfaces;

public interface IAuthService
{
    Task<bool> GirisYapAsync(string kadi, string sifre);
    Task<bool> KayitOlAsync(Kullanici yeni);
    Task<bool> SifreDegistirAsync(string kadi, string yeniSifre);
    void Logout();
}