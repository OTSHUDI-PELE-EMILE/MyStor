using Microsoft.Maui.Controls;
using System;
using System.Threading;  // Ajouté pour CancellationTokenSource
using System.Threading.Tasks;

namespace MyStor
{
    public partial class MainPage : ContentPage
    {
        private bool _isAnimating = true;
        private CancellationTokenSource _animationCts;

        public MainPage()
        {
            InitializeComponent();
        }

        // CORRECTION : Un seul OnAppearing
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                // Initialiser la base de données
                await BaseDeDonnee.InitialiserAsync();

                // Pour vérifier le chemin (débogage)
                var dbPath = BaseDeDonnee.GetDatabasePath();
                Console.WriteLine($"Base de données à : {dbPath}");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur", $"Impossible d'initialiser la base de données: {ex.Message}", "OK");
            }

            // Démarrage des animations
            _isAnimating = true;
            _animationCts = new CancellationTokenSource();

            // Initialiser les animations
            await InitializeAnimations();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _isAnimating = false;
            _animationCts?.Cancel();
            _animationCts?.Dispose();
        }

        private async Task InitializeAnimations()
        {
            try
            {
                // Animation du logo
                if (LogoFrame != null)
                {
                    LogoFrame.Scale = 0;
                    LogoFrame.Rotation = -180;
                    LogoFrame.Opacity = 0;

                    await Task.Delay(200);
                    await LogoFrame.ScaleTo(1, 800, Easing.SpringOut);
                    await LogoFrame.RotateTo(0, 800, Easing.SpringOut);
                    await LogoFrame.FadeTo(1, 600);
                }

                // Animation du titre "MyStor" - effet "danse" renforcé
                if (DancingTitle != null)
                {
                    DancingTitle.Opacity = 0;
                    DancingTitle.Scale = 0.5;
                    DancingTitle.TranslationY = -50;

                    await Task.Delay(400);
                    await DancingTitle.FadeTo(1, 600);
                    await DancingTitle.ScaleTo(1.2, 600, Easing.SpringOut);
                    await DancingTitle.ScaleTo(1, 300, Easing.SpringOut);
                    await DancingTitle.TranslateTo(0, 0, 600, Easing.BounceOut);

                    // Animation continue améliorée
                    _ = AnimateTitleContinuously();
                }

                // Animation du message de bienvenue
                if (DancingMessage != null)
                {
                    DancingMessage.Opacity = 0;
                    DancingMessage.TranslationX = -100;

                    await Task.Delay(600);
                    await DancingMessage.FadeTo(1, 800);
                    await DancingMessage.TranslateTo(0, 0, 800, Easing.SpringOut);

                    // Animation de couleur et mouvement
                    _ = AnimateMessageContinuously();
                }

                // Animation des features
                await AnimateFeatures();

                // Animation du bouton
                if (OpenStoreButton != null)
                {
                    OpenStoreButton.Scale = 0;
                    OpenStoreButton.Opacity = 0;
                    OpenStoreButton.TranslationY = 100;

                    await Task.Delay(1000);
                    await OpenStoreButton.FadeTo(1, 600);
                    await OpenStoreButton.ScaleTo(1, 600, Easing.SpringOut);
                    await OpenStoreButton.TranslateTo(0, 0, 600, Easing.SpringOut);

                    // Animation de pulsation continue
                    _ = AnimateButtonPulse();
                }

                // Animation du sous-titre
                if (SubtitleLabel != null)
                {
                    SubtitleLabel.Opacity = 0;
                    await Task.Delay(1200);
                    await SubtitleLabel.FadeTo(1, 800);
                }
            }
            catch (TaskCanceledException)
            {
                // Animation annulée, c'est normal
            }
        }

        private async Task AnimateTitleContinuously()
        {
            while (_isAnimating && !_animationCts.Token.IsCancellationRequested)
            {
                try
                {
                    // Effet de "danse" avec rotation et scale
                    await DancingTitle.RotateTo(-3, 800, Easing.SinInOut);
                    await DancingTitle.ScaleTo(1.05, 800, Easing.SinInOut);
                    await DancingTitle.RotateTo(3, 800, Easing.SinInOut);
                    await DancingTitle.ScaleTo(1, 800, Easing.SinInOut);
                    await DancingTitle.RotateTo(0, 400, Easing.SpringOut);

                    await Task.Delay(1000, _animationCts.Token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        private async Task AnimateMessageContinuously()
        {
            var colors = new[]
            {
                Color.FromArgb("#008080"),  // Teal
                Color.FromArgb("#20B2AA"),  // Light Teal
                Color.FromArgb("#48D1CC"),  // Accent Teal
                Color.FromArgb("#006666"),  // Dark Teal
            };

            int colorIndex = 0;

            while (_isAnimating && !_animationCts.Token.IsCancellationRequested)
            {
                try
                {
                    // Animation de couleur avec fondu
                    Color targetColor = colors[colorIndex];

                    await DancingMessage.FadeTo(0.6, 600, Easing.SinInOut);
                    DancingMessage.TextColor = targetColor;
                    await DancingMessage.FadeTo(1, 600, Easing.SinInOut);

                    // Légère translation pour effet de "danse"
                    await DancingMessage.TranslateTo(0, -5, 400, Easing.SinInOut);
                    await DancingMessage.TranslateTo(0, 0, 400, Easing.SinInOut);

                    colorIndex = (colorIndex + 1) % colors.Length;
                    await Task.Delay(1500, _animationCts.Token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        private async Task AnimateFeatures()
        {
            var features = new[] { Feature1, Feature2, Feature3 };
            var icons = new[] { Icon1, Icon2, Icon3 };
            var texts = new[] { Text1, Text2, Text3 };

            for (int i = 0; i < features.Length; i++)
            {
                if (features[i] != null && icons[i] != null && texts[i] != null)
                {
                    features[i].Opacity = 0;
                    features[i].Scale = 0.8;
                    icons[i].Rotation = 180;
                    texts[i].Opacity = 0;

                    await Task.Delay(200 * (i + 1));

                    await features[i].FadeTo(1, 400);
                    await features[i].ScaleTo(1, 400, Easing.SpringOut);
                    await icons[i].RotateTo(0, 600, Easing.SpringOut);
                    await texts[i].FadeTo(1, 400);

                    // Animation continue des icônes
                    if (icons[i] != null)
                    {
                        _ = AnimateFeatureIcon(icons[i]);
                    }
                }
            }
        }

        private async Task AnimateFeatureIcon(Label icon)
        {
            while (_isAnimating && !_animationCts.Token.IsCancellationRequested)
            {
                try
                {
                    await icon.ScaleTo(1.2, 1000, Easing.SinInOut);
                    await icon.ScaleTo(1, 1000, Easing.SinInOut);
                    await Task.Delay(500, _animationCts.Token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        private async Task AnimateButtonPulse()
        {
            while (_isAnimating && !_animationCts.Token.IsCancellationRequested)
            {
                try
                {
                    await OpenStoreButton.ScaleTo(1.05, 1200, Easing.SinInOut);
                    await OpenStoreButton.ScaleTo(1, 1200, Easing.SinInOut);
                    await Task.Delay(800, _animationCts.Token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        private async void OpenStoreClicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                // Arrêter temporairement les animations
                _isAnimating = false;

                // Animation de clic améliorée
                await button.ScaleTo(0.9, 100, Easing.CubicOut);
                button.BackgroundColor = Color.FromArgb("#004D4D");
                await button.RotateTo(5, 50);
                await button.RotateTo(-5, 50);
                await button.RotateTo(0, 50);

                // Afficher l'indicateur de chargement
                LoadingIndicator.IsRunning = true;
                LoadingIndicator.IsVisible = true;

                // Simuler un délai
                await Task.Delay(800);

                // Restaurer avec effet
                await button.ScaleTo(1, 300, Easing.SpringOut);
                button.BackgroundColor = Color.FromArgb("#008080");

                // Cacher l'indicateur
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;

                // Redémarrer les animations
                _isAnimating = true;
                _ = AnimateButtonPulse();

                // Navigation vers AffichageStore
                await Navigation.PushAsync(new AffichageStore(), true);
            }
        }
    }
}