using Eczane.Mobile.Models;
using Eczane.Mobile.Services.Interfaces;

namespace Eczane.Mobile.Views;

public partial class RegisterPage : ContentPage
{
    private readonly IAuthService _authService;

    public RegisterPage(IAuthService authService)
    {
        InitializeComponent(); // Bu satır XAML'daki isimleri C#'a bağlar!
        _authService = authService;
    }

    // Seçim değişince alanları göster/gizle
    private void OnRoleSelected(object sender, EventArgs e)
    {
        // Null kontrolü yaparak güvenli hale getirelim
        if (RolePicker.SelectedIndex == -1) return;

        bool isAdmin = RolePicker.SelectedIndex == 0;

        EczaneLabel.IsVisible = isAdmin;
        EczaneNameEntry.IsVisible = isAdmin;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        var kadi = RegUsernameEntry.Text;
        var sifre = RegPasswordEntry.Text;
        var sifreTekrar = RegPasswordConfirmEntry.Text;
        var eczaneAdi = EczaneNameEntry.Text;
        var secilenRolIndex = RolePicker.SelectedIndex;

        // --- VALIDASYON ---
        if (string.IsNullOrWhiteSpace(kadi) || string.IsNullOrWhiteSpace(sifre))
        {
            await DisplayAlert("Hata", "Kullanıcı adı ve şifre boş bırakılamaz!", "Tamam");
            return;
        }

        if (secilenRolIndex == -1)
        {
            await DisplayAlert("Hata", "Lütfen bir rol seçiniz!", "Tamam");
            return;
        }

        string gercekRol = secilenRolIndex == 0 ? "Admin" : "User";

        // Eczacıysa isim zorunlu
        if (gercekRol == "Admin" && string.IsNullOrWhiteSpace(eczaneAdi))
        {
            await DisplayAlert("Hata", "Eczane adı girmelisiniz!", "Tamam");
            return;
        }

        if (sifre != sifreTekrar)
        {
            await DisplayAlert("Hata", "Şifreler uyuşmuyor!", "Tamam");
            return;
        }

        var yeniKullanici = new Kullanici
        {
            KullaniciAdi = kadi,
            Sifre = sifre,
            Rol = gercekRol,
            EczaneAdi = gercekRol == "Admin" ? eczaneAdi : null
        };

        bool isSuccess = await _authService.KayitOlAsync(yeniKullanici);

        if (isSuccess)
        {
            await DisplayAlert("Başarılı", "Kayıt talebi alındı.", "Tamam");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Hata", "Kayıt yapılamadı.", "Tamam");
        }
    }
}