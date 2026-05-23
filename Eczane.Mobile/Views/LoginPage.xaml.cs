using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Services; // AuthService'e erişim için kritik
using Eczane.Mobile.Models;

namespace Eczane.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly IAuthService _authService;

    public LoginPage(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // 1. Validasyon (İster 23)
        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Uyarı", "Kullanıcı adı ve şifre boş bırakılamaz!", "Tamam");
            return;
        }


        // 2. Giriş İşlemi
        bool isSuccess = await _authService.GirisYapAsync(UsernameEntry.Text, PasswordEntry.Text);

        if (isSuccess)
        {
            // 3. Role Göre Yönlendirme
            // SuperAdmin doğrudan yönetim paneline gider
            if (AuthService.Rol == "SuperAdmin")
            {
                await Shell.Current.GoToAsync($"///{nameof(AdminManagementPage)}");
            }
            // Eczacı (Admin) ve Kalfa (User) ana sayfaya gider
            else
            {
                await Shell.Current.GoToAsync("///MainPage");
            }
        }
        else
        {
            await DisplayAlert("Hata", "Giriş başarısız! Bilgilerinizi kontrol edin veya onay bekleyin.", "Tamam");
        }
    }

    private async void OnRegisterTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }
}