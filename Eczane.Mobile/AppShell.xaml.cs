using Eczane.Mobile.Views;

namespace Eczane.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Sayfalar arası navigasyon rotaları (İster 12)
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));

            // YENİ EKLENEN ROTALAR:
            Routing.RegisterRoute(nameof(AllMedicinesPage), typeof(AllMedicinesPage));
            Routing.RegisterRoute("AddMedicinePage", typeof(AddMedicinePage));
            Routing.RegisterRoute("NewSalePage", typeof(NewSalePage));
            Routing.RegisterRoute("SuppliersPage", typeof(SuppliersPage));
        }
    }
}