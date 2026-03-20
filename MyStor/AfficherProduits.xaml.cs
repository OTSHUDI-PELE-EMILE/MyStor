using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace MyStor
{
    public partial class AfficherProduits : ContentPage
    {
        public AfficherProduits()
        {
            InitializeComponent();
            BindingContext = new ProduitsViewModel();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            AjouterProduit.ProduitAjoute += OnProduitAjoute;

            if (BindingContext is ProduitsViewModel viewModel)
            {
                _ = viewModel.ChargerProduitsAsync();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            AjouterProduit.ProduitAjoute -= OnProduitAjoute;
        }

        private async void OnProduitAjoute(object sender, EventArgs e)
        {
            if (BindingContext is ProduitsViewModel viewModel)
            {
                await viewModel.ChargerProduitsAsync();
            }
        }
    }

    public class Produit
    {
        public int Id { get; set; }
        public string Item_Name { get; set; }
        public string Attempts_Name { get; set; }
        public string Specification { get; set; }
        public string LOCATION { get; set; }
        public int Secteur { get; set; }

        public Color AttemptsColor =>
            string.IsNullOrWhiteSpace(Attempts_Name) || Attempts_Name == "-"
            ? Color.FromArgb("#999999")
            : Color.FromArgb("#20B2AA");
    }

    public class ProduitsViewModel : BindableObject
    {
        private ObservableCollection<Produit> _produits;
        private ObservableCollection<Produit> _produitsFiltres;
        private string _rechercheText;
        private bool _isRefreshing;
        private int _totalProduits;
        private int _produitsFiltresCount;
        private int _secteur3Count;
        private string _emptyViewMessage = "Aucun produit trouvé";

        private CancellationTokenSource _rechercheCts;

        public ObservableCollection<Produit> Produits
        {
            get => _produits;
            set
            {
                _produits = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Produit> ProduitsFiltres
        {
            get => _produitsFiltres;
            set
            {
                _produitsFiltres = value;
                OnPropertyChanged();
            }
        }

        public string RechercheText
        {
            get => _rechercheText;
            set
            {
                if (_rechercheText != value)
                {
                    _rechercheText = value;
                    OnPropertyChanged();

                    // Recherche dynamique avec délai intelligent
                    _ = RechercherAvecDelaiAsync();
                }
            }
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set
            {
                _isRefreshing = value;
                OnPropertyChanged();
            }
        }

        public int TotalProduits
        {
            get => _totalProduits;
            set
            {
                _totalProduits = value;
                OnPropertyChanged();
            }
        }

        public int ProduitsFiltresCount
        {
            get => _produitsFiltresCount;
            set
            {
                _produitsFiltresCount = value;
                OnPropertyChanged();
            }
        }

        public int Secteur3Count
        {
            get => _secteur3Count;
            set
            {
                _secteur3Count = value;
                OnPropertyChanged();
            }
        }

        public string EmptyViewMessage
        {
            get => _emptyViewMessage;
            set
            {
                _emptyViewMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand RafraichirCommand { get; }
        public ICommand AjouterProduitCommand { get; }
        public ICommand ModifierProduitCommand { get; }
        public ICommand SupprimerProduitCommand { get; }
        public ICommand EffacerRechercheCommand { get; }

        public ProduitsViewModel()
        {
            Produits = new ObservableCollection<Produit>();
            ProduitsFiltres = new ObservableCollection<Produit>();

            RafraichirCommand = new Command(async () => await RafraichirAsync());
            AjouterProduitCommand = new Command(async () => await AjouterProduitAsync());
            ModifierProduitCommand = new Command<Produit>(async (produit) => await ModifierProduitAsync(produit));
            SupprimerProduitCommand = new Command<Produit>(async (produit) => await SupprimerProduitAsync(produit));
            EffacerRechercheCommand = new Command(EffacerRecherche);
        }

        private async Task RechercherAvecDelaiAsync()
        {
            // Annuler la recherche précédente
            _rechercheCts?.Cancel();
            _rechercheCts = new CancellationTokenSource();

            var token = _rechercheCts.Token;

            try
            {
                await Task.Delay(300, token);

                if (token.IsCancellationRequested)
                    return;

                await ExecuterRecherche5DerniersAsync();
            }
            catch (TaskCanceledException)
            {
                // Recherche annulée, normal
            }
        }

        private async Task ExecuterRecherche5DerniersAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RechercheText))
                {
                    await ChargerTousLesProduitsAsync();
                    EmptyViewMessage = "Aucun produit trouvé";
                    return;
                }

                var recherche = RechercheText.Trim();

                // Valider que c'est bien numérique
                if (!Regex.IsMatch(recherche, @"^\d+$"))
                {
                    EmptyViewMessage = "Veuillez entrer des chiffres uniquement";
                    ProduitsFiltres.Clear();
                    ProduitsFiltresCount = 0;
                    return;
                }

                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Recherche par les 5 derniers caractères
                    string sql = @"
                        SELECT Id, Item_Name, Attempts_Name, Specification, LOCATION, Secteur
                        FROM Article 
                        WHERE 
                            (LENGTH(Item_Name) >= @longueur AND 
                             SUBSTR(Item_Name, LENGTH(Item_Name) - @longueur + 1) = @recherche)
                            OR
                            (LENGTH(Attempts_Name) >= @longueur AND 
                             Attempts_Name != '-' AND
                             SUBSTR(Attempts_Name, LENGTH(Attempts_Name) - @longueur + 1) = @recherche)
                        ORDER BY Item_Name";

                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        int longueurRecherche = Math.Min(recherche.Length, 5);
                        cmd.Parameters.AddWithValue("@longueur", longueurRecherche);
                        cmd.Parameters.AddWithValue("@recherche", recherche);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            var resultats = new List<Produit>();

                            while (await reader.ReadAsync())
                            {
                                var produit = new Produit
                                {
                                    Id = reader.GetInt32(0),
                                    Item_Name = reader.GetString(1),
                                    Attempts_Name = reader.IsDBNull(2) ? "-" : reader.GetString(2),
                                    Specification = reader.GetString(3),
                                    LOCATION = reader.GetString(4),
                                    Secteur = reader.GetInt32(5)
                                };

                                resultats.Add(produit);
                            }

                            Device.BeginInvokeOnMainThread(() =>
                            {
                                ProduitsFiltres = new ObservableCollection<Produit>(resultats);
                                ProduitsFiltresCount = ProduitsFiltres.Count;

                                if (resultats.Count == 0)
                                {
                                    EmptyViewMessage = $"Aucun produit trouvé avec les chiffres '{recherche}' en fin de code";
                                }
                                else
                                {
                                    EmptyViewMessage = $"{resultats.Count} produit(s) trouvé(s)";
                                }
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur recherche: {ex.Message}");
                EmptyViewMessage = "Erreur lors de la recherche";
            }
        }

        private async Task ChargerTousLesProduitsAsync()
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT Id, Item_Name, Attempts_Name, Specification, LOCATION, Secteur FROM Article ORDER BY Item_Name";
                    using (var cmd = new SqliteCommand(sql, connection))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var resultats = new List<Produit>();

                        while (await reader.ReadAsync())
                        {
                            var produit = new Produit
                            {
                                Id = reader.GetInt32(0),
                                Item_Name = reader.GetString(1),
                                Attempts_Name = reader.IsDBNull(2) ? "-" : reader.GetString(2),
                                Specification = reader.GetString(3),
                                LOCATION = reader.GetString(4),
                                Secteur = reader.GetInt32(5)
                            };

                            resultats.Add(produit);
                        }

                        Device.BeginInvokeOnMainThread(() =>
                        {
                            ProduitsFiltres = new ObservableCollection<Produit>(resultats);
                            ProduitsFiltresCount = ProduitsFiltres.Count;
                            EmptyViewMessage = resultats.Count == 0 ? "Aucun produit trouvé" : "";
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur chargement: {ex.Message}");
                EmptyViewMessage = "Erreur lors du chargement";
            }
        }

        public async Task ChargerProduitsAsync()
        {
            try
            {
                IsRefreshing = true;

                Produits.Clear();
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT Id, Item_Name, Attempts_Name, Specification, LOCATION, Secteur FROM Article ORDER BY Item_Name";
                    using (var cmd = new SqliteCommand(sql, connection))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var produitsList = new List<Produit>();

                        while (await reader.ReadAsync())
                        {
                            var produit = new Produit
                            {
                                Id = reader.GetInt32(0),
                                Item_Name = reader.GetString(1),
                                Attempts_Name = reader.IsDBNull(2) ? "-" : reader.GetString(2),
                                Specification = reader.GetString(3),
                                LOCATION = reader.GetString(4),
                                Secteur = reader.GetInt32(5)
                            };

                            produitsList.Add(produit);
                        }

                        foreach (var produit in produitsList)
                        {
                            Produits.Add(produit);
                        }
                    }

                    TotalProduits = Produits.Count;
                    Secteur3Count = Produits.Count(p => p.Secteur == 3);

                    await ChargerTousLesProduitsAsync();
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Erreur",
                    $"Impossible de charger les produits: {ex.Message}", "OK");
                EmptyViewMessage = "Erreur lors du chargement";
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        private async Task RafraichirAsync()
        {
            await ChargerProduitsAsync();
        }

        private async Task AjouterProduitAsync()
        {
            var isAdmin = await VerifierAdminAsync("Ajouter un produit");
            if (!isAdmin) return;

            await Application.Current.MainPage.Navigation.PushAsync(new AjouterProduit());
        }

        private async Task ModifierProduitAsync(Produit produit)
        {
            var isAdmin = await VerifierAdminAsync("Modifier un produit");
            if (!isAdmin) return;

            await AfficherModificationSimple(produit);
        }

        private async Task AfficherModificationSimple(Produit produit)
        {
            try
            {
                // Étape 1: Item Name
                var nouveauItemName = await Application.Current.MainPage.DisplayPromptAsync(
                    "Modifier Item Name",
                    "Nouvel Item Name (chiffres uniquement):",
                    "OK",
                    "Annuler",
                    produit.Item_Name,
                    50,
                    Keyboard.Numeric);

                if (string.IsNullOrWhiteSpace(nouveauItemName) || !Regex.IsMatch(nouveauItemName, @"^\d+$"))
                {
                    await Application.Current.MainPage.DisplayAlert("Erreur", "Item Name invalide", "OK");
                    return;
                }

                // Vérifier doublon (sauf si c'est le même)
                if (nouveauItemName != produit.Item_Name && await CheckDuplicateItemName(nouveauItemName))
                {
                    await Application.Current.MainPage.DisplayAlert("Doublon", "Cet Item Name existe déjà", "OK");
                    return;
                }

                // Étape 2: Attempts Name
                var currentAttempts = produit.Attempts_Name == "-" ? "" : produit.Attempts_Name;
                var nouveauAttemptsName = await Application.Current.MainPage.DisplayPromptAsync(
                    "Modifier Attempts Name",
                    "Nouvel Attempts Name (optionnel, chiffres uniquement):",
                    "OK",
                    "Passer",
                    currentAttempts,
                    50,
                    Keyboard.Numeric);

                if (!string.IsNullOrWhiteSpace(nouveauAttemptsName) && !Regex.IsMatch(nouveauAttemptsName, @"^\d+$"))
                {
                    await Application.Current.MainPage.DisplayAlert("Erreur", "Attempts Name invalide", "OK");
                    return;
                }

                // Vérifier doublon pour Attempts Name
                if (!string.IsNullOrWhiteSpace(nouveauAttemptsName) &&
                    nouveauAttemptsName != currentAttempts &&
                    await CheckDuplicateAttemptsName(nouveauAttemptsName))
                {
                    await Application.Current.MainPage.DisplayAlert("Doublon", "Cet Attempts Name existe déjà", "OK");
                    return;
                }

                var attemptsName = string.IsNullOrWhiteSpace(nouveauAttemptsName) ? "-" : nouveauAttemptsName.Trim();

                // Étape 3: Spécification
                var nouvelleSpecification = await Application.Current.MainPage.DisplayPromptAsync(
                    "Modifier Spécification",
                    "Nouvelle spécification (min. 3 caractères):",
                    "OK",
                    "Annuler",
                    produit.Specification,
                    200);

                if (string.IsNullOrWhiteSpace(nouvelleSpecification) || nouvelleSpecification.Length < 3)
                {
                    await Application.Current.MainPage.DisplayAlert("Erreur", "Spécification invalide (min. 3 caractères)", "OK");
                    return;
                }

                // Étape 4: Location
                var nouvelleLocation = await Application.Current.MainPage.DisplayPromptAsync(
                    "Modifier Location",
                    "Nouvelle location (min. 2 caractères):",
                    "OK",
                    "Annuler",
                    produit.LOCATION,
                    50);

                if (string.IsNullOrWhiteSpace(nouvelleLocation) || nouvelleLocation.Length < 2)
                {
                    await Application.Current.MainPage.DisplayAlert("Erreur", "Location invalide (min. 2 caractères)", "OK");
                    return;
                }

                // Étape 5: Secteur
                var secteurOptions = Enumerable.Range(1, 9).Select(i => i.ToString()).ToArray();
                var nouveauSecteur = await Application.Current.MainPage.DisplayActionSheet(
                    "Sélectionner le secteur:",
                    "Annuler",
                    null,
                    secteurOptions);

                if (nouveauSecteur == "Annuler" || string.IsNullOrWhiteSpace(nouveauSecteur))
                    return;

                int secteur;
                if (!int.TryParse(nouveauSecteur, out secteur) || secteur < 1 || secteur > 9)
                {
                    secteur = produit.Secteur;
                }

                // Confirmation finale
                var confirmation = await Application.Current.MainPage.DisplayAlert(
                    "Confirmer la modification",
                    $"Voulez-vous modifier ce produit ?\n\n" +
                    $"Item Name: {nouveauItemName}\n" +
                    $"Attempts Name: {attemptsName}\n" +
                    $"Spécification: {nouvelleSpecification}\n" +
                    $"Location: {nouvelleLocation}\n" +
                    $"Secteur: {secteur}",
                    "Oui, modifier",
                    "Non, annuler");

                if (confirmation)
                {
                    await MettreAJourProduitAsync(produit.Id, new Produit
                    {
                        Item_Name = nouveauItemName.Trim(),
                        Attempts_Name = attemptsName,
                        Specification = nouvelleSpecification.Trim(),
                        LOCATION = nouvelleLocation.Trim(),
                        Secteur = secteur
                    });
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Erreur",
                    $"Erreur lors de la modification: {ex.Message}", "OK");
            }
        }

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

        private async Task MettreAJourProduitAsync(int id, Produit nouveauProduit)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = @"
                        UPDATE Article 
                        SET Item_Name = @ItemName, 
                            Attempts_Name = @AttemptsName, 
                            Specification = @Specification, 
                            LOCATION = @Location, 
                            Secteur = @Secteur
                        WHERE Id = @Id";

                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@ItemName", nouveauProduit.Item_Name);
                        cmd.Parameters.AddWithValue("@AttemptsName", nouveauProduit.Attempts_Name);
                        cmd.Parameters.AddWithValue("@Specification", nouveauProduit.Specification);
                        cmd.Parameters.AddWithValue("@Location", nouveauProduit.LOCATION);
                        cmd.Parameters.AddWithValue("@Secteur", nouveauProduit.Secteur);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                await ChargerProduitsAsync();
                await Application.Current.MainPage.DisplayAlert("Succès",
                    "Produit modifié avec succès", "OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Erreur",
                    $"Impossible de modifier le produit: {ex.Message}", "OK");
            }
        }

        private async Task SupprimerProduitAsync(Produit produit)
        {
            var isAdmin = await VerifierAdminAsync("Supprimer un produit");
            if (!isAdmin) return;

            var confirm = await Application.Current.MainPage.DisplayAlert("Confirmation",
                $"Voulez-vous vraiment supprimer le produit '{produit.Item_Name}' ?",
                "Oui", "Non");

            if (confirm)
            {
                await SupprimerProduitDeBaseAsync(produit.Id);
                await AjouterProduit.RafraichirGlobalement();
            }
        }

        private async Task<bool> VerifierAdminAsync(string action)
        {
            try
            {
                var nom = await Application.Current.MainPage.DisplayPromptAsync(
                    $"Authentification Admin",
                    $"Pour {action}, veuillez vous authentifier.\n\nNom d'utilisateur:",
                    "Continuer",
                    "Annuler",
                    maxLength: 50);

                if (string.IsNullOrWhiteSpace(nom)) return false;

                var estAdmin = await VerifierSiAdminAsync(nom);
                if (!estAdmin)
                {
                    await Application.Current.MainPage.DisplayAlert("Accès refusé",
                        "Cet utilisateur n'est pas administrateur.", "OK");
                    return false;
                }

                var mdp = await Application.Current.MainPage.DisplayPromptAsync(
                    "Mot de passe",
                    "Mot de passe numérique:",
                    "Valider",
                    "Annuler",
                    maxLength: 20,
                    keyboard: Keyboard.Numeric);

                if (string.IsNullOrWhiteSpace(mdp)) return false;

                var motDePasseCorrect = await VerifierMotDePasseAsync(nom, mdp);
                if (!motDePasseCorrect)
                {
                    await Application.Current.MainPage.DisplayAlert("Accès refusé",
                        "Mot de passe incorrect.", "OK");
                    return false;
                }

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

        private async Task SupprimerProduitDeBaseAsync(int id)
        {
            try
            {
                var dbPath = BaseDeDonnee.GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "DELETE FROM Article WHERE Id = @Id";
                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                await ChargerProduitsAsync();
                await Application.Current.MainPage.DisplayAlert("Succès",
                    "Produit supprimé avec succès", "OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Erreur",
                    $"Impossible de supprimer le produit: {ex.Message}", "OK");
            }
        }

        private void EffacerRecherche()
        {
            RechercheText = string.Empty;
        }
    }
}