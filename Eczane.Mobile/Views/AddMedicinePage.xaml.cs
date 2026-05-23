using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;

namespace Eczane.Mobile.Views;

[QueryProperty(nameof(IlacDataStr), "ilacData")]
public partial class AddMedicinePage : ContentPage
{
    private readonly IIlacService _ilacService;
    private readonly ITedarikciService _tedarikciService;
    private Ilac _guncellenecekIlac = null;

    public string IlacDataStr
    {
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                string json = Uri.UnescapeDataString(value);
                _guncellenecekIlac = Newtonsoft.Json.JsonConvert.DeserializeObject<Ilac>(json);
            }
        }
    }

    public AddMedicinePage(IIlacService ilacService, ITedarikciService tedarikciService)
    {
        InitializeComponent();
        _ilacService = ilacService;
        _tedarikciService = tedarikciService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTedarikciler();

        // Eğer sayfa Güncelleme modunda tetiklendiyse UI elemanlarını doldur
        if (_guncellenecekIlac != null)
        {
            SetupEditMode();
        }
    }

    private void SetupEditMode()
    {
        Title = "İlaç Düzenle";
        PageTitleLabel.Text = "Stok Kartı Güncelleme";
        PageSubLabel.Text = "Bu ilacın tüm kayıtlı özelliklerini aşağıdan güncelleyebilirsiniz.";
        SaveButton.Text = "🔄 Değişiklikleri Kaydet";

        MedicineNameEntry.Text = _guncellenecekIlac.Ad;
        BarcodeEntry.Text = _guncellenecekIlac.Barkod;
        StockEntry.Text = _guncellenecekIlac.StokAdedi.ToString();
        PriceEntry.Text = _guncellenecekIlac.Fiyat.ToString("F2");
        ExpiryDatePicker.Date = _guncellenecekIlac.SonKullanmaTarihi;
        IsPrescriptionRequiredCheck.IsChecked = _guncellenecekIlac.ReceteliMi;

        if (CategoryPicker.Items.Contains(_guncellenecekIlac.Kategori))
        {
            CategoryPicker.SelectedItem = _guncellenecekIlac.Kategori;
        }
        else
        {
            CategoryPicker.SelectedItem = "Diğer";
            CustomCategoryEntry.Text = _guncellenecekIlac.Kategori;
            CustomCategoryContainer.IsVisible = true;
        }
    }

    private async Task LoadTedarikciler()
    {
        try
        {
            TedarikciPicker.Title = "Yükleniyor...";
            var list = await _tedarikciService.GetTedarikcilerAsync();

            TedarikciPicker.ItemsSource = list;
            TedarikciPicker.Title = "Tedarikçi Deposu Seçiniz";

            if (list != null && list.Count > 0)
            {
                if (_guncellenecekIlac != null)
                {
                    var matchingTedarikci = list.FirstOrDefault(x => x.Id == _guncellenecekIlac.TedarikciId);
                    if (matchingTedarikci != null)
                        TedarikciPicker.SelectedItem = matchingTedarikci;
                }
                else
                {
                    TedarikciPicker.SelectedIndex = 0;
                }
            }
        }
        catch (Exception)
        {
            TedarikciPicker.Title = "Tedarikçiler yüklenemedi!";
        }
    }

    private void OnCategoryChanged(object sender, EventArgs e)
    {
        if (CategoryPicker.SelectedIndex == -1) return;

        string secilen = CategoryPicker.Items[CategoryPicker.SelectedIndex];
        CustomCategoryContainer.IsVisible = (secilen == "Diğer");
    }

    private async void OnSaveMedicineClicked(object sender, EventArgs e)
    {
        // --- İster 23: Sayfa İçi Gelişmiş Veri Doğrulama ---
        if (string.IsNullOrWhiteSpace(MedicineNameEntry.Text))
        {
            await DisplayAlert("Doğrulama Hatası", "İlaç adı boş bırakılamaz!", "Tamam");
            return;
        }

        string barkod = BarcodeEntry.Text?.Trim() ?? "";
        if (barkod.Length != 6 || !long.TryParse(barkod, out _))
        {
            await DisplayAlert("Doğrulama Hatası", "Barkod numarası tam olarak 6 haneli bir sayı olmalıdır!", "Tamam");
            return;
        }

        if (CategoryPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Doğrulama Hatası", "Lütfen bir ilaç kategorisi seçiniz!", "Tamam");
            return;
        }

        if (TedarikciPicker.SelectedIndex == -1 || TedarikciPicker.SelectedItem == null)
        {
            await DisplayAlert("Doğrulama Hatası", "Lütfen ilacın temin edildiği tedarikçiyi seçiniz!", "Tamam");
            return;
        }

        string nihaiKategori = CategoryPicker.Items[CategoryPicker.SelectedIndex];
        if (nihaiKategori == "Diğer")
        {
            if (string.IsNullOrWhiteSpace(CustomCategoryEntry.Text))
            {
                await DisplayAlert("Doğrulama Hatası", "Lütfen 'Diğer' seçeneği için kategori adı yazınız!", "Tamam");
                return;
            }
            nihaiKategori = CustomCategoryEntry.Text.Trim();
        }

        if (!int.TryParse(StockEntry.Text, out int stok) || stok < 0)
        {
            await DisplayAlert("Doğrulama Hatası", "Stok adedi geçersiz veya 0'dan küçük olamaz!", "Tamam");
            return;
        }

        if (!double.TryParse(PriceEntry.Text, out double fiyat) || fiyat <= 0)
        {
            await DisplayAlert("Doğrulama Hatası", "İlaç fiyatı 0 veya daha küçük olamaz!", "Tamam");
            return;
        }

        var secilenTedarikci = (Tedarikci)TedarikciPicker.SelectedItem;

        try
        {
            if (_guncellenecekIlac == null)
            {
                // --- MOD 1: İLAÇ EKLEME İŞLEMİ [İster 8] ---
                var yeniIlac = new Ilac
                {
                    Ad = MedicineNameEntry.Text.Trim(),
                    Barkod = barkod,
                    Kategori = nihaiKategori,
                    StokAdedi = stok,
                    Fiyat = (decimal)fiyat,
                    SonKullanmaTarihi = ExpiryDatePicker.Date,
                    ReceteliMi = IsPrescriptionRequiredCheck.IsChecked,
                    TedarikciId = secilenTedarikci.Id
                };

                bool basarili = await _ilacService.IlacEkleAsync(yeniIlac);
                if (basarili)
                {
                    await DisplayAlert("Başarılı", $"{yeniIlac.Ad} ilacı başarıyla stoğa eklendi.", "Tamam");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await DisplayAlert("İşlem Başarısız", "API kaydı onaylamadı. Bilgileri kontrol edin.", "Tamam");
                }
            }
            else
            {
                // --- MOD 2: FULL ÖZELLİK GÜNCELLEME İŞLEMİ [İster 9] ---
                _guncellenecekIlac.Ad = MedicineNameEntry.Text.Trim();
                _guncellenecekIlac.Barkod = barkod;
                _guncellenecekIlac.Kategori = nihaiKategori;
                _guncellenecekIlac.StokAdedi = stok;
                _guncellenecekIlac.Fiyat = (decimal)fiyat;
                _guncellenecekIlac.SonKullanmaTarihi = ExpiryDatePicker.Date;
                _guncellenecekIlac.ReceteliMi = IsPrescriptionRequiredCheck.IsChecked;
                _guncellenecekIlac.TedarikciId = secilenTedarikci.Id;

                bool basarili = await _ilacService.IlacGuncelleAsync(_guncellenecekIlac.Id, _guncellenecekIlac);
                if (basarili)
                {
                    await DisplayAlert("Başarılı", "Tüm ilaç bilgileri başarıyla güncellendi.", "Tamam");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await DisplayAlert("İşlem Başarısız", "API güncelleme kaydını onaylamadı.", "Tamam");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Sistem Hatası", $"İşlem sırasında teknik bir hata oluştu: {ex.Message}", "Tamam");
        }
    }
}