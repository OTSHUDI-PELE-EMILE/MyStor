using Microsoft.Maui.Controls;
using System;
using System.Windows.Input;

namespace MyStor
{
    public partial class AppShell : Shell
    {
        public ICommand OpenSettingsCommand { get; }
        public ICommand LogoutCommand { get; }

        public AppShell()
        {
            InitializeComponent();
            BindingContext = this;

            // Commandes du menu
            OpenSettingsCommand = new Command(async () =>
            {
                await DisplayAlert("Paramètres", "Page des paramètres à venir", "OK");
            });

            LogoutCommand = new Command(async () =>
            {
                bool confirm = await DisplayAlert("Déconnexion",
                    "Êtes-vous sûr de vouloir quitter l'application ?",
                    "Oui", "Non");

                if (confirm)
                {
                    // Fermer complètement l'application
                    ForceCloseApplication();
                }
            });
        }

        private void ForceCloseApplication()
        {
#if ANDROID
            // Pour Android
            Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
#elif IOS
            // Pour iOS (moins direct)
            Foundation.NSThread.MainThread.Cancel();
            System.Environment.Exit(0);
#else
            // Pour Windows et autres plateformes
            System.Diagnostics.Process.GetCurrentProcess().Kill();
#endif
        }
    }
}