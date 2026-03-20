using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace MyStor
{
    public partial class AffichageStore : ContentPage
    {
        private int _totalProduits = 0;
        private int _totalUtilisateurs = 0;

        public AffichageStore()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ChargerStatistiquesAsync();
        }

        private async Task ChargerStatistiquesAsync()
        {
            try
            {
                // Charger les statistiques depuis la base
                _totalProduits = await BaseDeDonnee.GetTotalProduitsAsync();
                _totalUtilisateurs = await BaseDeDonnee.GetTotalUtilisateursAsync();

                // Mettre à jour l'interface
                LabelProduitsCount.Text = _totalProduits.ToString();
                LabelUsersCount.Text = _totalUtilisateurs.ToString();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur", $"Erreur lors du chargement: {ex.Message}", "OK");
            }
        }

        // Gestionnaire pour la carte Produits
        private async void OnProduitsTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AfficherProduits());
        }

        // Gestionnaire pour la carte Utilisateurs
        private async void OnUtilisateursTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AfficherUser());
        }

        // Gestionnaire pour Ajouter Produit (avec authentification)
        private async void OnAjouterProduitTapped(object sender, EventArgs e)
        {
            bool authentifie = await VerifierAuthentificationAsync("Ajouter un produit");

            if (authentifie)
            {
                await Navigation.PushAsync(new AjouterProduit());
            }
        }

        // Gestionnaire pour Ajouter Utilisateur (avec authentification)
        private async void OnAjouterUtilisateurTapped(object sender, EventArgs e)
        {
            bool authentifie = await VerifierAuthentificationAsync("Ajouter un utilisateur");

            if (authentifie)
            {
                await Navigation.PushAsync(new AjouterUser());
            }
        }

        // Méthode d'authentification
        private async Task<bool> VerifierAuthentificationAsync(string action)
        {
            // Étape 1 : Demander le nom d'utilisateur
            string nom = await DisplayPromptAsync("Authentification",
                $"Pour {action}, veuillez vous authentifier.\n\nNom d'utilisateur:",
                "OK", "Annuler", "Admin");

            if (string.IsNullOrWhiteSpace(nom))
                return false;

            // Étape 2 : Vérifier si l'utilisateur existe et est admin
            bool estAdmin = await VerifierSiAdminAsync(nom);

            if (!estAdmin)
            {
                await DisplayAlert("Accès refusé",
                    "Seuls les administrateurs peuvent effectuer cette action.", "OK");
                return false;
            }

            // Étape 3 : Demander le mot de passe
            string motDePasse = await DisplayPromptAsync("Mot de passe",
                $"Mot de passe pour {nom}:",
                "OK", "Annuler", "",
                -1, Keyboard.Numeric, "");

            if (string.IsNullOrWhiteSpace(motDePasse))
                return false;

            // Étape 4 : Vérifier le mot de passe
            bool motDePasseValide = await VerifierMotDePasseAsync(nom, motDePasse);

            if (!motDePasseValide)
            {
                await DisplayAlert("Authentification échouée",
                    "Mot de passe incorrect.", "OK");
                return false;
            }

            await DisplayAlert("Authentification réussie",
                $"Bienvenue {nom} !", "Continuer");
            return true;
        }

        // Vérifier si l'utilisateur est administrateur
        private async Task<bool> VerifierSiAdminAsync(string nom)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT COUNT(*) FROM Utilisateur 
                        WHERE LOWER(TRIM(Nom)) = LOWER(TRIM(@Nom)) 
                        AND LOWER(TRIM(Role)) = 'administrateur'";

                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nom", nom);
                        var count = (long?)await cmd.ExecuteScalarAsync();
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // Vérifier le mot de passe
        private async Task<bool> VerifierMotDePasseAsync(string nom, string motDePasse)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT COUNT(*) FROM Utilisateur 
                        WHERE LOWER(TRIM(Nom)) = LOWER(TRIM(@Nom)) 
                        AND Password = @Password";

                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nom", nom);
                        cmd.Parameters.AddWithValue("@Password", motDePasse);
                        var count = (long?)await cmd.ExecuteScalarAsync();
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        // Afficher les informations de la base de données
        private async void OnAfficherCheminBDClicked(object sender, EventArgs e)
        {
            try
            {
                // Charger les statistiques directement
                _totalProduits = await BaseDeDonnee.GetTotalProduitsAsync();
                _totalUtilisateurs = await BaseDeDonnee.GetTotalUtilisateursAsync();

                // Calculer les produits du secteur 3
                int produitsSecteur3 = await CompterProduitsSecteur3Async();

                string message = $"📊 Total Produits : {_totalProduits}\n";
                message += $"👥 Total Utilisateurs : {_totalUtilisateurs}\n";
                message += $"🏷️ Produits Secteur 3 : {produitsSecteur3}";

                await DisplayAlert("Statistiques", message, "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur", $"Impossible de charger les statistiques: {ex.Message}", "OK");
            }
        }
        private async Task<int> CompterProduitsSecteur3Async()
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT COUNT(*) FROM Article WHERE Secteur = 3";
                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        var result = await cmd.ExecuteScalarAsync();
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        private string FormatTailleFichier(long bytes)
        {
            if (bytes < 1024) return $"{bytes} octets";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F2} Ko";
            return $"{bytes / (1024.0 * 1024.0):F2} Mo";
        }

        // Naviguer vers la page À Propos
        private async void OnAProposClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ApproposPage());
        }

        // Rafraîchir les données
        private async void OnRafraichirClicked(object sender, EventArgs e)
        {
            await ChargerStatistiquesAsync();
            await DisplayAlert("Rafraîchissement", "Les données ont été mises à jour.", "OK");
        }

        // Ouvrir le menu
        private void OnMenuClicked(object sender, EventArgs e)
        {
            Shell.Current.FlyoutIsPresented = !Shell.Current.FlyoutIsPresented;
        }

        // Méthodes supplémentaires pour BaseDeDonnee
        private async Task<Dictionary<string, int>> GetStatistiquesAvanceesAsync()
        {
            var stats = new Dictionary<string, int>();

            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Compter les produits par secteur
                    for (int i = 1; i <= 5; i++)
                    {
                        string sql = "SELECT COUNT(*) FROM Article WHERE Secteur = @Secteur";
                        using (var cmd = new SqliteCommand(sql, connection))
                        {
                            cmd.Parameters.AddWithValue("@Secteur", i);
                            var result = await cmd.ExecuteScalarAsync();
                            stats[$"Secteur{i}"] = Convert.ToInt32(result);
                        }
                    }

                    // Compter les utilisateurs par rôle
                    string sqlAdmins = "SELECT COUNT(*) FROM Utilisateur WHERE Role = 'Administrateur'";
                    using (var cmd = new SqliteCommand(sqlAdmins, connection))
                    {
                        stats["Admins"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }

                    string sqlUsers = "SELECT COUNT(*) FROM Utilisateur WHERE Role = 'Utilisateur'";
                    using (var cmd = new SqliteCommand(sqlUsers, connection))
                    {
                        stats["SimpleUsers"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }
            }
            catch
            {
                // Valeurs par défaut
                for (int i = 1; i <= 5; i++)
                {
                    stats[$"Secteur{i}"] = 0;
                }
                stats["Admins"] = 0;
                stats["SimpleUsers"] = 0;
            }

            return stats;
        }
    }
}