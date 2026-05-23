using Eczane.Mobile.Services;
using Eczane.Mobile.Services.Interfaces;
using Eczane.Mobile.Views; // Görünümleri tanıması için eklendi
using Microcharts;          // ChartEntry ve BarChart için
using Microcharts.Maui;     // ChartView için
using SkiaSharp;
using Microsoft.Extensions.Logging;

namespace Eczane.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMicrocharts()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // --- SERVİS KAYITLARI (Dependency Injection) ---
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IIlacService, IlacService>();
            builder.Services.AddSingleton<ITedarikciService, TedarikciService>();
            builder.Services.AddSingleton<IAdminService, AdminService>();
            builder.Services.AddSingleton<ISatisService, SatisService>();
            builder.Services.AddSingleton<AppShell>();

            // --- SAYFA KAYITLARI (Transient - Her açıldığında yeni örnek) ---
            // Sayfalar constructor'da servis beklediği için kayıt ŞART
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<AdminManagementPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<AllMedicinesPage>();
            builder.Services.AddTransient<AddMedicinePage>();
            builder.Services.AddTransient<NewSalePage>();
            builder.Services.AddTransient<SuppliersPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}