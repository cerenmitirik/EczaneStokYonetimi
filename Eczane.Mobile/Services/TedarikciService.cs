using Eczane.Mobile.Models;
using Eczane.Mobile.Services.Interfaces;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace Eczane.Mobile.Services;

public class TedarikciService : ITedarikciService
{
    private readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    private readonly string _baseUrl = "https://localhost:7006/api/tedarikciler";

    private void SetAuthHeader()
    {
        if (!string.IsNullOrEmpty(AuthService.Token))
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AuthService.Token);
    }

    public async Task<List<Tedarikci>> GetTedarikcilerAsync()
    {
        SetAuthHeader();
        var response = await _httpClient.GetStringAsync(_baseUrl);
        return JsonConvert.DeserializeObject<List<Tedarikci>>(response) ?? new();
    }

    public async Task<bool> TedarikciEkleAsync(Tedarikci yeni)
    {
        // Validasyon: Firma adı boş olamaz
        if (string.IsNullOrWhiteSpace(yeni.FirmaAdi)) return false;

        SetAuthHeader();
        // Daha modern ve kısa yazım: PostAsJsonAsync
        var response = await _httpClient.PostAsJsonAsync(_baseUrl, yeni);
        return response.IsSuccessStatusCode;
    }
}