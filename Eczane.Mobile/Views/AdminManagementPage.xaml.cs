using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;
using Eczane.Mobile.Services;

namespace Eczane.Mobile.Views
{
    public partial class AdminManagementPage : ContentPage
    {
        private readonly IAdminService _adminService;
        private readonly ITedarikciService _tedarikciService;

        public AdminManagementPage(IAdminService adminService, ITedarikciService tedarikciService)
        {
            InitializeComponent();
            _adminService = adminService;
            _tedarikciService = tedarikciService;

            // Rol kontrolü: Sağ panel sadece SuperAdmin'e açılır (ISUBÜ Proje Hiyerarşisi)
            if (AuthService.Rol == "SuperAdmin")
            {
                TedarikciPaneli.IsVisible = true;
            }

            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                // Bekleyen onayları her zaman yükle
                var onayBekleyenler = await _adminService.GetOnayBekleyenlerAsync();
                OnayListesi.ItemsSource = onayBekleyenler;

                // Tedarikçileri sadece SuperAdmin için yükle
                if (AuthService.Rol == "SuperAdmin")
                {
                    var tedarikciler = await _tedarikciService.GetTedarikcilerAsync();
                    TedarikciListesi.ItemsSource = tedarikciler;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", "Veriler getirilemedi: " + ex.Message, "Tamam");
            }
        }

        private async void OnOnaylaClicked(object sender, EventArgs e)
        {
            var user = (Kullanici)((Button)sender).CommandParameter;
            bool basarili = await _adminService.KullaniciOnaylaAsync(user.Id);

            if (basarili)
            {
                await DisplayAlert("Başarılı", $"{user.KullaniciAdi} onaylandı.", "Tamam");
                LoadData();
            }
        }

        private async void OnTedarikciEkleClicked(object sender, EventArgs e)
        {
            // --- İSTER 23: VERİ DOĞRULAMA ---
            if (string.IsNullOrWhiteSpace(FirmaAdiEntry.Text) ||
                string.IsNullOrWhiteSpace(TelefonEntry.Text) ||
                string.IsNullOrWhiteSpace(AdresEntry.Text))
            {
                await DisplayAlert("Eksik Veri", "Firma adı, Telefon ve Adres alanları boş bırakılamaz!", "Tamam");
                return;
            }

            // Telefon No Kısıtlaması (Tam 11 hane kuralı)
            if (TelefonEntry.Text.Length != 11)
            {
                await DisplayAlert("Hata", "Telefon numarası tam 11 hane olmalıdır!", "Tamam");
                return;
            }

            var yeni = new Tedarikci
            {
                FirmaAdi = FirmaAdiEntry.Text,
                YetkiliKisi = YetkiliKisiEntry.Text,
                Telefon = TelefonEntry.Text,
                Adres = AdresEntry.Text,

                // --- İSTER 11: AUDIT LOG ---
                // Bu alanlar BaseEntity veya Tedarikci modelinde olmalı
                // CreatedBy = AuthService.GirisYapanKullanici,
                // CreatedAt = DateTime.Now
            };

            bool sonuc = await _tedarikciService.TedarikciEkleAsync(yeni);

            if (sonuc)
            {
                await DisplayAlert("Başarılı", "Tedarikçi veri tabanına kaydedildi.", "Tamam");

                // Formu temizle
                FirmaAdiEntry.Text = YetkiliKisiEntry.Text = TelefonEntry.Text = AdresEntry.Text = string.Empty;

                LoadData(); // Listeyi güncelle
            }
        }
    }
}