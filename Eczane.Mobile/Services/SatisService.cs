using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http.Json; // PostAsJsonAsync için gerekli

namespace Eczane.Mobile.Services;

public class SatisService : ISatisService
{
    private readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    private readonly string _baseUrl = "https://localhost:7006/api/satislar";

    private void SetAuthHeader()
    {
        if (!string.IsNullOrEmpty(AuthService.Token))
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AuthService.Token);
    }

    public async Task<bool> SatisYapAsync(int ilacId, int adet)
    {
        // Gamze'nin Validasyon Görevi (İster 23)
        if (adet <= 0) return false;

        SetAuthHeader();
        var satis = new { IlacId = ilacId, Adet = adet };
        var response = await _httpClient.PostAsJsonAsync(_baseUrl, satis);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<Satis>> GetSatisGecmisiAsync()
    {
        SetAuthHeader();
        var response = await _httpClient.GetStringAsync($"{_baseUrl}/gecmis");

        // API'den gelen veriyi modele çeviriyoruz
        return JsonConvert.DeserializeObject<List<Satis>>(response) ?? new();
    }
}