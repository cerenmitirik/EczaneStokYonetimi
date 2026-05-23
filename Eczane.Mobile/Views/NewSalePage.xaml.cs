using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;

namespace Eczane.Mobile.Views;

public partial class NewSalePage : ContentPage
{
    private readonly IIlacService _ilacService;
    private readonly ISatisService _satisService;
    private List<Ilac> _allMedicines = new(); // Veritabanından gelen ana yedek liste

    public NewSalePage(IIlacService ilacService, ISatisService satisService)
    {
        InitializeComponent();
        _ilacService = ilacService;
        _satisService = satisService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMedicines();
    }

    private async Task LoadMedicines()
    {
        try
        {
            MedicinePicker.Title = "İlaçlar Yükleniyor...";
            _allMedicines = await _ilacService.GetIlaclarAsync();

            MedicinePicker.ItemsSource = _allMedicines;
            MedicinePicker.Title = "Satılacak İlacı Seçiniz";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Sistem Hatası", $"İlaç listesi alınamadı: {ex.Message}", "Tamam");
        }
    }

    // YENİ: Arama Çubuğuna Yazı Yazıldığında Picker'ı Filtreleyen Akıllı LINQ Metodu [İster 24]
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string searchText = e.NewTextValue;

        if (string.IsNullOrWhiteSpace(searchText))
        {
            // Arama temizlenirse tüm listeyi geri yükle
            MedicinePicker.ItemsSource = _allMedicines;
        }
        else
        {
            // LINQ ile aranan kelimeye göre anlık süzme yapıyoruz
            var filteredList = _allMedicines
                .Where(x => x.Ad.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                            x.Barkod.Contains(searchText))
                .ToList();

            MedicinePicker.ItemsSource = filteredList;
        }

        // Arama yapılınca seçimi sıfırla ki kullanıcı yeni listeden doğru ilacı seçsin
        MedicinePicker.SelectedIndex = -1;
    }

    private void OnMedicineSelected(object sender, EventArgs e)
    {
        if (MedicinePicker.SelectedIndex == -1 || MedicinePicker.SelectedItem is not Ilac secilenIlac)
        {
            CurrentStockLabel.Text = "-- ad";
            UnitPriceLabel.Text = "₺0,00";
            return;
        }

        CurrentStockLabel.Text = $"{secilenIlac.StokAdedi} Adet";
        UnitPriceLabel.Text = $"₺{secilenIlac.Fiyat:N2}";

        CalculateTotalPrice();
    }

    private void OnQuantityTextChanged(object sender, TextChangedEventArgs e)
    {
        CalculateTotalPrice();
    }

    private void CalculateTotalPrice()
    {
        if (MedicinePicker.SelectedItem is not Ilac secilenIlac) return;

        string adetStr = QuantityEntry.Text;
        if (string.IsNullOrWhiteSpace(adetStr) || !int.TryParse(adetStr, out int adet) || adet <= 0)
        {
            TotalPriceLabel.Text = "₺0,00";
            return;
        }

        decimal toplam = secilenIlac.Fiyat * adet;
        TotalPriceLabel.Text = $"₺{toplam:N2}";
    }

    private async void OnSubmitSaleClicked(object sender, EventArgs e)
    {
        if (MedicinePicker.SelectedIndex == -1 || MedicinePicker.SelectedItem is not Ilac secilenIlac)
        {
            await DisplayAlert("Doğrulama Hatası", "Lütfen satışı yapılacak ilacı seçiniz!", "Tamam");
            return;
        }

        string adetStr = QuantityEntry.Text;
        if (string.IsNullOrWhiteSpace(adetStr) || !int.TryParse(adetStr, out int adet) || adet <= 0)
        {
            await DisplayAlert("Doğrulama Hatası", "Lütfen geçerli, pozitif bir satış adedi giriniz!", "Tamam");
            return;
        }

        if (secilenIlac.StokAdedi < adet)
        {
            await DisplayAlert("Stok Yetersiz", $"Eczanenizde bu ilaçtan sadece {secilenIlac.StokAdedi} adet mevcut. Talep edilen miktarı satamazsınız!", "Tamam");
            return;
        }

        // İstediğin Düzenleme: "İbraz" kelimesi kaldırılarak jüri için daha sade ve kurumsal hale getirildi
        if (secilenIlac.ReceteliMi)
        {
            bool receteOnay = await DisplayAlert("Reçete Kontrolü", "Bu ilaç REÇETELİ grubundadır. Hastanın reçetesini kontrol edip sisteme aldınız mı?", "Evet, Alındı", "İptal");
            if (!receteOnay) return;
        }

        try
        {
            bool isSuccess = await _satisService.SatisYapAsync(secilenIlac.Id, adet);

            if (isSuccess)
            {
                await DisplayAlert("Satış Başarılı", $"{adet} adet {secilenIlac.Ad} satışı gerçekleştirildi. Stoklar güncellendi.", "Tamam");
                QuantityEntry.Text = string.Empty;
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await DisplayAlert("İşlem Başarısız", "Backend satışı onaylamadı. Stok durumunu kontrol edin.", "Tamam");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Sistem Hatası", $"Bağlantı hatası oluştu: {ex.Message}", "Tamam");
        }
    }
}