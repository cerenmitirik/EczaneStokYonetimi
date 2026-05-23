using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace Eczane.Mobile.Services;

public class AdminService : IAdminService
{
    private readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    private readonly string _baseUrl = "https://localhost:7006/api/kullanicilar/";

    private void SetAuthHeader()
    {
        if (!string.IsNullOrEmpty(AuthService.Token))
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AuthService.Token);
    }

    public async Task<List<Kullanici>> GetOnayBekleyenlerAsync()
    {
        SetAuthHeader();
        var response = await _httpClient.GetStringAsync($"{_baseUrl}onay-listesi");
        return JsonConvert.DeserializeObject<List<Kullanici>>(response) ?? new();
    }

    public async Task<bool> KullaniciOnaylaAsync(int id)
    {
        SetAuthHeader();
        var response = await _httpClient.PutAsync($"{_baseUrl}onayla/{id}", null);
        return response.IsSuccessStatusCode;
    }
}