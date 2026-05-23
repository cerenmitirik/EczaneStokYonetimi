using Eczane.Mobile.Services;
using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;
using Microcharts;
using SkiaSharp;

namespace Eczane.Mobile.Views;

public partial class MainPage : ContentPage
{
    private readonly IIlacService _ilacService;
    private readonly ISatisService _satisService;

    public MainPage(IIlacService ilacService, ISatisService satisService)
    {
        InitializeComponent();
        _ilacService = ilacService;
        _satisService = satisService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ApplyIdentity();
        await LoadDashboardData();
    }

    private void ApplyIdentity()
    {
        // AuthService'den gelen statik bilgilerle UI güncelleme (İster 12)
        WelcomeLabel.Text = $"Hoş geldin {AuthService.GirisYapanKullanici}";
        PharmacyNameLabel.Text = AuthService.EczaneAdi?.ToUpper() ?? "PHARMASTOCK SİSTEMİ";

        // Rol Yönetimi (İster 25): Sadece Eczacı (Admin) ilaç ekleyebilir
        AddMedicineBtn.IsVisible = AuthService.Rol == "Admin";

        // Opsiyonel: Kalfanın tedarikçileri görmesini istemiyorsan aşağıdaki satırı da açabilirsin.
        // SuppliersBtn.IsVisible = AuthService.Rol == "Admin";
    }

    private async Task LoadDashboardData()
    {
        try
        {
            // API İstekleri (Requirement 2)
            var ilaclar = await _ilacService.GetIlaclarAsync();
            var kritik = await _ilacService.GetKritikStokAsync();
            var yakinTarihli = await _ilacService.GetYakinTarihliAsync();
            var satisHistory = await _satisService.GetSatisGecmisiAsync();

            // Sayısal Veriler & LINQ (İster 24)
            TotalMedicinesLabel.Text = ilaclar.Count.ToString();
            CriticalStockLabel.Text = kritik.Count.ToString();
            NearExpiryLabel.Text = yakinTarihli.Count.ToString();

            // Günlük Satış Ciro Hesabı (Requirement 2)
            var ciro = satisHistory
                .Where(s => s.SatisTarihi.Date == DateTime.Today)
                .Sum(s => s.ToplamFiyat);
            DailySalesLabel.Text = $"₺{ciro:N2}";

            // Kritik Stok Listesi (İster 15)
            CriticalItemsList.ItemsSource = kritik.Take(10).ToList();

            // Grafik Oluşturma (Requirement 3)
            UpdateSalesChart(satisHistory);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Veri Hatası", $"Detay: {ex.Message} \nİç Hata: {ex.InnerException?.Message}", "Tamam");
        }
    }

    // ARAMA BUTONU TETİKLEYİCİSİ (İster 7 için zemin hazırlığı)
    // Anlık Arama Girişi Dinleyicisi (Sadece Sayı Girişlerinde 6 Hane Sınırı)
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string currentText = e.NewTextValue;

        if (string.IsNullOrEmpty(currentText)) return;

        // Eğer kullanıcının girdiği metin SADECE RAKAMLARDAN oluşuyorsa (Barkod Araması ise)
        if (currentText.All(char.IsDigit))
        {
            // 6 karakterden fazlasını yazmasını engelle
            if (currentText.Length > 6)
            {
                MedicineSearchBar.Text = currentText.Substring(0, 6);
            }
        }
    }

    // ARAMA BUTONU TETİKLEYİCİSİ
    private async void OnSearchPressed(object sender, EventArgs e)
    {
        string searchText = MedicineSearchBar.Text;
        if (string.IsNullOrWhiteSpace(searchText)) return;

        // Arama terimini alıp Tüm İlaçlar sayfasına yönlendiriyoruz
        await Shell.Current.GoToAsync($"AllMedicinesPage?searchQuery={Uri.EscapeDataString(searchText)}");
    }

    private void UpdateSalesChart(List<Satis> sales)
    {
        var entries = new List<ChartEntry>();

        // Son 7 günü gruplayarak grafiğe aktar (İster 24: LINQ GroupBy)
        for (int i = 6; i >= 0; i--)
        {
            var date = DateTime.Today.AddDays(-i);
            var dailyTotal = (float)sales
                .Where(s => s.SatisTarihi.Date == date)
                .Sum(s => s.ToplamFiyat);

            entries.Add(new ChartEntry(dailyTotal)
            {
                Label = date.ToString("dd/MM"),
                ValueLabel = dailyTotal > 0 ? $"₺{dailyTotal}" : "0",
                Color = SKColor.Parse("#0052D4"),
                TextColor = SKColors.DarkSlateGray
            });
        }

        SalesChartView.Chart = new LineChart
        {
            Entries = entries,
            LabelTextSize = 24,
            LineMode = LineMode.Spline,
            PointMode = PointMode.Circle,
            PointSize = 10
        };
    }

    // Navigasyon Yönlendirmeleri
    private async void OnProfileClicked(object sender, EventArgs e)
    {
        // Butona basıldığında hafif bir görsel tıklama tepkisi hissi için (Opsiyonel)
        if (sender is VisualElement element)
        {
            await element.FadeTo(0.6, 50);
            await element.FadeTo(1.0, 50);
        }

        // Profil sayfasına şık geçiş
        await Shell.Current.GoToAsync(nameof(ProfilePage));
    }
    private async void OnAddMedicineClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("AddMedicinePage");
    private async void OnListMedicinesClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("AllMedicinesPage");
    private async void OnNewSaleClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("NewSalePage");
    private async void OnSuppliersClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("SuppliersPage");
}