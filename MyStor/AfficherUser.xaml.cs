using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.Maui.Controls;

namespace MyStor
{
    public partial class AfficherUser : ContentPage
    {
        private ObservableCollection<UserModel> _allUsers = new ObservableCollection<UserModel>();
        private ObservableCollection<UserModel> _filteredUsers = new ObservableCollection<UserModel>();

        public AfficherUser()
        {
            InitializeComponent();
            LoadUsersAsync();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadUsersAsync();
        }

        private async void LoadUsersAsync()
        {
            try
            {
                RefreshViewUsers.IsRefreshing = true;

                _allUsers.Clear();
                _filteredUsers.Clear();

                var users = await GetAllUsersAsync();

                foreach (var user in users)
                {
                    _allUsers.Add(user);
                    _filteredUsers.Add(user);
                }

                CollectionViewUsers.ItemsSource = _filteredUsers;
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur", $"Erreur lors du chargement: {ex.Message}", "OK");
            }
            finally
            {
                RefreshViewUsers.IsRefreshing = false;
            }
        }

        private async Task<List<UserModel>> GetAllUsersAsync()
        {
            var users = new List<UserModel>();

            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        SELECT Id, Nom, Postnom, Prenom, Role, Password, Sexe 
                        FROM Utilisateur 
                        ORDER BY Nom, Postnom";

                    using (var cmd = new SqliteCommand(sql, connection))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var user = new UserModel
                            {
                                Id = reader.GetInt32(0),
                                Nom = reader.GetString(1),
                                Postnom = reader.GetString(2),
                                Prenom = reader.GetString(3),
                                Role = reader.GetString(4),
                                Password = reader.GetString(5),
                                Sexe = reader.GetString(6)
                            };

                            users.Add(user);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur récupération utilisateurs: {ex.Message}");
            }

            return users;
        }

        private void OnRechercheChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = EntryRecherche.Text?.Trim()?.ToLower() ?? "";

            _filteredUsers.Clear();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                foreach (var user in _allUsers)
                {
                    _filteredUsers.Add(user);
                }
            }
            else
            {
                foreach (var user in _allUsers)
                {
                    if (user.Nom.ToLower().Contains(searchText) ||
                        user.Postnom.ToLower().Contains(searchText) ||
                        user.Prenom.ToLower().Contains(searchText) ||
                        user.Role.ToLower().Contains(searchText) ||
                        user.Sexe.ToLower().Contains(searchText))
                    {
                        _filteredUsers.Add(user);
                    }
                }
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var total = _allUsers.Count;
                var admins = _allUsers.Count(u => u.Role == "Administrateur");
                var users = _allUsers.Count(u => u.Role == "Utilisateur");

                LabelTotalUsers.Text = total.ToString();
                LabelAdmins.Text = admins.ToString();
                LabelUsers.Text = users.ToString();
            }
            catch
            {
                LabelTotalUsers.Text = "0";
                LabelAdmins.Text = "0";
                LabelUsers.Text = "0";
            }
        }

        private async void OnAjouterUserClicked(object sender, EventArgs e)
        {
            // Authentification avant d'ouvrir le formulaire d'ajout
            var isAdmin = await VerifierAdminAsync("Ajouter un utilisateur");
            if (!isAdmin)
                return;

            await Navigation.PushAsync(new AjouterUser());
        }

        private async void OnModifierClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is UserModel user)
            {
                // Authentification avant modification
                var isAdmin = await VerifierAdminAsync("Modifier un utilisateur");
                if (!isAdmin)
                    return;

                // Afficher la boîte de dialogue de modification
                await AfficherModificationUserAsync(user);
            }
        }

        private async Task AfficherModificationUserAsync(UserModel user)
        {
            try
            {
                // Étape 1: Nom
                var nouveauNom = await DisplayPromptAsync(
                    "Modifier le Nom",
                    "Nouveau nom (min. 3 caractères, lettres seulement):",
                    "OK",
                    "Annuler",
                    user.Nom,
                    50);

                if (string.IsNullOrWhiteSpace(nouveauNom))
                    return;

                if (nouveauNom.Length < 3)
                {
                    await DisplayAlert("Erreur", "Le nom doit avoir au moins 3 caractères", "OK");
                    return;
                }

                if (!Regex.IsMatch(nouveauNom, @"^[a-zA-ZÀ-ÿ\s\-']+$"))
                {
                    await DisplayAlert("Erreur", "Le nom ne doit contenir que des lettres", "OK");
                    return;
                }

                // Vérifier doublon (sauf si c'est le même nom)
                if (nouveauNom != user.Nom && await VerifierDoublonNomAsync(nouveauNom))
                {
                    await DisplayAlert("Doublon", "Ce nom existe déjà", "OK");
                    return;
                }

                // Étape 2: Postnom
                var nouveauPostnom = await DisplayPromptAsync(
                    "Modifier le Postnom",
                    "Nouveau postnom (min. 3 caractères, lettres seulement):",
                    "OK",
                    "Annuler",
                    user.Postnom,
                    50);

                if (string.IsNullOrWhiteSpace(nouveauPostnom))
                    return;

                if (nouveauPostnom.Length < 3)
                {
                    await DisplayAlert("Erreur", "Le postnom doit avoir au moins 3 caractères", "OK");
                    return;
                }

                if (!Regex.IsMatch(nouveauPostnom, @"^[a-zA-ZÀ-ÿ\s\-']+$"))
                {
                    await DisplayAlert("Erreur", "Le postnom ne doit contenir que des lettres", "OK");
                    return;
                }

                // Étape 3: Prénom (optionnel)
                var currentPrenom = user.Prenom == "-" ? "" : user.Prenom;
                var nouveauPrenom = await DisplayPromptAsync(
                    "Modifier le Prénom",
                    "Nouveau prénom (optionnel):",
                    "OK",
                    "Passer",
                    currentPrenom,
                    50);

                var prenomFinal = string.IsNullOrWhiteSpace(nouveauPrenom) ? "-" : nouveauPrenom.Trim();

                // Étape 4: Rôle
                var roleOptions = new[] { "Utilisateur", "Administrateur" };
                var nouveauRole = await DisplayActionSheet(
                    "Sélectionner le rôle:",
                    "Annuler",
                    null,
                    roleOptions);

                if (nouveauRole == "Annuler" || string.IsNullOrWhiteSpace(nouveauRole))
                    return;

                // Vérifier la limite d'administrateurs si on veut passer en admin
                if (nouveauRole == "Administrateur" && user.Role != "Administrateur")
                {
                    var adminCount = await GetAdminCountAsync();
                    if (adminCount >= 1)
                    {
                        await DisplayAlert("Limitation",
                            "Un administrateur existe déjà. Vous ne pouvez pas en créer un autre.",
                            "OK");
                        nouveauRole = "Utilisateur"; // Forcer Utilisateur
                    }
                }

                // Étape 5: Sexe
                var sexeOptions = new[] { "M", "F" };
                var nouveauSexe = await DisplayActionSheet(
                    "Sélectionner le sexe:",
                    "Annuler",
                    null,
                    sexeOptions);

                if (nouveauSexe == "Annuler" || string.IsNullOrWhiteSpace(nouveauSexe))
                    return;

                // Étape 6: Mot de passe
                var nouveauPassword = await DisplayPromptAsync(
                    "Modifier le Mot de passe",
                    "Nouveau mot de passe (6 chiffres minimum):",
                    "OK",
                    "Conserver l'ancien",
                    "",
                    20,
                    Keyboard.Numeric);

                string passwordFinal;
                if (string.IsNullOrWhiteSpace(nouveauPassword))
                {
                    // Conserver l'ancien mot de passe
                    passwordFinal = user.Password;
                }
                else
                {
                    // Valider le nouveau mot de passe
                    if (nouveauPassword.Length < 6)
                    {
                        await DisplayAlert("Erreur", "Le mot de passe doit avoir au moins 6 chiffres", "OK");
                        return;
                    }

                    if (!Regex.IsMatch(nouveauPassword, @"^\d+$"))
                    {
                        await DisplayAlert("Erreur", "Le mot de passe ne doit contenir que des chiffres", "OK");
                        return;
                    }

                    if (nouveauPassword == "123456")
                    {
                        await DisplayAlert("Erreur", "Mot de passe trop simple", "OK");
                        return;
                    }

                    if (nouveauPassword == "000000" || nouveauPassword == "111111" || nouveauPassword == "222222" ||
                        nouveauPassword == "333333" || nouveauPassword == "444444" || nouveauPassword == "555555" ||
                        nouveauPassword == "666666" || nouveauPassword == "777777" || nouveauPassword == "888888" ||
                        nouveauPassword == "999999")
                    {
                        await DisplayAlert("Erreur", "Mot de passe trop prévisible", "OK");
                        return;
                    }

                    // Confirmation du mot de passe
                    var confirmPassword = await DisplayPromptAsync(
                        "Confirmer le Mot de passe",
                        "Confirmez le nouveau mot de passe:",
                        "OK",
                        "Annuler",
                        "",
                        20,
                        Keyboard.Numeric);

                    if (confirmPassword != nouveauPassword)
                    {
                        await DisplayAlert("Erreur", "Les mots de passe ne correspondent pas", "OK");
                        return;
                    }

                    passwordFinal = nouveauPassword;
                }

                // Confirmation finale
                var confirmation = await DisplayAlert(
                    "Confirmer la modification",
                    $"Voulez-vous modifier cet utilisateur ?\n\n" +
                    $"Nom: {nouveauNom}\n" +
                    $"Postnom: {nouveauPostnom}\n" +
                    $"Prénom: {prenomFinal}\n" +
                    $"Rôle: {nouveauRole}\n" +
                    $"Sexe: {nouveauSexe}\n" +
                    $"Mot de passe: {(!string.IsNullOrEmpty(nouveauPassword) ? "Modifié" : "Conservé")}",
                    "Oui, modifier",
                    "Non, annuler");

                if (confirmation)
                {
                    await MettreAJourUtilisateurAsync(user.Id, new UserModel
                    {
                        Nom = nouveauNom.Trim(),
                        Postnom = nouveauPostnom.Trim(),
                        Prenom = prenomFinal,
                        Role = nouveauRole,
                        Sexe = nouveauSexe,
                        Password = passwordFinal
                    });
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur",
                    $"Erreur lors de la modification: {ex.Message}", "OK");
            }
        }

        private async Task MettreAJourUtilisateurAsync(int id, UserModel nouveauUser)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        UPDATE Utilisateur 
                        SET Nom = @Nom, 
                            Postnom = @Postnom, 
                            Prenom = @Prenom, 
                            Role = @Role, 
                            Password = @Password, 
                            Sexe = @Sexe
                        WHERE Id = @Id";

                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@Nom", nouveauUser.Nom);
                        cmd.Parameters.AddWithValue("@Postnom", nouveauUser.Postnom);
                        cmd.Parameters.AddWithValue("@Prenom", nouveauUser.Prenom);
                        cmd.Parameters.AddWithValue("@Role", nouveauUser.Role);
                        cmd.Parameters.AddWithValue("@Password", nouveauUser.Password);
                        cmd.Parameters.AddWithValue("@Sexe", nouveauUser.Sexe);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                await Task.Run(() => LoadUsersAsync());
                await DisplayAlert("Succès",
                    "Utilisateur modifié avec succès", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur",
                    $"Impossible de modifier l'utilisateur: {ex.Message}", "OK");
            }
        }

        private async Task<int> GetAdminCountAsync()
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"SELECT COUNT(*) FROM Utilisateur 
                                   WHERE LOWER(TRIM(Role)) = 'administrateur'";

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

        private async Task<bool> VerifierDoublonNomAsync(string nom)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"SELECT COUNT(*) FROM Utilisateur 
                                   WHERE LOWER(TRIM(Nom)) = LOWER(TRIM(@Nom))";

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

        private async Task<bool> VerifierAdminAsync(string action)
        {
            try
            {
                // Étape 1: Demander le nom d'utilisateur
                var nom = await DisplayPromptAsync(
                    $"🔐 Authentification Admin",
                    $"Pour {action}, veuillez vous authentifier.\n\nNom d'utilisateur:",
                    "Continuer",
                    "Annuler",
                    maxLength: 50);

                if (string.IsNullOrWhiteSpace(nom))
                    return false;

                // Vérifier si c'est un admin (insensible à la casse)
                var estAdmin = await VerifierSiAdminAsync(nom);

                if (!estAdmin)
                {
                    await DisplayAlert(
                        "Accès refusé",
                        "Cet utilisateur n'est pas administrateur.",
                        "OK");
                    return false;
                }

                // Étape 2: Demander le mot de passe
                var mdp = await DisplayPromptAsync(
                    "🔒 Mot de passe",
                    "Mot de passe numérique:",
                    "Valider",
                    "Annuler",
                    maxLength: 20,
                    keyboard: Keyboard.Numeric);

                if (string.IsNullOrWhiteSpace(mdp))
                    return false;

                // Vérifier le mot de passe
                var motDePasseCorrect = await VerifierMotDePasseAsync(nom, mdp);

                if (!motDePasseCorrect)
                {
                    await DisplayAlert(
                        "Accès refusé",
                        "Mot de passe incorrect.",
                        "OK");
                    return false;
                }

                await DisplayAlert("Authentification réussie",
                    $"Bienvenue {nom} !", "Continuer");
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> VerifierSiAdminAsync(string nom)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Recherche insensible à la casse
                    string sql = @"SELECT COUNT(*) FROM Utilisateur 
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

        private async Task<bool> VerifierMotDePasseAsync(string nom, string mdp)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"SELECT COUNT(*) FROM Utilisateur 
                                   WHERE LOWER(TRIM(Nom)) = LOWER(TRIM(@Nom)) 
                                   AND Password = @Password 
                                   AND LOWER(TRIM(Role)) = 'administrateur'";

                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nom", nom);
                        cmd.Parameters.AddWithValue("@Password", mdp);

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

        private async void OnSupprimerClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is UserModel user)
            {
                // Authentification avant suppression
                var isAdmin = await VerifierAdminAsync("Supprimer un utilisateur");
                if (!isAdmin)
                    return;

                bool confirm = await DisplayAlert("Confirmation",
                    $"Voulez-vous vraiment supprimer l'utilisateur {user.NomComplet} ?",
                    "Oui", "Non");

                if (confirm)
                {
                    await SupprimerUserAsync(user.Id);
                    LoadUsersAsync();
                }
            }
        }

        private async Task<bool> SupprimerUserAsync(int id)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Vérifier si c'est le dernier administrateur
                    string checkSql = @"
                        SELECT COUNT(*) FROM Utilisateur 
                        WHERE Role = 'Administrateur' AND Id != @Id";

                    using (var checkCmd = new SqliteCommand(checkSql, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Id", id);
                        var adminCount = (long?)await checkCmd.ExecuteScalarAsync();

                        if (adminCount == 0)
                        {
                            // Empêcher la suppression du dernier admin
                            await DisplayAlert("Erreur",
                                "Impossible de supprimer le dernier administrateur du système",
                                "OK");
                            return false;
                        }
                    }

                    // Supprimer l'utilisateur
                    string deleteSql = "DELETE FROM Utilisateur WHERE Id = @Id";
                    using (var deleteCmd = new SqliteCommand(deleteSql, connection))
                    {
                        deleteCmd.Parameters.AddWithValue("@Id", id);
                        var rows = await deleteCmd.ExecuteNonQueryAsync();

                        if (rows > 0)
                        {
                            await DisplayAlert("Succès", "Utilisateur supprimé avec succès", "OK");
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erreur", $"Erreur lors de la suppression: {ex.Message}", "OK");
            }

            return false;
        }

        private async void OnRefreshing(object sender, EventArgs e)
        {
            LoadUsersAsync();
        }
    }

    // Modèle pour les utilisateurs
    public class UserModel
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Postnom { get; set; }
        public string Prenom { get; set; }
        public string Role { get; set; }
        public string Password { get; set; }
        public string Sexe { get; set; }

        public string NomComplet => $"{Nom} {Postnom}";

        public string PrenomDisplay => string.IsNullOrWhiteSpace(Prenom) || Prenom == "-"
            ? ""
            : $"Prénom: {Prenom}";

        public Color RoleColor => Role == "Administrateur"
            ? Color.FromArgb("#FF6B6B") // Rouge pour admin
            : Color.FromArgb("#20B2AA"); // Vert clair pour utilisateur

        public string SexeIcon => Sexe == "M" ? "👨" : "👩";
    }
}