using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;
using Eczane.Mobile.Services;

namespace Eczane.Mobile.Views;

[QueryProperty(nameof(SearchQuery), "searchQuery")]
public partial class AllMedicinesPage : ContentPage
{
    private readonly IIlacService _ilacService;
    private string _searchQuery;
    private bool _isInitialLoad = true;

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            _searchQuery = Uri.UnescapeDataString(value ?? "");

            // Eğer arama kelimesi boş değilse doğrudan arama motorunu tetikle
            if (!string.IsNullOrWhiteSpace(_searchQuery))
            {
                OnSearchTriggered(_searchQuery);
            }
        }
    }

    public AllMedicinesPage(IIlacService ilacService)
    {
        InitializeComponent();
        _ilacService = ilacService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Eğer MainPage'den bir arama kelimesi gelmişse, Picker'ın default 0 olmasını engelle
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            _isInitialLoad = false;
            OnSearchTriggered(SearchQuery);
            return;
        }

        // Normal giriş yapıldıysa listenin otomatik yenilenmesini tetikle
        if (FilterPicker.SelectedIndex == -1)
        {
            FilterPicker.SelectedIndex = 0;
        }
        else
        {
            OnFilterChanged(FilterPicker, EventArgs.Empty);
        }

        _isInitialLoad = false;
    }

    // Picker Değiştiğinde Çalışan Filtreleme Mantığı (İster 7 & 24)
    private async void OnFilterChanged(object sender, EventArgs e)
    {
        // Sayfa ilk yüklenirken MainPage araması varsa filtre değişimini es geç
        if (_isInitialLoad && !string.IsNullOrWhiteSpace(SearchQuery)) return;
        if (FilterPicker.SelectedIndex == -1) return;

        string selectedOption = FilterPicker.Items[FilterPicker.SelectedIndex];
        List<Ilac> result = new();

        try
        {
            var all = await _ilacService.GetIlaclarAsync();

            switch (selectedOption)
            {
                case "Tüm İlaçlar":
                    result = all;
                    break;
                case "Kritik Stoktakiler":
                    result = await _ilacService.GetKritikStokAsync();
                    break;
                case "Yaklaşan SKT'liler":
                    result = await _ilacService.GetYakinTarihliAsync();
                    break;
                case "Sadece Reçeteli İlaçlar":
                    // LINQ Filtreleme (İster 24)
                    result = all.Where(x => x.ReceteliMi).ToList();
                    break;
                case "Kategori: Diğer (Özel Girişler)":
                    result = all.Where(x => !x.Kategori.Equals("Ağrı Kesici", StringComparison.OrdinalIgnoreCase) &&
                                            !x.Kategori.Equals("Antibiyotik", StringComparison.OrdinalIgnoreCase) &&
                                            !x.Kategori.Equals("Vitamin", StringComparison.OrdinalIgnoreCase)).ToList();
                    break;
                default:
                    if (selectedOption.StartsWith("Kategori:"))
                    {
                        string kategori = selectedOption.Replace("Kategori: ", "");
                        result = all.Where(x => x.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase)).ToList();
                    }
                    break;
            }

            // Arama yapıldıysa Picker seçilirken kelime hafızasını temizle ki çakışmasın
            if (sender == FilterPicker)
            {
                _searchQuery = string.Empty;
            }

            MedicinesList.ItemsSource = result;
            SearchInfoLabel.Text = $"{selectedOption} listeleniyor ({result.Count} kayıt)";
        }
        catch (Exception)
        {
            await DisplayAlert("Hata", "Veriler filtrelenirken bir sorun oluştu.", "Tamam");
        }
    }

    private async void OnEditMedicineClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Ilac secilenIlac)
        {
            // İster 25: Rol doğrulama kontrolü ön yüzde engelleniyor
            if (AuthService.Rol != "Admin")
            {
                await DisplayAlert("Yetki Engeli", "İlaç detaylarını düzenleme yetkisi sadece Eczacı (Admin) rolüne aittir.", "Tamam");
                return;
            }

            string ilacJson = Newtonsoft.Json.JsonConvert.SerializeObject(secilenIlac);
            await Shell.Current.GoToAsync($"{nameof(AddMedicinePage)}?ilacData={Uri.EscapeDataString(ilacJson)}");
        }
    }

    private async void OnSearchTriggered(string query)
    {
        SearchInfoLabel.Text = $"'{query}' için sonuçlar listeleniyor...";
        try
        {
            var allItems = await _ilacService.GetIlaclarAsync();

            // LINQ Aktif Arama Mekanizması (İster 24)
            var filtered = allItems
                .Where(i => i.Ad.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                            i.Barkod.Contains(query))
                .ToList();

            MedicinesList.ItemsSource = filtered;
        }
        catch (Exception)
        {
            await DisplayAlert("Hata", "Arama işlemi gerçekleştirilirken bir sorun oluştu.", "Tamam");
        }
    }

    private void OnRefreshClicked(object sender, EventArgs e)
    {
        _searchQuery = string.Empty;
        FilterPicker.SelectedIndex = 0;
    }
}