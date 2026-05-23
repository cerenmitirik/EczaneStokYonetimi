using Eczane.Mobile.Models;
using Eczane.Mobile.Services.Interfaces;
using Newtonsoft.Json;
using System.Text;
using System.Net.Http.Headers;

namespace Eczane.Mobile.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    private readonly string _baseUrl = "https://localhost:7006/api/kullanicilar/";

    public static string? Token { get; set; }
    public static string? Rol { get; set; }
    public static string? GirisYapanKullanici { get; set; }

    // YENİ: Eczane adını tüm sayfalardan erişilebilir kılmak için statik tanımladık
    public static string? EczaneAdi { get; set; }

    public async Task<bool> GirisYapAsync(string kadi, string sifre)
    {
        var response = await _httpClient.PostAsync($"{_baseUrl}giris?kadi={kadi}&sifre={sifre}", null);

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<dynamic>(content);

            Token = result?.token;
            Rol = result?.rol;
            GirisYapanKullanici = kadi;

            // API'den dönen EczaneAdi bilgisini buraya kaydediyoruz
            EczaneAdi = result?.eczaneAdi;

            return true;
        }
        return false;
    }

    public async Task<bool> KayitOlAsync(Kullanici yeni)
    {
        var json = JsonConvert.SerializeObject(yeni);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{_baseUrl}kayit", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SifreDegistirAsync(string kadi, string yeniSifre)
    {
        if (string.IsNullOrEmpty(Token)) return false;

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        var response = await _httpClient.PutAsync($"{_baseUrl}sifre-degistir?kadi={kadi}&yeniSifre={yeniSifre}", null);
        return response.IsSuccessStatusCode;
    }

    public void Logout()
    {
        Token = null;
        Rol = null;
        GirisYapanKullanici = null;
        EczaneAdi = null; // Çıkış yapınca eczane adını da sıfırlıyoruz
    }
}