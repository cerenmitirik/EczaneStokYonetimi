using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;

namespace Eczane.Mobile.Views;

public partial class SuppliersPage : ContentPage
{
    private readonly ITedarikciService _tedarikciService;

    // Bağımlılık Enjeksiyonu (DI) ile servisi içeri alıyoruz (İster 20)
    public SuppliersPage(ITedarikciService tedarikciService)
    {
        InitializeComponent();
        _tedarikciService = tedarikciService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTedarikciler();
    }

    // Veritabanındaki Tedarikçi Listesini Çekme (İster 7)
    private async Task LoadTedarikciler()
    {
        try
        {
            // API servis kodunu asenkron tetikleyip veriyi CollectionView'a bağlıyoruz
            var depolar = await _tedarikciService.GetTedarikcilerAsync();
            SuppliersList.ItemsSource = depolar;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Sistem Hatası", $"Tedarikçi listesi yüklenirken teknik bir sorun oluştu: {ex.Message}", "Tamam");
        }
    }
}