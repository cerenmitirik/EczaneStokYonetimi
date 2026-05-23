using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Models;
using Eczane.Mobile.Services;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace Eczane.Mobile.Views;

public partial class ProfilePage : ContentPage
{
    private readonly IAuthService _authService;
    private readonly IAdminService _adminService;
    private readonly HttpClient _httpClient = new HttpClient();

    public ProfilePage(IAuthService authService, IAdminService adminService)
    {
        InitializeComponent();
        _authService = authService;
        _adminService = adminService;

        // Künye bilgilerini AuthService statiklerinden çekiyoruz
        UsernameLabel.Text = AuthService.GirisYapanKullanici ?? "Bilinmiyor";
        RoleLabel.Text = AuthService.Rol?.ToUpper() ?? "USER";
        PharmacyLabel.Text = AuthService.EczaneAdi ?? "Eczane Atanmamış";

        // Rol Kontrolü: Kalfa (User) onay listesini göremez
        if (AuthService.Rol == "Admin" || AuthService.Rol == "SuperAdmin")
        {
            ApprovalSection.IsVisible = true;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (ApprovalSection.IsVisible)
        {
            await LoadPendingUsers();
        }
    }

    // 1. Onay Bekleyen Kalfaları (veya Adminleri) Getirme
    private async Task LoadPendingUsers()
    {
        try
        {
            var list = await _adminService.GetOnayBekleyenlerAsync();

            // Eğer gelen liste null değilse bağla, null ise boş liste ata
            if (list != null)
            {
                PendingUsersList.ItemsSource = list;
            }
            else
            {
                PendingUsersList.ItemsSource = new List<Kullanici>();
            }
        }
        catch (Exception ex)
        {
            // Burayı sessize alabiliriz veya listeyi boşaltabiliriz ki kullanıcıya hata göstermesin
            PendingUsersList.ItemsSource = new List<Kullanici>();
            System.Diagnostics.Debug.WriteLine("Liste boş veya bir hata oluştu: " + ex.Message);
        }
    }

    // 2. Şifre Değiştirme Operasyonu (İster 23 & Program.cs uyumlu)
    private async void OnChangePasswordClicked(object sender, EventArgs e)
    {
        string kadi = AuthService.GirisYapanKullanici;
        string sifre = NewPasswordEntry.Text;
        string sifreTekrar = ConfirmPasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 4)
        {
            await DisplayAlert("Hata", "Şifre en az 4 karakter olmalıdır!", "Tamam");
            return;
        }

        if (sifre != sifreTekrar)
        {
            await DisplayAlert("Hata", "Girdiğiniz şifreler birbiriyle uyuşmuyor!", "Tamam");
            return;
        }

        bool basarili = await _authService.SifreDegistirAsync(kadi, sifre);

        if (basarili)
        {
            await DisplayAlert("Başarılı", "Şifreniz güncellendi. Bir sonraki girişte yeni şifrenizi kullanın.", "Tamam");
            NewPasswordEntry.Text = ConfirmPasswordEntry.Text = string.Empty;
        }
        else
        {
            await DisplayAlert("İşlem Başarısız", "Şifre değiştirilemedi. Lütfen tekrar deneyin.", "Tamam");
        }
    }

    // 3. Kullanıcı Onaylama (İster 25 & Program.cs uyumlu)
    private async void OnApproveUserClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Kullanici hedefUser)
        {
            bool onay = await DisplayAlert("Onay", $"{hedefUser.KullaniciAdi} isimli personeli sisteme dahil etmek istiyor musunuz?", "Evet, Onayla", "Vazgeç");

            if (onay)
            {
                bool basarili = await _adminService.KullaniciOnaylaAsync(hedefUser.Id);
                if (basarili)
                {
                    await DisplayAlert("Başarılı", "Personel onaylandı ve eczanenize atandı.", "Tamam");
                    await LoadPendingUsers(); // Listeyi yenile
                }
            }
        }
    }

    // 4. Çıkış Yapma
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool soru = await DisplayAlert("Çıkış", "Hesabınızdan güvenli çıkış yapmak istediğinize emin misiniz?", "Evet", "Hayır");
        if (soru)
        {
            _authService.Logout();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}