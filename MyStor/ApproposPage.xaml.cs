using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace MyStor
{
    public partial class ApproposPage : ContentPage
    {
        public ApproposPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Ajouter une animation subtile
            AnimatePage();
        }

        private async void AnimatePage()
        {
            // Petite animation d'apparition
            await Task.Delay(100);

            // Animation séquentielle des sections
            var sections = new VisualElement[]
            {
                // Vous pouvez référencer les frames ici si nécessaire
            };

            // Simuler une animation
            await Task.WhenAll(
                this.FadeTo(1, 300),
                this.ScaleTo(1, 300, Easing.SpringOut)
            );
        }

        // Méthode optionnelle pour appeler les numéros
        private async void OnPhoneNumberTapped(object sender, EventArgs e)
        {
            if (sender is Label label)
            {
                var phoneNumber = label.Text?.Replace("📱", "").Trim();

                if (!string.IsNullOrEmpty(phoneNumber))
                {
                    bool call = await DisplayAlert("Appeler",
                        $"Voulez-vous appeler {phoneNumber} ?",
                        "Oui", "Non");

                    if (call)
                    {
                        try
                        {
                            await Launcher.OpenAsync($"tel:{phoneNumber}");
                        }
                        catch
                        {
                            await DisplayAlert("Erreur",
                                "Impossible de passer l'appel", "OK");
                        }
                    }
                }
            }
        }

        // Méthode optionnelle pour envoyer un email
        private async void OnEmailTapped(object sender, EventArgs e)
        {
            if (sender is Label label)
            {
                var email = label.Text?.Replace("✉️", "").Trim();

                if (!string.IsNullOrEmpty(email))
                {
                    try
                    {
                        await Launcher.OpenAsync($"mailto:{email}");
                    }
                    catch
                    {
                        await DisplayAlert("Email",
                            "Ouvrez votre application email manuellement", "OK");
                    }
                }
            }
        }
    }
}