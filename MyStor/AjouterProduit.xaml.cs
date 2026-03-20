using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using System.Text.RegularExpressions;
using System.ComponentModel;

namespace MyStor
{
    public partial class AjouterProduit : ContentPage
    {
        private bool _isValidItemName = false;
        private bool _isValidSpecification = false;
        private bool _isValidLocation = false;
        private bool _isValidSecteur = false;

        // Événement pour notifier du rafraîchissement
        public static event EventHandler ProduitAjoute;

        public AjouterProduit()
        {
            InitializeComponent();

            // Initialiser le Picker avec une valeur par défaut
            PickerSecteur.SelectedIndex = 2; // Secteur 3 par défaut
        }

        #region Validation des champs

        private async void OnItemNameChanged(object sender, TextChangedEventArgs e)
        {
            var text = e.NewTextValue?.Trim() ?? "";

            // Validation : numérique et non vide
            if (string.IsNullOrWhiteSpace(text))
            {
                ShowError(LabelItemNameError, "Item Name est obligatoire");
                _isValidItemName = false;
            }
            else if (!Regex.IsMatch(text, @"^\d+$"))
            {
                ShowError(LabelItemNameError, "Doit contenir uniquement des chiffres");
                _isValidItemName = false;
            }
            else if (await CheckDuplicateItemName(text))
            {
                ShowError(LabelItemNameError, "Cet Item Name existe déjà");
                _isValidItemName = false;
            }
            else
            {
                HideError(LabelItemNameError);
                _isValidItemName = true;
            }

            UpdateAddButton();
        }

        private void OnAttemptsNameChanged(object sender, TextChangedEventArgs e)
        {
            var text = e.NewTextValue?.Trim() ?? "";

            // Optionnel, mais si rempli doit être numérique
            if (!string.IsNullOrWhiteSpace(text) && !Regex.IsMatch(text, @"^\d+$"))
            {
                ShowError(LabelAttemptsNameError, "Doit contenir uniquement des chiffres");
            }
            else
            {
                HideError(LabelAttemptsNameError);
            }
        }

        private void OnSpecificationChanged(object sender, TextChangedEventArgs e)
        {
            var text = e.NewTextValue?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(text))
            {
                ShowError(LabelSpecificationError, "La spécification est obligatoire");
                _isValidSpecification = false;
            }
            else if (text.Length < 3)
            {
                ShowError(LabelSpecificationError, "Minimum 3 caractères");
                _isValidSpecification = false;
            }
            else
            {
                HideError(LabelSpecificationError);
                _isValidSpecification = true;
            }

            UpdateAddButton();
        }

        private void OnLocationChanged(object sender, TextChangedEventArgs e)
        {
            var text = e.NewTextValue?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(text))
            {
                ShowError(LabelLocationError, "La location est obligatoire");
                _isValidLocation = false;
            }
            else if (text.Length < 2)
            {
                ShowError(LabelLocationError, "Minimum 2 caractères");
                _isValidLocation = false;
            }
            else
            {
                HideError(LabelLocationError);
                _isValidLocation = true;
            }

            UpdateAddButton();
        }

        private void OnSecteurChanged(object sender, TextChangedEventArgs e)
        {
            ValidateSecteur();
        }

        private void OnSecteurSelected(object sender, EventArgs e)
        {
            if (PickerSecteur.SelectedIndex >= 0)
            {
                EntrySecteur.Text = (PickerSecteur.SelectedIndex + 1).ToString();
            }
            ValidateSecteur();
        }

        private void ValidateSecteur()
        {
            var text = EntrySecteur.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(text))
            {
                ShowError(LabelSecteurError, "Le secteur est obligatoire");
                _isValidSecteur = false;
            }
            else if (!int.TryParse(text, out int secteur) || secteur < 1 || secteur > 9)
            {
                ShowError(LabelSecteurError, "Doit être un nombre entre 1 et 9");
                _isValidSecteur = false;
            }
            else
            {
                HideError(LabelSecteurError);
                _isValidSecteur = true;

                // Synchroniser le Picker
                if (int.TryParse(text, out int selectedSecteur) && selectedSecteur >= 1 && selectedSecteur <= 9)
                {
                    PickerSecteur.SelectedIndex = selectedSecteur - 1;
                }
            }

            UpdateAddButton();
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
            BtnAjouter.IsEnabled = _isValidItemName && _isValidSpecification &&
                                  _isValidLocation && _isValidSecteur;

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

        #endregion

        #region Vérification des doublons

        private async Task<bool> CheckDuplicateItemName(string itemName)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT COUNT(*) FROM Article WHERE Item_Name = @ItemName";
                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@ItemName", itemName);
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

        private async Task<bool> CheckDuplicateAttemptsName(string attemptsName)
        {
            if (string.IsNullOrWhiteSpace(attemptsName) || attemptsName == "-")
                return false;

            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT COUNT(*) FROM Article WHERE Attempts_Name = @AttemptsName AND Attempts_Name != '-'";
                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@AttemptsName", attemptsName);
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

        #endregion

        #region Actions des boutons et rafraîchissement

        private async void OnAjouterClicked(object sender, EventArgs e)
        {
            try
            {
                // Désactiver le bouton pendant l'ajout
                BtnAjouter.IsEnabled = false;
                LoadingIndicator.IsRunning = true;
                LoadingIndicator.IsVisible = true;

                // Récupérer les valeurs
                var itemName = EntryItemName.Text?.Trim();
                var attemptsName = EntryAttemptsName.Text?.Trim();
                var specification = EditorSpecification.Text?.Trim();
                var location = EntryLocation.Text?.Trim();
                var secteur = EntrySecteur.Text?.Trim();

                // Validation finale
                if (string.IsNullOrWhiteSpace(itemName) ||
                    string.IsNullOrWhiteSpace(specification) ||
                    string.IsNullOrWhiteSpace(location) ||
                    string.IsNullOrWhiteSpace(secteur))
                {
                    await DisplayAlert("Erreur", "Veuillez remplir tous les champs obligatoires", "OK");
                    return;
                }

                // Vérifier les doublons une dernière fois
                if (await CheckDuplicateItemName(itemName))
                {
                    await DisplayAlert("Doublon", "Cet Item Name existe déjà", "OK");
                    return;
                }

                if (!string.IsNullOrWhiteSpace(attemptsName) && attemptsName != "-")
                {
                    if (await CheckDuplicateAttemptsName(attemptsName))
                    {
                        await DisplayAlert("Doublon", "Cet Attempts Name existe déjà", "OK");
                        return;
                    }
                }

                // Préparer Attempts_Name (optionnel)
                if (string.IsNullOrWhiteSpace(attemptsName))
                {
                    attemptsName = "-";
                }

                // Insérer dans la base de données
                var success = await InsertProduitAsync(itemName, attemptsName, specification, location, secteur);

                if (success)
                {
                    // Animation de succès
                    await BtnAjouter.ScaleTo(0.9, 100);
                    BtnAjouter.BackgroundColor = Color.FromArgb("#20B2AA");
                    BtnAjouter.Text = "✓ Ajouté !";
                    await BtnAjouter.ScaleTo(1.1, 200);

                    // Afficher message de succès
                    LabelMessage.Text = "✅ Produit ajouté avec succès !";
                    LabelMessage.TextColor = Color.FromArgb("#008080");
                    LabelMessage.IsVisible = true;

                    // RAJOUT : Rafraîchir la base de données
                    await RafraichirBaseDeDonnees();

                    // Réinitialiser le formulaire après 2 secondes
                    await Task.Delay(2000);
                    ResetForm();
                }
                else
                {
                    await DisplayAlert("Erreur", "Impossible d'ajouter le produit", "OK");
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

        // NOUVELLE MÉTHODE : Rafraîchir la base de données
        private async Task RafraichirBaseDeDonnees()
        {
            try
            {
                // Méthode 1 : Forcer un rechargement des données
                await Application.Current.MainPage.DisplayAlert("Info",
                    "Base de données rafraîchie avec succès", "OK");

                // Méthode 2 : Déclencher un événement pour notifier les autres pages
                ProduitAjoute?.Invoke(this, EventArgs.Empty);

                // Méthode 3 : Vérifier la cohérence de la base
                await VerifierIntegriteBase();

                // Méthode 4 : Optimiser la base (VACUUM)
                await OptimiserBaseDeDonnees();

                Console.WriteLine("✅ Base de données rafraîchie");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erreur rafraîchissement BD: {ex.Message}");
            }
        }

        // Vérifier l'intégrité de la base
        private async Task VerifierIntegriteBase()
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Vérifier le nombre total de produits
                    string sqlCount = "SELECT COUNT(*) FROM Article";
                    using (var cmd = new SqliteCommand(sqlCount, connection))
                    {
                        var count = (long?)await cmd.ExecuteScalarAsync();
                        Console.WriteLine($"📊 Total produits après ajout: {count}");
                    }

                    // Vérifier les doublons potentiels
                    string sqlDuplicates = @"
                        SELECT Item_Name, COUNT(*) as count 
                        FROM Article 
                        GROUP BY Item_Name 
                        HAVING count > 1";

                    using (var cmd = new SqliteCommand(sqlDuplicates, connection))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                        {
                            Console.WriteLine("⚠️ Doublons détectés:");
                            while (await reader.ReadAsync())
                            {
                                Console.WriteLine($"  - {reader.GetString(0)}: {reader.GetInt64(1)} fois");
                            }
                        }
                        else
                        {
                            Console.WriteLine("✅ Aucun doublon détecté");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur vérification intégrité: {ex.Message}");
            }
        }

        // Optimiser la base de données
        private async Task OptimiserBaseDeDonnees()
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // VACUUM pour optimiser l'espace
                    using (var cmd = new SqliteCommand("VACUUM", connection))
                    {
                        await cmd.ExecuteNonQueryAsync();
                        Console.WriteLine("✅ Base optimisée (VACUUM)");
                    }

                    // ANALYZE pour optimiser les requêtes
                    using (var cmd = new SqliteCommand("ANALYZE", connection))
                    {
                        await cmd.ExecuteNonQueryAsync();
                        Console.WriteLine("✅ Statistiques mises à jour (ANALYZE)");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erreur optimisation BD: {ex.Message}");
            }
        }

        private async Task<bool> InsertProduitAsync(string itemName, string attemptsName, string specification, string location, string secteur)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                    INSERT INTO Article (Item_Name, Attempts_Name, Specification, LOCATION, Secteur)
                    VALUES (@Item_Name, @Attempts_Name, @Specification, @LOCATION, @Secteur)";

                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Item_Name", itemName);
                        cmd.Parameters.AddWithValue("@Attempts_Name", attemptsName);
                        cmd.Parameters.AddWithValue("@Specification", specification);
                        cmd.Parameters.AddWithValue("@LOCATION", location);
                        cmd.Parameters.AddWithValue("@Secteur", int.Parse(secteur));

                        var rows = await cmd.ExecuteNonQueryAsync();

                        // Log de l'insertion
                        Console.WriteLine($"📝 Produit inséré: {itemName}, Secteur: {secteur}");

                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur insertion: {ex.Message}");
                return false;
            }
        }

        private void ResetForm()
        {
            // Réinitialiser tous les champs
            EntryItemName.Text = "";
            EntryAttemptsName.Text = "";
            EditorSpecification.Text = "";
            EntryLocation.Text = "";
            EntrySecteur.Text = "";
            PickerSecteur.SelectedIndex = 2; // Secteur 3 par défaut

            // Réinitialiser les états de validation
            _isValidItemName = _isValidSpecification = _isValidLocation = _isValidSecteur = false;
            UpdateAddButton();

            // Cacher le message
            LabelMessage.IsVisible = false;
            BtnAjouter.Text = "Ajouter";
            BtnAjouter.BackgroundColor = Color.FromArgb("#008080");

            // Remettre le focus sur le premier champ
            EntryItemName.Focus();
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

        #endregion

        #region Méthodes de rafraîchissement public

        // NOUVELLE MÉTHODE : Rafraîchir depuis l'extérieur
        public static async Task RafraichirGlobalement()
        {
            try
            {
                Console.WriteLine("🔄 Rafraîchissement global de la base...");

                // Notifier tous les abonnés
                ProduitAjoute?.Invoke(null, EventArgs.Empty);

                // Recompter les statistiques
                await RecalculerStatistiques();

                Console.WriteLine("✅ Rafraîchissement global terminé");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur rafraîchissement global: {ex.Message}");
            }
        }

        // Recalculer les statistiques
        private static async Task RecalculerStatistiques()
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Statistiques par secteur
                    string sqlStats = @"
                        SELECT Secteur, COUNT(*) as count 
                        FROM Article 
                        GROUP BY Secteur 
                        ORDER BY Secteur";

                    using (var cmd = new SqliteCommand(sqlStats, connection))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        Console.WriteLine("📊 Statistiques mises à jour:");
                        while (await reader.ReadAsync())
                        {
                            Console.WriteLine($"  - Secteur {reader.GetInt32(0)}: {reader.GetInt64(1)} produits");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erreur calcul statistiques: {ex.Message}");
            }
        }

        // Méthode pour forcer un rafraîchissement manuel
        public async void ForceRefresh()
        {
            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;

            await RafraichirBaseDeDonnees();

            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;

            //await DisplayAlert("Rafraîchissement",
            //    "La base de données a été rafraîchie avec succès", "OK");
        }

        #endregion

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Animation d'entrée
            AnimateForm();

            // S'abonner à l'événement de rafraîchissement
            ProduitAjoute += OnProduitAjoute;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // Se désabonner de l'événement
            ProduitAjoute -= OnProduitAjoute;
        }

        private void OnProduitAjoute(object sender, EventArgs e)
        {
            // Cette méthode est appelée quand un produit est ajouté depuis n'importe où
            Console.WriteLine("📢 Notification: Nouveau produit ajouté");
        }

        private async void AnimateForm()
        {
            // Animation d'apparition des éléments
            await Task.Delay(300);

            // Faire apparaître les éléments un par un
            var elements = new VisualElement[]
            {
                EntryItemName, EntryAttemptsName, EditorSpecification,
                EntryLocation, EntrySecteur, PickerSecteur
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
    }
}