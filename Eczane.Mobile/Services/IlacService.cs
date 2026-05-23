using Eczane.Mobile.Models;
using Eczane.Mobile.Services.Interfaces;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace Eczane.Mobile.Services;

public class IlacService : IIlacService
{
    private readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    private readonly string _baseUrl = "https://localhost:7006/api/ilaclar";

    private void SetAuthHeader()
    {
        if (!string.IsNullOrEmpty(AuthService.Token))
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AuthService.Token);
    }

    public async Task<List<Ilac>> GetIlaclarAsync()
    {
        SetAuthHeader();
        var response = await _httpClient.GetStringAsync(_baseUrl);
        return JsonConvert.DeserializeObject<List<Ilac>>(response) ?? new();
    }

    public async Task<bool> IlacEkleAsync(Ilac yeni)
    {
        // Validasyon (İster 23)
        if (string.IsNullOrWhiteSpace(yeni.Ad)) return false;
        if (yeni.Fiyat <= 0) return false;
        if (yeni.StokAdedi < 0) return false;

        SetAuthHeader();
        var json = JsonConvert.SerializeObject(yeni);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(_baseUrl, content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> IlacSilAsync(int id)
    {
        SetAuthHeader();
        var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> IlacGuncelleAsync(int id, Ilac guncel)
    {
        if (string.IsNullOrWhiteSpace(guncel.Ad) || guncel.Fiyat <= 0 || guncel.StokAdedi < 0)
            return false;

        SetAuthHeader();
        var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/{id}", guncel);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<Ilac>> GetKritikStokAsync()
    {
        SetAuthHeader();
        var response = await _httpClient.GetStringAsync($"{_baseUrl}/kritik-stok");
        return JsonConvert.DeserializeObject<List<Ilac>>(response) ?? new();
    }

    public async Task<List<Ilac>> GetYakinTarihliAsync()
    {
        SetAuthHeader();
        var response = await _httpClient.GetStringAsync($"{_baseUrl}/yakin-tarihli");
        return JsonConvert.DeserializeObject<List<Ilac>>(response) ?? new();
    }
}