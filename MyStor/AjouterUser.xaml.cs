using Microsoft.Maui.Controls;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace MyStor;

public partial class AjouterUser : ContentPage
{
    private bool _isValidPostnom = false;
    private bool _isValidSexe = false;
    private bool _isValidRole = false;
    private bool _isValidPassword = false;
    private bool _isValidConfirmPassword = false;
    private string _selectedSexe = "";
    private int _adminCount = 0;
    private bool _isValidNom = false;


    public AjouterUser()
    {
        InitializeComponent();
        // Charger le nombre d'administrateurs existants
        _ = ChargerAdminCountAsync();

        // Initialiser le Picker
        PickerRole.SelectedIndex = 0; // "Utilisateur" par défaut

        // Ajouter un ToolbarItem pour les infos
        ToolbarItems.Add(new ToolbarItem
        {
            Text = "ℹ️",
            Command = new Command(async () => await AfficherInfosRolesAsync())
        });
    }

    private async void OnNomChanged(object sender, TextChangedEventArgs e)
    {
        var text = e.NewTextValue?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(text))
        {
            ShowError(LabelNomError, "Le nom est obligatoire");
            _isValidNom = false;
        }
        else if (text.Length < 3)
        {
            ShowError(LabelNomError, "Minimum 3 caractères");
            _isValidNom = false;
        }
        else if (!Regex.IsMatch(text, @"^[a-zA-ZÀ-ÿ\s\-']+$"))
        {
            ShowError(LabelNomError, "Caractères invalides");
            _isValidNom = false;
        }
        else if (await VerifierDoublonNomAsync(text))
        {
            ShowError(LabelNomError, "Ce nom existe déjà");
            _isValidNom = false;
        }
        else
        {
            HideError(LabelNomError);
            _isValidNom = true;
        }

        UpdateAddButton();
    }

    private void OnPostnomChanged(object sender, TextChangedEventArgs e)
    {
        var text = e.NewTextValue?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(text))
        {
            ShowError(LabelPostnomError, "Le postnom est obligatoire");
            _isValidPostnom = false;
        }
        else if (text.Length < 3)
        {
            ShowError(LabelPostnomError, "Minimum 3 caractères");
            _isValidPostnom = false;
        }
        else if (!Regex.IsMatch(text, @"^[a-zA-ZÀ-ÿ\s\-']+$"))
        {
            ShowError(LabelPostnomError, "Caractères invalides");
            _isValidPostnom = false;
        }
        else
        {
            HideError(LabelPostnomError);
            _isValidPostnom = true;
        }

        UpdateAddButton();
    }

    private void OnSexeChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton radioButton && radioButton.IsChecked)
        {
            _selectedSexe = radioButton.Value?.ToString() ?? "";
            HideError(LabelSexeError);
            _isValidSexe = true;
        }
        else if (!string.IsNullOrEmpty(_selectedSexe))
        {
            _isValidSexe = true;
        }
        else
        {
            ShowError(LabelSexeError, "Veuillez sélectionner un sexe");
            _isValidSexe = false;
        }

        UpdateAddButton();
    }

    private async void OnRoleChanged(object sender, EventArgs e)
    {
        if (PickerRole.SelectedIndex == -1)
        {
            ShowError(LabelRoleError, "Veuillez sélectionner un rôle");
            _isValidRole = false;
        }
        else
        {
            var role = PickerRole.SelectedItem?.ToString();

            if (role == "Administrateur")
            {
                // Vérifier si on peut ajouter un autre admin
                if (_adminCount >= 1)
                {
                    ShowError(LabelRoleError, "Un seul administrateur autorisé");
                    PickerRole.SelectedIndex = 0; // Forcer "Utilisateur"
                    _isValidRole = true; // Car "Utilisateur" est valide
                }
                else
                {
                    HideError(LabelRoleError);
                    _isValidRole = true;
                }
            }
            else
            {
                HideError(LabelRoleError);
                _isValidRole = true;
            }
        }

        UpdateAddButton();
    }

    private void OnPasswordChanged(object sender, TextChangedEventArgs e)
    {
        var text = e.NewTextValue?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(text))
        {
            ShowError(LabelPasswordError, "Le mot de passe est obligatoire");
            _isValidPassword = false;
        }
        else if (text.Length < 6)
        {
            ShowError(LabelPasswordError, "Minimum 6 chiffres");
            _isValidPassword = false;
        }
        else if (!Regex.IsMatch(text, @"^\d+$"))
        {
            ShowError(LabelPasswordError, "Uniquement des chiffres");
            _isValidPassword = false;
        }
        else if (text == "123456")
        {
            ShowError(LabelPasswordError, "Mot de passe trop simple");
            _isValidPassword = false;
        }
        else if (text == "000000" || text == "111111" || text == "222222" ||
                 text == "333333" || text == "444444" || text == "555555" ||
                 text == "666666" || text == "777777" || text == "888888" ||
                 text == "999999")
        {
            ShowError(LabelPasswordError, "Mot de passe trop prévisible");
            _isValidPassword = false;
        }
        else
        {
            HideError(LabelPasswordError);
            _isValidPassword = true;
        }

        // Vérifier la confirmation
        ValiderConfirmationPassword();
        UpdateAddButton();
    }

    private void OnConfirmPasswordChanged(object sender, TextChangedEventArgs e)
    {
        ValiderConfirmationPassword();
        UpdateAddButton();
    }

    private void ValiderConfirmationPassword()
    {
        var password = EntryPassword.Text?.Trim() ?? "";
        var confirm = EntryConfirmPassword.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(confirm))
        {
            ShowError(LabelConfirmPasswordError, "Confirmation requise");
            _isValidConfirmPassword = false;
        }
        else if (password != confirm)
        {
            ShowError(LabelConfirmPasswordError, "Les mots de passe ne correspondent pas");
            _isValidConfirmPassword = false;
        }
        else
        {
            HideError(LabelConfirmPasswordError);
            _isValidConfirmPassword = true;
        }
    }

    private void ShowError(Label errorLabel, string message)
    {
        errorLabel.Text = $"⚠️ {message}";
        errorLabel.IsVisible = true;
    }

    private void HideError(Label errorLabel)
    {
        errorLabel.Text = "";
        errorLabel.IsVisible = false;
    }

    private void UpdateAddButton()
    {
        BtnAjouter.IsEnabled = _isValidNom && _isValidPostnom && _isValidSexe &&
                              _isValidRole && _isValidPassword && _isValidConfirmPassword;

        // Animation du bouton
        if (BtnAjouter.IsEnabled)
        {
            BtnAjouter.BackgroundColor = Color.FromArgb("#008080");
            BtnAjouter.ScaleTo(1.05, 100);
        }
        else
        {
            BtnAjouter.BackgroundColor = Color.FromArgb("#CCCCCC");
        }
    }



    private async Task ChargerAdminCountAsync()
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
                    _adminCount = Convert.ToInt32(result);

                    // Mettre à jour le message d'information
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        LabelAdminInfo.Text = _adminCount >= 1
                            ? "⚠️ Un administrateur existe déjà. Nouveaux admins bloqués."
                            : "✅ Vous pouvez créer un administrateur.";
                    });
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur chargement admin: {ex.Message}");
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

    private async Task<bool> VerifierSiPeutAjouterAdminAsync()
    {
        if (PickerRole.SelectedItem?.ToString() != "Administrateur")
            return true;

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
                    var count = (long?)await cmd.ExecuteScalarAsync();
                    return count == 0; // True si aucun admin n'existe
                }
            }
        }
        catch
        {
            return false;
        }
    }



    private async void OnAjouterClicked(object sender, EventArgs e)
    {
        try
        {
            // Désactiver le bouton pendant l'ajout
            BtnAjouter.IsEnabled = false;
            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;

            // Récupérer les valeurs
            var nom = EntryNom.Text?.Trim();
            var postnom = EntryPostnom.Text?.Trim();
            var prenom = EntryPrenom.Text?.Trim();
            var role = PickerRole.SelectedItem?.ToString();
            var password = EntryPassword.Text?.Trim();
            var sexe = _selectedSexe;

            // Validation finale
            if (string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(postnom) ||
                string.IsNullOrWhiteSpace(role) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(sexe))
            {
                await DisplayAlert("Erreur", "Veuillez remplir tous les champs obligatoires", "OK");
                return;
            }

            // Vérifier les doublons une dernière fois
            if (await VerifierDoublonNomAsync(nom))
            {
                await DisplayAlert("Doublon", "Ce nom existe déjà", "OK");
                return;
            }

            // Vérifier si on peut ajouter un admin
            if (role == "Administrateur" && !await VerifierSiPeutAjouterAdminAsync())
            {
                await DisplayAlert("Limitation",
                    "Un administrateur existe déjà. Vous ne pouvez pas en créer un autre.",
                    "OK");
                return;
            }

            // Préparer prénom (optionnel)
            if (string.IsNullOrWhiteSpace(prenom))
            {
                prenom = "-";
            }

            // Insérer dans la base de données
            var success = await InsererUtilisateurAsync(nom, postnom, prenom, role, password, sexe);

            if (success)
            {
                // Animation de succès
                await BtnAjouter.ScaleTo(0.9, 100);
                BtnAjouter.BackgroundColor = Color.FromArgb("#20B2AA");
                BtnAjouter.Text = "✓ Ajouté !";
                await BtnAjouter.ScaleTo(1.1, 200);

                // Afficher message de succès
                LabelMessage.Text = $"✅ Utilisateur '{nom}' ajouté avec succès !";
                LabelMessage.TextColor = Color.FromArgb("#008080");
                LabelMessage.IsVisible = true;

                // Mettre à jour le compte d'admin
                await ChargerAdminCountAsync();

                // Réinitialiser le formulaire après 2 secondes
                await Task.Delay(2000);
                ResetForm();
            }
            else
            {
                await DisplayAlert("Erreur", "Impossible d'ajouter l'utilisateur", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur", $"Une erreur est survenue : {ex.Message}", "OK");
        }
        finally
        {
            BtnAjouter.IsEnabled = true;
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private async Task<bool> InsererUtilisateurAsync(string nom, string postnom, string prenom, string role, string password, string sexe)
    {
        try
        {
            var dbPath = BaseDeDonnee.GetDatabasePath();
            var connectionString = $"Data Source={dbPath};";

            using (var connection = new SqliteConnection(connectionString))
            {
                await connection.OpenAsync();

                string sql = @"
                    INSERT INTO Utilisateur (Nom, Postnom, Prenom, Role, Password, Sexe)
                    VALUES (@Nom, @Postnom, @Prenom, @Role, @Password, @Sexe)";

                using (var cmd = new SqliteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@Nom", nom);
                    cmd.Parameters.AddWithValue("@Postnom", postnom);
                    cmd.Parameters.AddWithValue("@Prenom", prenom);
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Sexe", sexe);

                    var rows = await cmd.ExecuteNonQueryAsync();

                    // Log de l'insertion
                    Console.WriteLine($"👤 Utilisateur inséré: {nom} {postnom}, Rôle: {role}");

                    return rows > 0;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erreur insertion utilisateur: {ex.Message}");
            return false;
        }
    }

    private void ResetForm()
    {
        // Réinitialiser tous les champs
        EntryNom.Text = "";
        EntryPostnom.Text = "";
        EntryPrenom.Text = "";
        EntryPassword.Text = "";
        EntryConfirmPassword.Text = "";

        // Réinitialiser les RadioButtons
        _selectedSexe = "";

        // Réinitialiser le Picker
        PickerRole.SelectedIndex = 0;

        // Réinitialiser les états de validation
        _isValidNom = _isValidPostnom = _isValidSexe =
                     _isValidRole = _isValidPassword = _isValidConfirmPassword = false;
        UpdateAddButton();

        // Cacher le message
        LabelMessage.IsVisible = false;
        BtnAjouter.Text = "Ajouter";
        BtnAjouter.BackgroundColor = Color.FromArgb("#008080");

        // Remettre le focus sur le premier champ
        EntryNom.Focus();
    }

    private async void OnAnnulerClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Annuler",
            "Voulez-vous vraiment annuler ? Toutes les données seront perdues.",
            "Oui", "Non");

        if (confirm)
        {
            await Navigation.PopAsync();
        }
    }



    private async Task AfficherInfosRolesAsync()
    {
        string infos = @"📋 INFORMATIONS SUR LES RÔLES :

• ADMINISTRATEUR :
  - Accès complet à toutes les fonctionnalités
  - Peut modifier/supprimer les produits
  - Gère les autres utilisateurs
  - ❗ UN SEUL ADMINISTRATEUR AUTORISÉ

• UTILISATEUR :
  - Consultation des produits uniquement
  - Pas de modification/suppression
  - Pas d'accès aux paramètres système

⚠️ RÈGLES DE SÉCURITÉ :
  - Mot de passe : 6 chiffres minimum
  - Pas de séquences simples (123456, 000000)
  - Pas de répétitions (111111, 222222)
  - Changement recommandé tous les 3 mois";

        await DisplayAlert("Informations Rôles", infos, "Compris");
    }

    private async Task AfficherConseilsSecuriteAsync()
    {
        string conseils = @"🔒 CONSEILS DE SÉCURITÉ :

1. MOT DE PASSE FORT :
   - Minimum 6 chiffres
   - Évitez les dates de naissance
   - Pas de séquences simples
   - Changez régulièrement

2. NOM D'UTILISATEUR :
   - Unique dans le système
   - Minimum 3 caractères
   - Pas d'espaces spéciaux

3. RÔLE ADMINISTRATEUR :
   - Confiez-le à des personnes de confiance
   - Un seul admin par système
   - Mot de passe complexe obligatoire

4. CONFIDENTIALITÉ :
   - Ne partagez pas vos identifiants
   - Verrouillez votre session
   - Déconnectez-vous après utilisation";

        await DisplayAlert("Conseils de Sécurité", conseils, "Merci");
    }



    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Animation d'entrée
        AnimateForm();

        // Afficher les conseils de sécurité (première fois)
        var hasSeenTips = Preferences.Get("HasSeenSecurityTips", false);
        if (!hasSeenTips)
        {
            _ = AfficherConseilsSecuriteAsync();
            Preferences.Set("HasSeenSecurityTips", true);
        }
    }

    private async void AnimateForm()
    {
        // Animation d'apparition des éléments
        await Task.Delay(300);

        // Faire apparaître les éléments un par un
        var elements = new VisualElement[]
        {
                EntryNom, EntryPostnom, EntryPrenom, EntryPassword, EntryConfirmPassword
        };

        foreach (var element in elements)
        {
            element.Opacity = 0;
            element.TranslationY = 20;
        }

        foreach (var element in elements)
        {
            await element.FadeTo(1, 300);
            await element.TranslateTo(0, 0, 300, Easing.SpringOut);
            await Task.Delay(50);
        }
    }

    // Méthode pour vérifier la force du mot de passe
    private int GetPasswordStrength(string password)
    {
        if (string.IsNullOrEmpty(password)) return 0;

        int strength = 0;

        // Longueur
        if (password.Length >= 8) strength++;
        if (password.Length >= 10) strength++;

        // Variété
        if (Regex.IsMatch(password, @"\d")) strength++; // Chiffres
        if (Regex.IsMatch(password, @"[a-z]")) strength++; // Minuscules
        if (Regex.IsMatch(password, @"[A-Z]")) strength++; // Majuscules

        // Pas de séquences simples
        var simplePatterns = new[]
        {
                "123456", "000000", "111111", "222222", "333333",
                "444444", "555555", "666666", "777777", "888888", "999999",
                "654321", "123123", "121212", "112233", "223344"
            };

        if (!simplePatterns.Contains(password)) strength++;

        return Math.Min(strength, 5); // Maximum 5 étoiles
    }
}
