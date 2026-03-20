using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace MyStor
{
    internal class BaseDeDonnee
    {
        // Chemin vers la base de données dans MAUI
        private static string dbPath = Path.Combine(FileSystem.AppDataDirectory, "MyStor.db");
        private static string connectionString = $"Data Source={dbPath};";

        public static async Task InitialiserAsync()
        {
            try
            {
                // Vérifier si le dossier existe
                var directory = Path.GetDirectoryName(dbPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // 🔹 Création de la table Article
                    string sqlArticle = @"
                    CREATE TABLE IF NOT EXISTS Article (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Item_Name TEXT NOT NULL,
                        Attempts_Name TEXT,
                        Specification TEXT NOT NULL,
                        LOCATION TEXT,
                        Secteur INTEGER NOT NULL
                    );";

                    // 🔹 Création de la table Utilisateur
                    string sqlUtilisateur = @"
                    CREATE TABLE IF NOT EXISTS Utilisateur (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL,
                        Postnom TEXT NOT NULL,
                        Prenom TEXT,
                        Role TEXT NOT NULL,
                        Password TEXT NOT NULL,
                        Sexe TEXT NOT NULL
                    );";

                    using (var cmd = new SqliteCommand(sqlArticle, connection))
                    {
                        await cmd.ExecuteNonQueryAsync();
                    }

                    using (var cmd = new SqliteCommand(sqlUtilisateur, connection))
                    {
                        await cmd.ExecuteNonQueryAsync();
                    }

                    Console.WriteLine("Tables créées ou déjà existantes !");

                    // 🔹 Insérer les articles (attendre la fin)
                    await InsererArticlesAsync(connection);

                    // 🔹 Insérer les utilisateurs (attendre la fin)
                    await InsererUtilisateursAsync(connection);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la création de la base de données : " + ex.Message);
                throw;
            }
        }

        private static async Task InsererArticlesAsync(SqliteConnection connection)
        {
            try
            {
                // Vérifier si la table Article est vide
                string checkSql = "SELECT COUNT(*) FROM Article";
                using (var checkCmd = new SqliteCommand(checkSql, connection))
                {
                    var count = (long?)await checkCmd.ExecuteScalarAsync();
                    if (count > 0)
                    {
                        Console.WriteLine($"La table Article contient déjà {count} enregistrements. Aucun nouvel article inséré.");
                        return;
                    }
                }

                string insertSql = @"
                INSERT INTO Article (Item_Name, Attempts_Name, Specification, LOCATION, Secteur)
                VALUES (@Code, @AlternateCode, @Designation, @Location, @Secteur)";

                // Articles avec gestion intelligente des valeurs "-"
                var articles = new[]
                {
                    // ... (je vais insérer tous les articles que vous avez partagés)
                    // Note: Pour gagner de l'espace, je vais montrer la structure et vous donner la version complète
                    new { Code = "11000274", AlternateCode = "-", Designation = "ROLLER BEARING", Location = "2-R-8B", Secteur = 2 },
                    new { Code = "11144147", AlternateCode = "-", Designation = "BEARING", Location = "3-R-4-D", Secteur = 3 },
                    new { Code = "7011067", AlternateCode = "-", Designation = "BEARING", Location = "3-R-4-D", Secteur = 3 },
                    new { Code = "15118696", AlternateCode = "-", Designation = "KEYBOARD", Location = "3-R-4C", Secteur = 3 },
                    new { Code = "914474", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-4-C BOX1", Secteur = 3 },
                    new { Code = "15149790", AlternateCode = "-", Designation = "PIPE", Location = "3-R-4-C BOX1", Secteur = 3 },
                    new { Code = "17532113", AlternateCode = "-", Designation = "CONTROC PANNEL", Location = "3-R-4-C", Secteur = 3 },
                    new { Code = "60113093", AlternateCode = "984753", Designation = "FLANGE SCREW", Location = "3-R-4-C BOX1", Secteur = 3 },
                    new { Code = "17259280", AlternateCode = "-", Designation = "DIFFERENTIAL", Location = "3-R-4-C", Secteur = 3 },
                    new { Code = "17530347", AlternateCode = "-", Designation = "BEARING", Location = "3-R-4-C", Secteur = 3 },
                    new { Code = "17246273", AlternateCode = "-", Designation = "COVER", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "20775471", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "3-R-4-C B1", Secteur = 3 },
                    new { Code = "172111567", AlternateCode = "-", Designation = "PCS", Location = "3-R-4-C", Secteur = 3 },
                    new { Code = "11144131", AlternateCode = "-", Designation = "THRUST WASHER", Location = "3-R-4-B BOX2", Secteur = 3 },
                    new { Code = "190288", AlternateCode = "-", Designation = "BALL BEARING", Location = "3-R-4-B BOX3", Secteur = 3 },
                    new { Code = "11144166", AlternateCode = "-", Designation = "BALL SEAL", Location = "3-R-4-B BOX4", Secteur = 3 },
                    new { Code = "11419519", AlternateCode = "-", Designation = "O-RING", Location = "3-R-4-B BOX4", Secteur = 3 },
                    new { Code = "54949652", AlternateCode = "-", Designation = "SCREW", Location = "3-R-4-B BOX4", Secteur = 3 },
                    new { Code = "997424", AlternateCode = "-", Designation = "HETAGONE", Location = "3-R-4-B BOX4", Secteur = 3 },
                    new { Code = "60111159", AlternateCode = "-", Designation = "SOCKET SCREW", Location = "3-R-4-B BOX5", Secteur = 3 },
                    new { Code = "11705142", AlternateCode = "-", Designation = "O-RING", Location = "3-R-4-B BOX5", Secteur = 3 },
                    new { Code = "60112628", AlternateCode = "-", Designation = "HEX SOCKET SCREW", Location = "3-R-4-B BOX5", Secteur = 3 },
                    new { Code = "11144174", AlternateCode = "-", Designation = "WASHER", Location = "3-R-4-B BOX5", Secteur = 3 },
                    new { Code = "20450822", AlternateCode = "-", Designation = "SCREW", Location = "3-R-4-B BOX6", Secteur = 3 },
                    new { Code = "945479", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-4-B BOX6", Secteur = 3 },
                    new { Code = "11144261", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-4-B BOX6", Secteur = 3 },
                    new { Code = "60111880", AlternateCode = "-", Designation = "HET SOCKET", Location = "2-L-5-B BOX1", Secteur = 3 },
                    new { Code = "11144233", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "11144252", AlternateCode = "-", Designation = "X-RING", Location = "3-R-4-B BOX1", Secteur = 3 },
                    new { Code = "11144226", AlternateCode = "-", Designation = "RING GEAR", Location = "3-R-4-B BOX4", Secteur = 3 },
                    new { Code = "17473319", AlternateCode = "-", Designation = "SHIM", Location = "3-R-4-B", Secteur = 3 },
                    new { Code = "11144232", AlternateCode = "-", Designation = "SHIM", Location = "3-R-4-B", Secteur = 3 },
                    new { Code = "8131848", AlternateCode = "-", Designation = "GEAR", Location = "3-R-4-B", Secteur = 3 },
                    new { Code = "17473325", AlternateCode = "-", Designation = "SHIM", Location = "3-R-4-B", Secteur = 3 },
                    new { Code = "11144235", AlternateCode = "-", Designation = "SHIM", Location = "3-R-4-B", Secteur = 3 },
                    new { Code = "111144235", AlternateCode = "-", Designation = "SHIM", Location = "3-R-4B", Secteur = 3 },
                    new { Code = "11144253", AlternateCode = "-", Designation = "X RING", Location = "3-R-4B B5", Secteur = 3 },
                    new { Code = "17436748", AlternateCode = "-", Designation = "PISTON", Location = "3-R-4B B3", Secteur = 3 },
                    new { Code = "11144239", AlternateCode = "-", Designation = "SHIM", Location = "3-R-4B", Secteur = 3 },
                    new { Code = "11144238", AlternateCode = "-", Designation = "SHIM", Location = "3-R-4B", Secteur = 3 },
                    new { Code = "17473324", AlternateCode = "-", Designation = "SHIM", Location = "3-R-4B", Secteur = 3 },
                    new { Code = "1275379", AlternateCode = "-", Designation = "GASKET", Location = "3-R-4B B1", Secteur = 3 },
                    new { Code = "54822204", AlternateCode = "-", Designation = "LIP SEAL", Location = "3-R-4B B1", Secteur = 3 },
                    new { Code = "11144102", AlternateCode = "-", Designation = "BEARING COVER", Location = "3-R-4A", Secteur = 3 },
                    new { Code = "11145301", AlternateCode = "-", Designation = "COMPANION FLANGE", Location = "3-R-4A", Secteur = 3 },
                    new { Code = "17420817", AlternateCode = "-", Designation = "COMPANION FLANGE", Location = "3-R-4A", Secteur = 3 },
                    new { Code = "17473329", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "17473323", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "11144234", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "17215824", AlternateCode = "-", Designation = "TUBE", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "11419513", AlternateCode = "-", Designation = "O-RING", Location = "3-R-5B B1", Secteur = 3 },
                    new { Code = "17473322", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "17473326", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "11144236", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "6617687", AlternateCode = "-", Designation = "SCRAPER", Location = "3-R-5B B2", Secteur = 3 },
                    new { Code = "21344787", AlternateCode = "-", Designation = "SCREW", Location = "3-R-5B B1", Secteur = 3 },
                    new { Code = "11128043", AlternateCode = "-", Designation = "ROTOR", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "421753", AlternateCode = "-", Designation = "FILLER CAP", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "11144220", AlternateCode = "-", Designation = "PLUG", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "11144135", AlternateCode = "-", Designation = "WASHER", Location = "3-R-5B", Secteur = 3 },
                    new { Code = "4771379", AlternateCode = "-", Designation = "SPACER RING", Location = "3-R-5B B2", Secteur = 3 },
                    new { Code = "979099", AlternateCode = "-", Designation = "GASKET", Location = "3-R-5B B2", Secteur = 3 },
                    new { Code = "976931", AlternateCode = "-", Designation = "GASKET", Location = "3-R-5B B2", Secteur = 3 },
                    new { Code = "20819607", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-5B B2", Secteur = 3 },
                    new { Code = "11144130", AlternateCode = "-", Designation = "SPIDER", Location = "3-L-5D", Secteur = 3 },
                    new { Code = "17505060", AlternateCode = "-", Designation = "VALVE KIT", Location = "3-R-5B B2", Secteur = 3 },
                    new { Code = "17522218", AlternateCode = "-", Designation = "O-RING", Location = "3-R-5B B2", Secteur = 3 },
                    new { Code = "16688307", AlternateCode = "-", Designation = "SENSOR", Location = "3-R-5B B2", Secteur = 3 },
                    new { Code = "17473328", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "11716738", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "53037172", AlternateCode = "-", Designation = "GEAR SLEEVE", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "17473321", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "11144237", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "8131850", AlternateCode = "-", Designation = "THRUST WASHER", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "11145292", AlternateCode = "-", Designation = "COMPRESSION SPRING", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "990968", AlternateCode = "-", Designation = "HEXAGON NUT", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "15191905", AlternateCode = "-", Designation = "RESTRING WASHER", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "1651165", AlternateCode = "-", Designation = "CATING NIP", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "15029999", AlternateCode = "-", Designation = "PISTON ROD", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "17528249", AlternateCode = "-", Designation = "DOG CLUTCH", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "11144105", AlternateCode = "-", Designation = "PUMP COVER", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "11144248", AlternateCode = "-", Designation = "CYLINDER", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "7011018", AlternateCode = "-", Designation = "BEARING", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "17477983", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "17473320", AlternateCode = "-", Designation = "SHIM", Location = "3-R-5C", Secteur = 3 },
                    new { Code = "17233199", AlternateCode = "-", Designation = "HOSE", Location = "3-R-5A", Secteur = 3 },
                    new { Code = "16896877", AlternateCode = "-", Designation = "PIPE", Location = "3-R-5A", Secteur = 3 },
                    new { Code = "16896821", AlternateCode = "-", Designation = "PIPE", Location = "3-R-5A", Secteur = 3 },
                    new { Code = "17272789", AlternateCode = "-", Designation = "PISTON B3", Location = "3-R-5A", Secteur = 3 },
                    new { Code = "11144230", AlternateCode = "-", Designation = "ROLLER BEARING", Location = "3-R-5D", Secteur = 3 },
                    new { Code = "6210074", AlternateCode = "-", Designation = "ROLLER BEARING", Location = "3-R-5D", Secteur = 3 },
                    new { Code = "15067335", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-1B", Secteur = 3 },
                    new { Code = "11418288", AlternateCode = "-", Designation = "NEEDLE BEARING", Location = "3-R-1B", Secteur = 3 },
                    new { Code = "15067330", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-1B", Secteur = 3 },
                    new { Code = "15021661", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-1B", Secteur = 3 },
                    new { Code = "17528428", AlternateCode = "-", Designation = "WIRIG HARNESS", Location = "3-R-1B", Secteur = 3 },
                    new { Code = "15062030", AlternateCode = "-", Designation = "WASHER", Location = "3-R-1B", Secteur = 3 },
                    new { Code = "15067334", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-1B", Secteur = 3 },
                    new { Code = "17235064", AlternateCode = "-", Designation = "PLANET GEAR KIT", Location = "3-R-1D", Secteur = 3 },
                    new { Code = "17274566", AlternateCode = "-", Designation = "PISTON B4", Location = "3-R-1D", Secteur = 3 },
                    new { Code = "17205742", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-1C", Secteur = 3 },
                    new { Code = "11145978", AlternateCode = "-", Designation = "RING GEAR", Location = "3-R-1C", Secteur = 3 },
                    new { Code = "11145977", AlternateCode = "-", Designation = "RING GEAR", Location = "3-R-1C", Secteur = 3 },
                    new { Code = "20367490", AlternateCode = "-", Designation = "PIN", Location = "3-R-1C", Secteur = 3 },
                    new { Code = "21019175", AlternateCode = "-", Designation = "RELAY", Location = "3-R-1C", Secteur = 3 },
                    new { Code = "11418075", AlternateCode = "-", Designation = "MAIN SHAFT", Location = "3-R-1A", Secteur = 3 },
                    new { Code = "11145596", AlternateCode = "53426960", Designation = "CLUTCH DRUM", Location = "3-R-1A", Secteur = 3 },
                    new { Code = "15067338", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-1A", Secteur = 3 },
                    new { Code = "17235294", AlternateCode = "-", Designation = "PLANET GEAR KIT", Location = "3-R-1A", Secteur = 3 },
                    new { Code = "15067336", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-1A", Secteur = 3 },
                    new { Code = "15067337", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-1A", Secteur = 3 },
                    new { Code = "1650249", AlternateCode = "-", Designation = "CYLINDER", Location = "3-R-2A", Secteur = 3 },
                    new { Code = "11418078", AlternateCode = "-", Designation = "RING GEAR", Location = "3-R-2A", Secteur = 3 },
                    new { Code = "17510820", AlternateCode = "17480432", Designation = "SEALING COVER", Location = "3-R-2A", Secteur = 3 },
                    new { Code = "17269323", AlternateCode = "-", Designation = "STATOR SHAFT", Location = "3-R-2A", Secteur = 3 },
                    new { Code = "17241455", AlternateCode = "-", Designation = "COMPANION FLANGE", Location = "3-R-2A", Secteur = 3 },
                    new { Code = "15157846", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-2B B3", Secteur = 3 },
                    new { Code = "17243008", AlternateCode = "-", Designation = "BUSHING", Location = "3-R-2B B3", Secteur = 3 },
                    new { Code = "1650502", AlternateCode = "-", Designation = "GASKET", Location = "3-R-2B B3", Secteur = 3 },
                    new { Code = "181282", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-2B B4", Secteur = 3 },
                    new { Code = "4803751", AlternateCode = "-", Designation = "HOSE", Location = "3-R-2B", Secteur = 3 },
                    new { Code = "1114777", AlternateCode = "-", Designation = "VALVE", Location = "3-R-2B B3", Secteur = 3 },
                    new { Code = "17234894", AlternateCode = "-", Designation = "VALVE", Location = "3-R-2B", Secteur = 3 },
                    new { Code = "11036137", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-2B B3", Secteur = 3 },
                    new { Code = "17400226", AlternateCode = "-", Designation = "OIL PIPE", Location = "3-R-2B B1", Secteur = 3 },
                    new { Code = "11418133", AlternateCode = "-", Designation = "CLUTCH HUB", Location = "3-R-2B", Secteur = 3 },
                    new { Code = "11418073", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-2B", Secteur = 3 },
                    new { Code = "17216843", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-2B", Secteur = 3 },
                    new { Code = "21426987", AlternateCode = "-", Designation = "SENSOR", Location = "3-R-2B B4", Secteur = 3 },
                    new { Code = "11418112", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-2B B2", Secteur = 3 },
                    new { Code = "17336168", AlternateCode = "-", Designation = "RETAINING", Location = "3-R-2D", Secteur = 3 },
                    new { Code = "17274565", AlternateCode = "-", Designation = "PISTON B2", Location = "3-R-2D", Secteur = 3 },
                    new { Code = "11033688", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-2D", Secteur = 3 },
                    new { Code = "11418038", AlternateCode = "-", Designation = "RING GEAR", Location = "3-R-2D", Secteur = 3 },
                    new { Code = "11418113", AlternateCode = "-", Designation = "CLUTCH BODY", Location = "3-R-2D", Secteur = 3 },
                    new { Code = "17373970", AlternateCode = "-", Designation = "LOCK RING", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "1650353", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "17489661", AlternateCode = "-", Designation = "HYDRAULIC VALVE", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "17487756", AlternateCode = "-", Designation = "CONTROL PANNEL", Location = "3-R-2-D", Secteur = 3 },
                    new { Code = "926370", AlternateCode = "-", Designation = "PLUG", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "60113144", AlternateCode = "-", Designation = "NUT CAP", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "1650335", AlternateCode = "-", Designation = "LOCK RING", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "17510879", AlternateCode = "-", Designation = "LOCK RING", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "1650350", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "17397007", AlternateCode = "-", Designation = "LOCK RING", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "991593", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-2C", Secteur = 3 },
                    new { Code = "20513285", AlternateCode = "-", Designation = "EXHAUST VALVE", Location = "3-R-6D", Secteur = 3 },
                    new { Code = "11418129", AlternateCode = "-", Designation = "BUSHING", Location = "3-R-6D", Secteur = 3 },
                    new { Code = "20700882", AlternateCode = "-", Designation = "ROLLER BEARING", Location = "3-R-6D", Secteur = 3 },
                    new { Code = "20700890", AlternateCode = "-", Designation = "MAIN BEARING KIT", Location = "3-R-6D", Secteur = 3 },
                    new { Code = "20739057", AlternateCode = "-", Designation = "INLET VALVE", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "15197756", AlternateCode = "-", Designation = "FUEL PIPE", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "22782870", AlternateCode = "-", Designation = "INJECTOR", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "21371673", AlternateCode = "-", Designation = "SENSOR", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "21515329", AlternateCode = "-", Designation = "INJECTOR SLEEVE", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "22854284", AlternateCode = "-", Designation = "HOSE", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "17219952", AlternateCode = "-", Designation = "FUEL", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "15125473", AlternateCode = "-", Designation = "HOSE", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "11158260", AlternateCode = "-", Designation = "DELIVERY PIPE", Location = "3-R-6C", Secteur = 3 },
                    new { Code = "11034256", AlternateCode = "-", Designation = "PROTECTING CAP", Location = "3-R-6B B1", Secteur = 3 },
                    new { Code = "15031146", AlternateCode = "-", Designation = "SAFETY VALVE", Location = "3-R-6B B2", Secteur = 3 },
                    new { Code = "11196164", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-6B B2", Secteur = 3 },
                    new { Code = "11418522", AlternateCode = "-", Designation = "VALVE", Location = "3-R-6B", Secteur = 3 },
                    new { Code = "20563945", AlternateCode = "-", Designation = "O-RING", Location = "3-R-6B B2", Secteur = 3 },
                    new { Code = "984732", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-R-6B B2", Secteur = 3 },
                    new { Code = "21045603", AlternateCode = "-", Designation = "GASKET", Location = "3-R-6B B3", Secteur = 3 },
                    new { Code = "16877340", AlternateCode = "-", Designation = "GROMMET", Location = "3-R-6B B3", Secteur = 3 },
                    new { Code = "15043150", AlternateCode = "-", Designation = "O-RING", Location = "3-R-6B B1", Secteur = 3 },
                    new { Code = "997790", AlternateCode = "-", Designation = "O-RING", Location = "3-R-6B B1", Secteur = 3 },
                    new { Code = "15001704", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-6A", Secteur = 3 },
                    new { Code = "17205746", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-6A", Secteur = 3 },
                    new { Code = "1650248", AlternateCode = "-", Designation = "PISTON", Location = "3-R-6A", Secteur = 3 },
                    new { Code = "17205750", AlternateCode = "-", Designation = "FRICTION DISC", Location = "3-R-6A", Secteur = 3 },
                    new { Code = "17253039", AlternateCode = "-", Designation = "FUEL PIPE", Location = "3-R-7A", Secteur = 3 },
                    new { Code = "20700881", AlternateCode = "-", Designation = "MAIN BEARING", Location = "3-R-6D", Secteur = 3 },
                    new { Code = "20586603", AlternateCode = "-", Designation = "MAIN BEARING", Location = "3-R-7D", Secteur = 3 },
                    new { Code = "20578851", AlternateCode = "-", Designation = "MAIN BEARING", Location = "3-R-7D", Secteur = 3 },
                    new { Code = "20578853", AlternateCode = "-", Designation = "MAIN", Location = "3-R-7D", Secteur = 3 },
                    new { Code = "17247173", AlternateCode = "-", Designation = "CONTROL", Location = "3-R-7D", Secteur = 3 },
                    new { Code = "11103070", AlternateCode = "-", Designation = "PANNEL", Location = "3-R-7D", Secteur = 3 },
                    new { Code = "17259281", AlternateCode = "-", Designation = "M", Location = "3-R-7D", Secteur = 3 },
                    new { Code = "21006103", AlternateCode = "-", Designation = "CAM BEARING KIT", Location = "3-R-7D", Secteur = 3 },
                    new { Code = "11447027", AlternateCode = "-", Designation = "OIL PRESSURE PIPE", Location = "3-R-7C", Secteur = 3 },
                    new { Code = "20711192", AlternateCode = "-", Designation = "HOSE", Location = "3-R-7C", Secteur = 3 },
                    new { Code = "21632997", AlternateCode = "-", Designation = "VALVE GUIDES", Location = "3-R-7C", Secteur = 3 },
                    new { Code = "21353854", AlternateCode = "-", Designation = "HOSE", Location = "3-R-7C", Secteur = 3 },
                    new { Code = "20586602", AlternateCode = "-", Designation = "MAIN BEARING", Location = "3-R-7C", Secteur = 3 },
                    new { Code = "430993", AlternateCode = "-", Designation = "GASKET", Location = "3-R-7B B3", Secteur = 3 },
                    new { Code = "13965558", AlternateCode = "-", Designation = "BRACKET", Location = "3-R-7B B3", Secteur = 3 },
                    new { Code = "20924435", AlternateCode = "-", Designation = "STEM SEAL", Location = "3-R-7B B3", Secteur = 3 },
                    new { Code = "8192190", AlternateCode = "-", Designation = "SEAL RING", Location = "3-R-7B B1", Secteur = 3 },
                    new { Code = "21780358", AlternateCode = "-", Designation = "VALVE SEAT", Location = "3-R-7B B1", Secteur = 3 },
                    new { Code = "24124132", AlternateCode = "-", Designation = "CAM SHAFT BEARING", Location = "3-R-7B", Secteur = 3 },
                    new { Code = "20844430", AlternateCode = "-", Designation = "LOCK BRACE", Location = "3-R-7B B2", Secteur = 3 },
                    new { Code = "22059584", AlternateCode = "-", Designation = "VALVE SEAT", Location = "3-R-7B", Secteur = 3 },
                    new { Code = "975664", AlternateCode = "-", Designation = "O-RING", Location = "3-R-7B B3", Secteur = 3 },
                    new { Code = "270929", AlternateCode = "21948268", Designation = "THRUST WASHER", Location = "3-R-7B B2", Secteur = 3 },
                    new { Code = "21132337", AlternateCode = "-", Designation = "BUSHING", Location = "3-R-7B", Secteur = 3 },
                    new { Code = "8170995", AlternateCode = "-", Designation = "VALVE COLLET", Location = "3-R-7B B2", Secteur = 3 },
                    new { Code = "21302259", AlternateCode = "-", Designation = "NS", Location = "3-R-7B B3", Secteur = 3 },
                    new { Code = "23803425", AlternateCode = "-", Designation = "VALVE SPRING", Location = "3-R-8C", Secteur = 3 },
                    new { Code = "21326667", AlternateCode = "-", Designation = "VALVE SPRING", Location = "3-R-8C", Secteur = 3 },
                    new { Code = "21324296", AlternateCode = "-", Designation = "VALVE SPRING", Location = "3-R-8C", Secteur = 3 },
                    new { Code = "22181342", AlternateCode = "-", Designation = "SENSOR PRESSURE DIFF", Location = "3-R-8C", Secteur = 3 },
                    new { Code = "8149853", AlternateCode = "-", Designation = "SPACER", Location = "3-R-8C", Secteur = 3 },
                    new { Code = "21830892", AlternateCode = "-", Designation = "THERMOSTAT", Location = "3-R-8D", Secteur = 3 },
                    new { Code = "183839", AlternateCode = "-", Designation = "BALL BEARING", Location = "3-R-10-B", Secteur = 3 },
                    new { Code = "20850594", AlternateCode = "-", Designation = "CHARGE AIR HOSE", Location = "3-R-8D", Secteur = 3 },
                    new { Code = "15185107", AlternateCode = "-", Designation = "CHARGE AIR HOSE", Location = "3-R-8D", Secteur = 3 },
                    new { Code = "21940610", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-8B B1", Secteur = 3 },
                    new { Code = "8131835", AlternateCode = "-", Designation = "VALVE WASHER SPRING", Location = "3-R-8B   B5", Secteur = 3 },
                    new { Code = "17438684", AlternateCode = "-", Designation = "SEAL", Location = "3-R-8B B2", Secteur = 3 },
                    new { Code = "11707766", AlternateCode = "-", Designation = "O-RING", Location = "3-R-8B B2", Secteur = 3 },
                    new { Code = "183408", AlternateCode = "-", Designation = "BEARING", Location = "3-R-8B", Secteur = 3 },
                    new { Code = "3979639", AlternateCode = "-", Designation = "GASKET", Location = "3-R-8B", Secteur = 3 },
                    new { Code = "17460059", AlternateCode = "-", Designation = "SLEEVE", Location = "3-R-8B", Secteur = 3 },
                    new { Code = "21347087", AlternateCode = "85108352", Designation = "SEAL CRANK", Location = "3-R-8B", Secteur = 3 },
                    new { Code = "8131328", AlternateCode = "-", Designation = "VALVE SPRING", Location = "3-R-8B", Secteur = 3 },
                    new { Code = "471708", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-8B B1", Secteur = 3 },
                    new { Code = "21121914", AlternateCode = "-", Designation = "GASKET", Location = "3-R-8B B1", Secteur = 3 },
                    new { Code = "20521450", AlternateCode = "-", Designation = "PISTON COOLING JET", Location = "3-R-8B B3", Secteur = 3 },
                    new { Code = "914525", AlternateCode = "-", Designation = "RETAINING RING", Location = "3-R-8B B1", Secteur = 3 },
                    new { Code = "21940615", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-8B B1", Secteur = 3 },
                    new { Code = "1677370", AlternateCode = "-", Designation = "O-RING", Location = "3-R-8B B1", Secteur = 3 },
                    new { Code = "17502610", AlternateCode = "-", Designation = "TURBOCHARGER", Location = "3-R-8A", Secteur = 3 },
                    new { Code = "21676635", AlternateCode = "-", Designation = "IDLER PULLER", Location = "3-R-9C", Secteur = 3 },
                    new { Code = "8149875", AlternateCode = "-", Designation = "PULLEY", Location = "3-R-9C", Secteur = 3 },
                    new { Code = "20523395", AlternateCode = "-", Designation = "PULLEY", Location = "3-R-9C", Secteur = 3 },
                    new { Code = "20929906", AlternateCode = "-", Designation = "INJECTOR", Location = "3-R-9C", Secteur = 3 },
                    new { Code = "21631484", AlternateCode = "-", Designation = "BELT TENSIONNER", Location = "3-R-9D", Secteur = 3 },
                    new { Code = "21596642", AlternateCode = "-", Designation = "CONTROL VALVE", Location = "3-R-9A", Secteur = 3 },
                    new { Code = "17248194", AlternateCode = "-", Designation = "BALL BEARING", Location = "3-R-9D", Secteur = 3 },
                    new { Code = "22031832", AlternateCode = "-", Designation = "FAN HUB", Location = "3-R-9D", Secteur = 3 },
                    new { Code = "16929541", AlternateCode = "-", Designation = "VALVE", Location = "3-R-9B", Secteur = 3 },
                    new { Code = "20538853", AlternateCode = "-", Designation = "PULLEY COOLANT", Location = "3-R-9B", Secteur = 3 },
                    new { Code = "15029990", AlternateCode = "-", Designation = "FUEL PUMP", Location = "3-R-9B", Secteur = 3 },
                    new { Code = "11704552", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-9B B1", Secteur = 3 },
                    new { Code = "16262119", AlternateCode = "-", Designation = "BF", Location = "3-R-9B B1", Secteur = 3 },
                    new { Code = "990596", AlternateCode = "-", Designation = "O-RING", Location = "3-R-9-B B1", Secteur = 3 },
                    new { Code = "54637516", AlternateCode = "-", Designation = "FUEL PIPE", Location = "3-R-9-B", Secteur = 3 },
                    new { Code = "16262136", AlternateCode = "-", Designation = "SPARE KIT", Location = "3-R-9-B", Secteur = 3 },
                    new { Code = "1656880", AlternateCode = "-", Designation = "FLEX PLATE", Location = "3-R-9-A", Secteur = 3 },
                    new { Code = "17528247", AlternateCode = "-", Designation = "DIFFERENTIAL HOUSING", Location = "3-L-4-A", Secteur = 3 },
                    new { Code = "877768", AlternateCode = "-", Designation = "WATER SEPARATOR", Location = "3-R-10-A", Secteur = 3 },
                    new { Code = "20981856", AlternateCode = "-", Designation = "SENSOR", Location = "3-R-10-B", Secteur = 3 },
                    new { Code = "914548", AlternateCode = "-", Designation = "RETAINING RING", Location = "3-R-10-B B1", Secteur = 3 },
                    new { Code = "914519", AlternateCode = "-", Designation = "RING", Location = "3-R-10-B B1", Secteur = 3 },
                    new { Code = "7019283", AlternateCode = "-", Designation = "BALL BEARING", Location = "3-R-10-B", Secteur = 3 },
                    new { Code = "181522", AlternateCode = "-", Designation = "BEARING", Location = "3-R-10-B", Secteur = 3 },
                    new { Code = "22035823", AlternateCode = "-", Designation = "FUEL FICTER HOUSING", Location = "3-R-10-B", Secteur = 3 },
                    new { Code = "24426721", AlternateCode = "-", Designation = "PLUG", Location = "3-R-10-C B1", Secteur = 3 },
                    new { Code = "960629", AlternateCode = "-", Designation = "PLUG", Location = "3-R-10-C B1", Secteur = 3 },
                    new { Code = "984728", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-R-10-C B2", Secteur = 3 },
                    new { Code = "984740", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-L-2-B B1", Secteur = 3 },
                    new { Code = "990946", AlternateCode = "-", Designation = "FLANGE NUT FMX", Location = "3-R-10-C B2", Secteur = 3 },
                    new { Code = "16908054", AlternateCode = "-", Designation = "ELBOW NIPPLE", Location = "3-R-10-C B2", Secteur = 3 },
                    new { Code = "17478052", AlternateCode = "-", Designation = "VALVE", Location = "3-R-10-C B3", Secteur = 3 },
                    new { Code = "983715", AlternateCode = "-", Designation = "NUT", Location = "3-R-10-C B3", Secteur = 3 },
                    new { Code = "14529015", AlternateCode = "-", Designation = "VALVE", Location = "3-R-10-C B4", Secteur = 3 },
                    new { Code = "990940", AlternateCode = "60113140", Designation = "NUT", Location = "3-R-10-C B4", Secteur = 3 },
                    new { Code = "953098", AlternateCode = "-", Designation = "STVD", Location = "3-R-10-C B4", Secteur = 3 },
                    new { Code = "21344774", AlternateCode = "-", Designation = "SCREW", Location = "3-R-10-C B1", Secteur = 3 },
                    new { Code = "990726", AlternateCode = "-", Designation = "ELBOW NIPPLE", Location = "3-R-10-C B5", Secteur = 3 },
                    new { Code = "17438689", AlternateCode = "-", Designation = "SEAL", Location = "3-R-10-C B5", Secteur = 3 },
                    new { Code = "990861", AlternateCode = "-", Designation = "SCREW", Location = "3-R-10-C B5", Secteur = 3 },
                    new { Code = "990952", AlternateCode = "971099", Designation = "FLANGE LOCK NUT", Location = "3-R-10-C B2", Secteur = 3 },
                    new { Code = "20586604", AlternateCode = "-", Designation = "FLANGE", Location = "3-R-10-C", Secteur = 3 },
                    new { Code = "469904", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-10-C B1", Secteur = 3 },
                    new { Code = "17429181", AlternateCode = "-", Designation = "ACCELARATOR PEDAL", Location = "3-R-10-D", Secteur = 3 },
                    new { Code = "17218769", AlternateCode = "-", Designation = "PIPE", Location = "3-R-11A", Secteur = 3 },
                    new { Code = "15191761", AlternateCode = "-", Designation = "PIPE SET", Location = "3-R-11A", Secteur = 3 },
                    new { Code = "21061323", AlternateCode = "-", Designation = "VALVE BRIGE", Location = "3-R-11B B1", Secteur = 3 },
                    new { Code = "20784537", AlternateCode = "-", Designation = "GASKET", Location = "3-R-11B B1", Secteur = 3 },
                    new { Code = "24039180", AlternateCode = "-", Designation = "SENSOR", Location = "3-R-11B B1", Secteur = 3 },
                    new { Code = "16825299", AlternateCode = "-", Designation = "PIPE", Location = "3-R-11B", Secteur = 3 },
                    new { Code = "17277977", AlternateCode = "-", Designation = "SHIM", Location = "3-R-11B", Secteur = 3 },
                    new { Code = "983762", AlternateCode = "-", Designation = "HEX SOCKET SCREW", Location = "3-R-11B B1", Secteur = 3 },
                    new { Code = "994451", AlternateCode = "-", Designation = "SCREW", Location = "3-R-11B B2", Secteur = 3 },
                    new { Code = "20855336", AlternateCode = "24017102", Designation = "HOSE", Location = "3-R-11B B1", Secteur = 3 },
                    new { Code = "947760", AlternateCode = "984738", Designation = "FLANGE SCREW", Location = "3-R-11B B1", Secteur = 3 },
                    new { Code = "190714", AlternateCode = "-", Designation = "HOLLOW SCREW", Location = "3-R-11B", Secteur = 3 },
                    new { Code = "1676622", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-11B B2", Secteur = 3 },
                    new { Code = "11127354", AlternateCode = "-", Designation = "PLUG", Location = "3-R-11B B2", Secteur = 3 },
                    new { Code = "466623", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-11B B3", Secteur = 3 },
                    new { Code = "15183609", AlternateCode = "-", Designation = "HOLLOW SCREW", Location = "3-R-11B B3", Secteur = 3 },
                    new { Code = "984331", AlternateCode = "-", Designation = "BALL BEARING", Location = "3-R-11B B4", Secteur = 3 },
                    new { Code = "13949997", AlternateCode = "-", Designation = "CLAMP", Location = "3-R-11B B3", Secteur = 3 },
                    new { Code = "21540602", AlternateCode = "-", Designation = "PRESSURE SENSOR", Location = "3-R-11C B1", Secteur = 3 },
                    new { Code = "13960638", AlternateCode = "-", Designation = "PLUG", Location = "3-R-11C B2", Secteur = 3 },
                    new { Code = "20852764", AlternateCode = "-", Designation = "SEALING RING", Location = "3-R-11C B3", Secteur = 3 },
                    new { Code = "21088049", AlternateCode = "-", Designation = "HOLLOW BOLT BANJO", Location = "3-R-11C B3", Secteur = 3 },
                    new { Code = "20801670", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-11C B6", Secteur = 3 },
                    new { Code = "16872727", AlternateCode = "-", Designation = "DRAIN VALVE", Location = "3-R-11C B8", Secteur = 3 },
                    new { Code = "20532891", AlternateCode = "-", Designation = "GASKET", Location = "3-R-11C B5", Secteur = 3 },
                    new { Code = "20548012", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-11C B5", Secteur = 3 },
                    new { Code = "982721", AlternateCode = "-", Designation = "GASKET", Location = "3-R-11C B5", Secteur = 3 },
                    new { Code = "21364034", AlternateCode = "-", Designation = "GASKET", Location = "3-R-11C B1", Secteur = 3 },
                    new { Code = "17422809", AlternateCode = "-", Designation = "INLET PIPE", Location = "3-R-11C B1", Secteur = 3 },
                    new { Code = "17342619", AlternateCode = "-", Designation = "WASHER", Location = "3-R-11C B1", Secteur = 3 },
                    new { Code = "3594288", AlternateCode = "-", Designation = "VALVE", Location = "3-R-11C B4", Secteur = 3 },
                    new { Code = "991046", AlternateCode = "-", Designation = "SCREW", Location = "3-R-11C B4", Secteur = 3 },
                    new { Code = "7074034", AlternateCode = "-", Designation = "HOLLOW SCREW", Location = "3-R-11C B4", Secteur = 3 },
                    new { Code = "20852765", AlternateCode = "7011996", Designation = "GASKET", Location = "3-R-11C B4", Secteur = 3 },
                    new { Code = "4770428", AlternateCode = "-", Designation = "STRAINE", Location = "3-R-11C B5", Secteur = 3 },
                    new { Code = "21345129", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-R-11C B7", Secteur = 3 },
                    new { Code = "21344756", AlternateCode = "-", Designation = "FLANG SCREW", Location = "3-R-11C B2", Secteur = 3 },
                    new { Code = "976553", AlternateCode = "-", Designation = "ELBOW NIPLLE", Location = "3-R-11C B5", Secteur = 3 },
                    new { Code = "992061", AlternateCode = "-", Designation = "HOLLOW SCREW", Location = "3-R-11C B5", Secteur = 3 },
                    new { Code = "991048", AlternateCode = "-", Designation = "SET", Location = "3-R-11C B4", Secteur = 3 },
                    new { Code = "947620", AlternateCode = "-", Designation = "SET", Location = "3-R-11C B1", Secteur = 3 },
                    new { Code = "4771382", AlternateCode = "16872332", Designation = "GASKET", Location = "3-R-12D", Secteur = 3 },
                    new { Code = "8131154", AlternateCode = "-", Designation = "SEAL", Location = "3-R-12C B2", Secteur = 3 },
                    new { Code = "11037342", AlternateCode = "-", Designation = "RING", Location = "3-R-12C B2", Secteur = 3 },
                    new { Code = "7074033", AlternateCode = "-", Designation = "SCREW", Location = "3-R-12C B2", Secteur = 3 },
                    new { Code = "977015", AlternateCode = "-", Designation = "ORING", Location = "3-R-12C B1", Secteur = 3 },
                    new { Code = "13948610", AlternateCode = "-", Designation = "ORING", Location = "3-R-12C B1", Secteur = 3 },
                    new { Code = "993235", AlternateCode = "-", Designation = "XRING", Location = "3-R-12C B1", Secteur = 3 },
                    new { Code = "11030368", AlternateCode = "-", Designation = "RING", Location = "3-R-12C B1", Secteur = 3 },
                    new { Code = "14013072", AlternateCode = "-", Designation = "HOSE", Location = "3-R-12C B3", Secteur = 3 },
                    new { Code = "15171900", AlternateCode = "-", Designation = "PIPE", Location = "3-R-12C", Secteur = 3 },
                    new { Code = "977901", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-12C B4", Secteur = 3 },
                    new { Code = "3595375", AlternateCode = "-", Designation = "SCREW", Location = "3-R-12C B4", Secteur = 4 },
                    new { Code = "992248", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-12C B4", Secteur = 3 },
                    new { Code = "15030889", AlternateCode = "-", Designation = "OIL PIPE", Location = "3-R-12C", Secteur = 3 },
                    new { Code = "982509", AlternateCode = "-", Designation = "GASKET", Location = "3-R-12C B4", Secteur = 3 },
                    new { Code = "276935", AlternateCode = "-", Designation = "SEAL KIT", Location = "3-R-12C B3", Secteur = 3 },
                    new { Code = "21352841", AlternateCode = "-", Designation = "GASKET", Location = "3-R-12C B2", Secteur = 3 },
                    new { Code = "16891744", AlternateCode = "-", Designation = "ELBOW NIPPLE", Location = "3-R-12C B1", Secteur = 3 },
                    new { Code = "703751", AlternateCode = "-", Designation = "SPRING", Location = "3-R-12C B5", Secteur = 3 },
                    new { Code = "977917", AlternateCode = "-", Designation = "PLUG", Location = "3-R-12C B5", Secteur = 3 },
                    new { Code = "16891126", AlternateCode = "-", Designation = "NIPPLE", Location = "3-R-12C B5", Secteur = 3 },
                    new { Code = "990249", AlternateCode = "-", Designation = "ORING", Location = "3-R-12C B3", Secteur = 3 },
                    new { Code = "20573472", AlternateCode = "-", Designation = "SLEEVE", Location = "3-R-12C B3", Secteur = 3 },
                    new { Code = "16885444", AlternateCode = "-", Designation = "WASHER", Location = "3-R-12C B1", Secteur = 3 },
                    new { Code = "21780376", AlternateCode = "-", Designation = "LOCK", Location = "3-R-12C B5", Secteur = 3 },
                    new { Code = "956990", AlternateCode = "-", Designation = "SNAP RING", Location = "3-R-12C B4", Secteur = 3 },
                    new { Code = "17454143", AlternateCode = "-", Designation = "PIPE", Location = "3-R-12B", Secteur = 3 },
                    new { Code = "11128800", AlternateCode = "-", Designation = "HOSE", Location = "3-R-12B", Secteur = 3 },
                    new { Code = "15194680", AlternateCode = "-", Designation = "HOSE", Location = "3-R-12B", Secteur = 3 },
                    new { Code = "17427991", AlternateCode = "-", Designation = "FILTRE HOUSING", Location = "3-R-12B", Secteur = 3 },
                    new { Code = "17406095", AlternateCode = "-", Designation = "BRACKET", Location = "3-R-12A", Secteur = 3 },
                    new { Code = "20503551", AlternateCode = "-", Designation = "CUSHION", Location = "3-R-12A", Secteur = 3 },
                    new { Code = "23639593", AlternateCode = "-", Designation = "EXHAUST MANI FOLD", Location = "3-R-12A", Secteur = 3 },
                    new { Code = "11158125", AlternateCode = "-", Designation = "ENG ANCAORAGE", Location = "3-R-12A", Secteur = 3 },
                    new { Code = "11418115", AlternateCode = "-", Designation = "SUPPORT", Location = "3-L-1A", Secteur = 3 },
                    new { Code = "15164330", AlternateCode = "-", Designation = "PLANT CARRIER", Location = "3-L-1A", Secteur = 3 },
                    new { Code = "11145256", AlternateCode = "-", Designation = "PRESSURE PLATE", Location = "3-L-1A", Secteur = 3 },
                    new { Code = "11037939", AlternateCode = "-", Designation = "RING GEAR", Location = "3-L7C", Secteur = 3 },
                    new { Code = "15132551", AlternateCode = "-", Designation = "SUN LEAN", Location = "3-L-1A", Secteur = 3 },
                    new { Code = "1650290", AlternateCode = "-", Designation = "RING", Location = "3-L-1B", Secteur = 3 },
                    new { Code = "3595763", AlternateCode = "-", Designation = "CLAMP", Location = "3-L-1B", Secteur = 3 },
                    new { Code = "21980832", AlternateCode = "-", Designation = "OIL LINE", Location = "3-L-1B", Secteur = 3 },
                    new { Code = "11038169", AlternateCode = "-", Designation = "TUBE", Location = "3-L-1B", Secteur = 3 },
                    new { Code = "981733", AlternateCode = "-", Designation = "ORING", Location = "3-L-1B", Secteur = 3 },
                    new { Code = "13951965", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-L-1B B2", Secteur = 3 },
                    new { Code = "15048941", AlternateCode = "-", Designation = "FLASHER UNIT", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "15067332", AlternateCode = "-", Designation = "STELL DISC", Location = "3-L-1C", Secteur = 3 },
                    new { Code = "15067333", AlternateCode = "-", Designation = "STELL DISC", Location = "3-L-1C", Secteur = 3 },
                    new { Code = "20938964", AlternateCode = "-", Designation = "SEALING KIT", Location = "3-L-1C", Secteur = 3 },
                    new { Code = "53021412", AlternateCode = "-", Designation = "JAUG DIPSTICK", Location = "3-L-1C", Secteur = 3 },
                    new { Code = "15090812", AlternateCode = "-", Designation = "GASKET KIT", Location = "3-L-1C / 3-L-11C", Secteur = 3 },
                    new { Code = "1650334", AlternateCode = "-", Designation = "LOCK BRACE", Location = "3-L-1C", Secteur = 3 },
                    new { Code = "15067329", AlternateCode = "-", Designation = "STEEL DISC", Location = "3-L-1C", Secteur = 3 },
                    new { Code = "982193", AlternateCode = "-", Designation = "ORING", Location = "3-L-1C B1", Secteur = 3 },
                    new { Code = "15187349", AlternateCode = "-", Designation = "GLASS", Location = "3-L-1D", Secteur = 3 },
                    new { Code = "15187342", AlternateCode = "-", Designation = "SLIDING WINDOW", Location = "3-L-1D", Secteur = 3 },
                    new { Code = "16232085", AlternateCode = "-", Designation = "CONDENSOR", Location = "3-L-2A", Secteur = 3 },
                    new { Code = "11194606", AlternateCode = "-", Designation = "HOSE ASSEMBLY", Location = "3-L-2A", Secteur = 3 },
                    new { Code = "11036758", AlternateCode = "-", Designation = "PIN", Location = "3-L-2D", Secteur = 3 },
                    new { Code = "11418576", AlternateCode = "-", Designation = "BEARING", Location = "3-L-2D", Secteur = 3 },
                    new { Code = "11418169", AlternateCode = "-", Designation = "NEEDLE BEARING", Location = "3-L-2D", Secteur = 3 },
                    new { Code = "11036761", AlternateCode = "-", Designation = "NEEDLE BEARING", Location = "3-L-2D", Secteur = 3 },
                    new { Code = "15088073", AlternateCode = "-", Designation = "SPRING KIT", Location = "3-L-2D", Secteur = 3 },
                    new { Code = "17236389", AlternateCode = "-", Designation = "GASKET", Location = "3-L-2C", Secteur = 3 },
                    new { Code = "21531072", AlternateCode = "-", Designation = "TEMPERATURE SENSOR", Location = "3-L-2C", Secteur = 3 },
                    new { Code = "15048363", AlternateCode = "-", Designation = "STUB", Location = "3-L-2C", Secteur = 3 },
                    new { Code = "11418392", AlternateCode = "-", Designation = "PIVOT PIN", Location = "3-L-2C", Secteur = 3 },
                    new { Code = "11145309", AlternateCode = "-", Designation = "DOG CLUTCH", Location = "3-L-2C", Secteur = 3 },
                    new { Code = "17236391", AlternateCode = "-", Designation = "GASKET", Location = "3-L-2C", Secteur = 3 },
                    new { Code = "949387", AlternateCode = "-", Designation = "SNAP RING", Location = "3-L-2B B1", Secteur = 3 },
                    new { Code = "1656396", AlternateCode = "-", Designation = "NIPPLE", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "60112981", AlternateCode = "999245", Designation = "FLANGE SCREW", Location = "3-L-2B B2", Secteur = 3 },
                    new { Code = "994470", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-L-2B B3", Secteur = 3 },
                    new { Code = "13231040", AlternateCode = "-", Designation = "THRUST WASHER", Location = "3-L-2B B3", Secteur = 3 },
                    new { Code = "11103066", AlternateCode = "-", Designation = "SPACER RING", Location = "3-L-2B B3", Secteur = 3 },
                    new { Code = "11103065", AlternateCode = "-", Designation = "RING SPACER", Location = "3-L-2B B3", Secteur = 3 },
                    new { Code = "11103062", AlternateCode = "-", Designation = "RING SPACER", Location = "3-L -2B B3", Secteur = 3 },
                    new { Code = "17399899", AlternateCode = "-", Designation = "OIL PIPE", Location = "3-L-2B B3", Secteur = 3 },
                    new { Code = "11057015", AlternateCode = "-", Designation = "FILTER RETAINNER", Location = "3-L-2B B3", Secteur = 3 },
                    new { Code = "17230989", AlternateCode = "-", Designation = "THRUST WASHER", Location = "3-L-2B B2", Secteur = 3 },
                    new { Code = "1036753", AlternateCode = "-", Designation = "THRUST WASHER", Location = "3-L-2B B2", Secteur = 3 },
                    new { Code = "15164133", AlternateCode = "-", Designation = "STUB", Location = "3-L-2B B1", Secteur = 3 },
                    new { Code = "24429502", AlternateCode = "-", Designation = "WASHER", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "53109395", AlternateCode = "17231545", Designation = "PLANET GEAR KIT", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "17433289", AlternateCode = "-", Designation = "SPRING", Location = "3-L-2B B1", Secteur = 3 },
                    new { Code = "958228", AlternateCode = "-", Designation = "O-RING", Location = "3-L-2B B1", Secteur = 3 },
                    new { Code = "17231045", AlternateCode = "-", Designation = "THRUST WASHER", Location = "3-L-2B B2", Secteur = 3 },
                    new { Code = "17445617", AlternateCode = "-", Designation = "BLOCK", Location = "3-L-3A", Secteur = 3 },
                    new { Code = "11033628", AlternateCode = "-", Designation = "XCHANGER VOLVO", Location = "3-L-3-A", Secteur = 3 },
                    new { Code = "11418381", AlternateCode = "17416620", Designation = "SHAFT", Location = "3-L-3-A", Secteur = 3 },
                    new { Code = "17235357", AlternateCode = "-", Designation = "PLANET GEAR KIT", Location = "3-L-3-A", Secteur = 3 },
                    new { Code = "22008355", AlternateCode = "-", Designation = "COVER", Location = "3-L-3-D", Secteur = 3 },
                    new { Code = "15164327", AlternateCode = "-", Designation = "PISTON", Location = "3-L-3-D", Secteur = 3 },
                    new { Code = "15073261", AlternateCode = "-", Designation = "FAN", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "15180349", AlternateCode = "-", Designation = "STRAINEL", Location = "3-L-3-D", Secteur = 3 },
                    new { Code = "11418242", AlternateCode = "-", Designation = "PISTON", Location = "3-L-3-D", Secteur = 3 },
                    new { Code = "16900698", AlternateCode = "75070789", Designation = "COOLANT PUMP A45", Location = "3-L-3-D", Secteur = 3 },
                    new { Code = "17461073", AlternateCode = "-", Designation = "DRIVE SLEEVE", Location = "3-L-3-D", Secteur = 3 },
                    new { Code = "17214352", AlternateCode = "-", Designation = "DRWE SLEEVE", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "11418423", AlternateCode = "-", Designation = "GASKET", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "11418269", AlternateCode = "-", Designation = "GASKET", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "11037927", AlternateCode = "-", Designation = "GASKET", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "15078846", AlternateCode = "-", Designation = "GASKET", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "11038099", AlternateCode = "-", Designation = "GASKET", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "20424052", AlternateCode = "-", Designation = "GASKET", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "945895", AlternateCode = "-", Designation = "HEXAGON NUT", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "17535118", AlternateCode = "-", Designation = "FILTER RETAINNER", Location = "3-L-3-B", Secteur = 3 },
                    new { Code = "8131145", AlternateCode = "-", Designation = "FILTER RETAINNER", Location = "3-L-3-B B1", Secteur = 3 },
                    new { Code = "11445263", AlternateCode = "-", Designation = "O-RING", Location = "3-L-3-B B1", Secteur = 3 },
                    new { Code = "17224375", AlternateCode = "-", Designation = "GASKET", Location = "3-L-3-B", Secteur = 3 },
                    new { Code = "11054692", AlternateCode = "-", Designation = "VALVE", Location = "3-L-3-B B1", Secteur = 3 },
                    new { Code = "6775550", AlternateCode = "14213266", Designation = "FITTING", Location = "3-L-3-B", Secteur = 3 },
                    new { Code = "16879164", AlternateCode = "-", Designation = "OIL FILTER PIPE", Location = "3-L-3-B", Secteur = 3 },
                    new { Code = "53426822", AlternateCode = "-", Designation = "CLUTCH HUB", Location = "3-L-4-D", Secteur = 3 },
                    new { Code = "17473344", AlternateCode = "-", Designation = "SHIM", Location = "3-L-4-D", Secteur = 3 },
                    new { Code = "11144144", AlternateCode = "-", Designation = "BEARING WASHER", Location = "3-L-4-D", Secteur = 3 },
                    new { Code = "11144145", AlternateCode = "-", Designation = "BEARING NEEDLE", Location = "3-L-4-D", Secteur = 3 },
                    new { Code = "11144136", AlternateCode = "-", Designation = "SHIM", Location = "3-L-4-D", Secteur = 3 },
                    new { Code = "16870852", AlternateCode = "-", Designation = "HOSE HYDRAULIC", Location = "3-L-4-D", Secteur = 3 },
                    new { Code = "11144149", AlternateCode = "-", Designation = "BEARING", Location = "3-L-4-D", Secteur = 3 },
                    new { Code = "17221452", AlternateCode = "-", Designation = "HOSE ENSEMBLY", Location = "3-L-4-D", Secteur = 4 },
                    new { Code = "17481247", AlternateCode = "-", Designation = "SWITCH", Location = "3-L-4-C", Secteur = 3 },
                    new { Code = "15090261", AlternateCode = "-", Designation = "INDUCTION SENSOR", Location = "3-L-4-C", Secteur = 3 },
                    new { Code = "15017577", AlternateCode = "-", Designation = "COVER PLATE", Location = "3-L-4-C", Secteur = 3 },
                    new { Code = "11114129", AlternateCode = "-", Designation = "OIL FILLER PIPE", Location = "3-L-4-C", Secteur = 3 },
                    new { Code = "5490067", AlternateCode = "-", Designation = "NUT", Location = "3-L-4-C", Secteur = 3 },
                    new { Code = "977117", AlternateCode = "-", Designation = "HEX SOCKET SCREW", Location = "3-L-4-C", Secteur = 3 },
                    new { Code = "979255", AlternateCode = "-", Designation = "HEX SOCKET SCREW", Location = "3-L-4-C", Secteur = 3 },
                    new { Code = "997455", AlternateCode = "-", Designation = "HEXAGON SCREW", Location = "3-L-4-C B1", Secteur = 3 },
                    new { Code = "979819", AlternateCode = "-", Designation = "HEX SOCKET BOLT", Location = "3-L-4-C B1", Secteur = 3 },
                    new { Code = "11144223", AlternateCode = "-", Designation = "PLUG", Location = "3-L-4-C B1", Secteur = 3 },
                    new { Code = "11419510", AlternateCode = "-", Designation = "NUT", Location = "3-L-4-C B1", Secteur = 3 },
                    new { Code = "16846005", AlternateCode = "-", Designation = "CAP", Location = "3-L-4-C", Secteur = 3 },
                    new { Code = "11145300", AlternateCode = "-", Designation = "COMPANION FLANGE", Location = "3-L-4-B", Secteur = 3 },
                    new { Code = "17259282", AlternateCode = "-", Designation = "DIFFERENTIAL SIDE GE", Location = "3-L-4-B", Secteur = 3 },
                    new { Code = "17487378", AlternateCode = "-", Designation = "SELECTOR FORK", Location = "3-L-4-B", Secteur = 3 },
                    new { Code = "17473316", AlternateCode = "-", Designation = "BEARING SUPPORT", Location = "3-L-4-B", Secteur = 3 },
                    new { Code = "11198283", AlternateCode = "-", Designation = "ANCHRAGE", Location = "3-L-4-A", Secteur = 3 },
                    new { Code = "11121210", AlternateCode = "-", Designation = "STAY", Location = "3-L-4-A", Secteur = 3 },
                    new { Code = "11198282", AlternateCode = "-", Designation = "ANCHRAGE", Location = "3-L-4-A", Secteur = 3 },
                    new { Code = "21426900", AlternateCode = "-", Designation = "COVER", Location = "3-L-4-A", Secteur = 3 },
                    new { Code = "53036068", AlternateCode = "-", Designation = "DIFFERENTIAL HOUSING", Location = "3-L-5-A", Secteur = 3 },
                    new { Code = "11144121", AlternateCode = "-", Designation = "DIFFENTIAL HOUSING", Location = "3-L-5-A", Secteur = 3 },
                    new { Code = "17498202", AlternateCode = "-", Designation = "BUSH", Location = "3-L-5-B", Secteur = 3 },
                    new { Code = "60113128", AlternateCode = "-", Designation = "SCREW", Location = "3-L-5-B", Secteur = 3 },
                    new { Code = "13979275", AlternateCode = "-", Designation = "SCREW", Location = "3-L-5-B", Secteur = 3 },
                    new { Code = "60113110", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-L-5-B", Secteur = 3 },
                    new { Code = "11419511", AlternateCode = "-", Designation = "COVER PLATE", Location = "3-L-5-B", Secteur = 3 },
                    new { Code = "17477984", AlternateCode = "-", Designation = "SHIM", Location = "3-L-5-B", Secteur = 3 },
                    new { Code = "11423761", AlternateCode = "-", Designation = "OIL LEVEL SENSOR", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "22066002", AlternateCode = "-", Designation = "BRACKET", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "11030296", AlternateCode = "-", Designation = "SHIM", Location = "3-L-10B", Secteur = 3 },
                    new { Code = "11144225", AlternateCode = "-", Designation = "GEAR", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "17501718", AlternateCode = "-", Designation = "ROLLER BEARING", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "1656393", AlternateCode = "-", Designation = "MAGNET", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "997453", AlternateCode = "-", Designation = "HEXAGON SCREW", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "16821033", AlternateCode = "-", Designation = "SPRING", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "11716737", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-5-C", Secteur = 3 },
                    new { Code = "11144171", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-5-C B1", Secteur = 3 },
                    new { Code = "17473318", AlternateCode = "-", Designation = "BEARING COVER", Location = "3-L-5D", Secteur = 3 },
                    new { Code = "17473315", AlternateCode = "-", Designation = "BEARING COVER", Location = "3-L-5D", Secteur = 3 },
                    new { Code = "17487380", AlternateCode = "-", Designation = "COVER", Location = "3-L-5D", Secteur = 3 },
                    new { Code = "20745961", AlternateCode = "-", Designation = "OIL COOLLER", Location = "3-L-6D", Secteur = 3 },
                    new { Code = "20700516", AlternateCode = "-", Designation = "OIL COOLER", Location = "3-L-6D", Secteur = 3 },
                    new { Code = "17454932", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "3-L-6C", Secteur = 3 },
                    new { Code = "11195856", AlternateCode = "-", Designation = "BEARING KIT", Location = "3-L-6C", Secteur = 3 },
                    new { Code = "17441807", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "3-L-6C", Secteur = 3 },
                    new { Code = "17210356", AlternateCode = "-", Designation = "O-RING", Location = "3-L-6B B1", Secteur = 3 },
                    new { Code = "13965857", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-6B B1", Secteur = 3 },
                    new { Code = "990743", AlternateCode = "-", Designation = "O-RING", Location = "3-L-6B B1", Secteur = 3 },
                    new { Code = "17089737", AlternateCode = "-", Designation = "SEAL KIT", Location = "3-L-6B B1", Secteur = 3 },
                    new { Code = "976112", AlternateCode = "-", Designation = "O-RING", Location = "3-L-6B B1", Secteur = 3 },
                    new { Code = "13945512", AlternateCode = "-", Designation = "O-RING", Location = "3-L-6B B1", Secteur = 3 },
                    new { Code = "22347197", AlternateCode = "-", Designation = "HOSE", Location = "3-L-6B", Secteur = 3 },
                    new { Code = "16830941", AlternateCode = "-", Designation = "WATER PIPE", Location = "3-L-6B", Secteur = 3 },
                    new { Code = "11418137", AlternateCode = "-", Designation = "BUSHING", Location = "3-L-2D", Secteur = 3 },
                    new { Code = "20538793", AlternateCode = "-", Designation = "GASKET SEALING", Location = "3-L-6B", Secteur = 3 },
                    new { Code = "15089728", AlternateCode = "-", Designation = "SEALING KIT", Location = "3-L-6B B1", Secteur = 3 },
                    new { Code = "17253221", AlternateCode = "-", Designation = "FUEL HOSE", Location = "3-L-6A", Secteur = 3 },
                    new { Code = "17215151", AlternateCode = "-", Designation = "PRESURE HOSE", Location = "3-L-6A", Secteur = 3 },
                    new { Code = "23532368", AlternateCode = "21991157", Designation = "AIR VALVE", Location = "3-L-7B", Secteur = 3 },
                    new { Code = "11030233", AlternateCode = "-", Designation = "COVER", Location = "3-L-7B", Secteur = 3 },
                    new { Code = "22504359", AlternateCode = "-", Designation = "STARTER ELEMENT", Location = "3-L-7B", Secteur = 3 },
                    new { Code = "21473105", AlternateCode = "-", Designation = "VIBRATION DAMPER", Location = "3-L-7B", Secteur = 3 },
                    new { Code = "17419439", AlternateCode = "-", Designation = "PUMP UNIT", Location = "3-L-7B", Secteur = 3 },
                    new { Code = "54706081", AlternateCode = "17483600", Designation = "PUMP", Location = "3-L-7A", Secteur = 3 },
                    new { Code = "24251418", AlternateCode = "-", Designation = "EXHAUST MANIFOLD", Location = "3-L-7A", Secteur = 3 },
                    new { Code = "22411770", AlternateCode = "-", Designation = "OIL PUMP", Location = "3-L-7D", Secteur = 3 },
                    new { Code = "22889891", AlternateCode = "-", Designation = "ACTUATOR KIT", Location = "3-L-7C", Secteur = 3 },
                    new { Code = "16819626", AlternateCode = "-", Designation = "ACTUATOR KIT", Location = "3-L-7C", Secteur = 3 },
                    new { Code = "17252955", AlternateCode = "-", Designation = "FUEL PIPE", Location = "3-L7C", Secteur = 3 },
                    new { Code = "53109422", AlternateCode = "-", Designation = "PLANET GEAR KIT", Location = "3-L-8A", Secteur = 3 },
                    new { Code = "24070789", AlternateCode = "22197705", Designation = "COOLANT PUMP", Location = "3-L-8D", Secteur = 3 },
                    new { Code = "22899626", AlternateCode = "22562647", Designation = "PRESSURE SENSOR", Location = "3-L-8C", Secteur = 3 },
                    new { Code = "23307414", AlternateCode = "23307415", Designation = "VACCUM SWITCH", Location = "3-L-8C", Secteur = 3 },
                    new { Code = "13947975", AlternateCode = "-", Designation = "HOLLOW SCREW", Location = "3-L-8C B1", Secteur = 3 },
                    new { Code = "21185132", AlternateCode = "-", Designation = "SEAL", Location = "3-L-8C B1", Secteur = 3 },
                    new { Code = "21423788", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-8C B1", Secteur = 3 },
                    new { Code = "22658275", AlternateCode = "-", Designation = "RUBBER MOULDING", Location = "3-L-8C B3", Secteur = 3 },
                    new { Code = "11037971", AlternateCode = "-", Designation = "SPRING", Location = "3-L-8C B3", Secteur = 3 },
                    new { Code = "1547252", AlternateCode = "-", Designation = "O-RING", Location = "3-L-8C B2", Secteur = 3 },
                    new { Code = "20551483", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-8C B2", Secteur = 3 },
                    new { Code = "22276871", AlternateCode = "-", Designation = "SEALING", Location = "3-L-8C B1", Secteur = 3 },
                    new { Code = "21103569", AlternateCode = "21415427", Designation = "RUBBER", Location = "3-L-8C B3", Secteur = 3 },
                    new { Code = "21634017", AlternateCode = "-", Designation = "PRESSURE SENSOR", Location = "3-L-8C", Secteur = 3 },
                    new { Code = "968826", AlternateCode = "-", Designation = "SNAP RIG", Location = "3-L-8C", Secteur = 3 },
                    new { Code = "17228361", AlternateCode = "-", Designation = "HYDRAULIC PUMP", Location = "3-L-8B", Secteur = 3 },
                    new { Code = "15085655", AlternateCode = "-", Designation = "PIPE SET", Location = "3-L-8B", Secteur = 3 },
                    new { Code = "20734156", AlternateCode = "-", Designation = "SEALING STRIP SUM", Location = "3-L-8B", Secteur = 3 },
                    new { Code = "16866398", AlternateCode = "-", Designation = "FUEL HOSE", Location = "3-L-8B", Secteur = 3 },
                    new { Code = "991044", AlternateCode = "-", Designation = "O-RING", Location = "3-L-9B", Secteur = 3 },
                    new { Code = "17225060", AlternateCode = "-", Designation = "KIT", Location = "3-L-9B", Secteur = 3 },
                    new { Code = "22035664", AlternateCode = "-", Designation = "TEMPERATURE SENSOR", Location = "3-L-9B", Secteur = 3 },
                    new { Code = "16688293", AlternateCode = "-", Designation = "HOSE", Location = "3-L-9B", Secteur = 3 },
                    new { Code = "22422785", AlternateCode = "-", Designation = "SENSOR", Location = "3-L-9B", Secteur = 3 },
                    new { Code = "21468471", AlternateCode = "-", Designation = "PIPE", Location = "3-L-9A", Secteur = 3 },
                    new { Code = "23720222", AlternateCode = "-", Designation = "TURBO CHARGER", Location = "3-L-9A", Secteur = 3 },
                    new { Code = "11194650", AlternateCode = "-", Designation = "HYD PUMP", Location = "3-L-9A", Secteur = 3 },
                    new { Code = "20799996", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-9C B3", Secteur = 3 },
                    new { Code = "20723207", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-9C B2", Secteur = 3 },
                    new { Code = "13948981", AlternateCode = "-", Designation = "O-RING", Location = "O-RING", Secteur = 3 },
                    new { Code = "4804167", AlternateCode = "-", Designation = "GASKET", Location = "3-L-9C B1", Secteur = 3 },
                    new { Code = "4771378", AlternateCode = "-", Designation = "SPACER RING", Location = "3-L-9C B1", Secteur = 3 },
                    new { Code = "977030", AlternateCode = "-", Designation = "O-RING", Location = "3-L-9C B1", Secteur = 3 },
                    new { Code = "20883460", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-9C B3", Secteur = 3 },
                    new { Code = "4771380", AlternateCode = "-", Designation = "SPACER RING", Location = "3-L-9C B5", Secteur = 3 },
                    new { Code = "11063843", AlternateCode = "-", Designation = "PIPE", Location = "3-L-9C B5", Secteur = 3 },
                    new { Code = "984816", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-L-9C B4", Secteur = 3 },
                    new { Code = "4771381", AlternateCode = "-", Designation = "WASHER", Location = "3-L-9C B4", Secteur = 3 },
                    new { Code = "20520607", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-9C B3", Secteur = 3 },
                    new { Code = "21420336", AlternateCode = "-", Designation = "CONNECTION PIPE", Location = "3-L-9D", Secteur = 3 },
                    new { Code = "21479276", AlternateCode = "21422765", Designation = "TENSIONNER", Location = "3-L-9D", Secteur = 3 },
                    new { Code = "21422767", AlternateCode = "20762060", Designation = "BELT TENSIONNER", Location = "3-L-9D", Secteur = 3 },
                    new { Code = "21717627", AlternateCode = "-", Designation = "DUST COVER", Location = "3-L-10C B2", Secteur = 3 },
                    new { Code = "13949747", AlternateCode = "-", Designation = "CLAMP", Location = "3-L-10C B2", Secteur = 3 },
                    new { Code = "15137857", AlternateCode = "-", Designation = "BRACKET", Location = "3-L-10C B2", Secteur = 3 },
                    new { Code = "990823", AlternateCode = "-", Designation = "GASKET", Location = "3-L-10C B1", Secteur = 3 },
                    new { Code = "992065", AlternateCode = "-", Designation = "O-RING", Location = "3-L-10C B1", Secteur = 3 },
                    new { Code = "13943472", AlternateCode = "-", Designation = "CLAMP", Location = "3-L-10C B1", Secteur = 3 },
                    new { Code = "17262168", AlternateCode = "-", Designation = "HAND BRAKE", Location = "3-L-10C", Secteur = 3 },
                    new { Code = "20815558", AlternateCode = "-", Designation = "SEALING STRIP", Location = "3-L-10C", Secteur = 3 },
                    new { Code = "981664", AlternateCode = "-", Designation = "CLAMP", Location = "3-L-10C B1", Secteur = 3 },
                    new { Code = "13949746", AlternateCode = "-", Designation = "CLAMP", Location = "3-L-10C B2", Secteur = 3 },
                    new { Code = "990178", AlternateCode = "-", Designation = "CLAMP", Location = "3-L-10C B2", Secteur = 3 },
                    new { Code = "977599", AlternateCode = "-", Designation = "CLAMP", Location = "3-L-10C B1", Secteur = 3 },
                    new { Code = "22950501", AlternateCode = "-", Designation = "BELT TENSIONNER", Location = "3-L-10D", Secteur = 3 },
                    new { Code = "22081685", AlternateCode = "-", Designation = "IDLER GEAR", Location = "2-L-5-C", Secteur = 2 },
                    new { Code = "11110737", AlternateCode = "-", Designation = "PRESSURE PLATE", Location = "3-L-10B", Secteur = 3 },
                    new { Code = "23385975", AlternateCode = "-", Designation = "FF", Location = "3-L-10B", Secteur = 3 },
                    new { Code = "11127393", AlternateCode = "-", Designation = "GASKET", Location = "3-L-10B", Secteur = 3 },
                    new { Code = "17364301", AlternateCode = "-", Designation = "OIL FILTER HOUSING", Location = "3-L-10B", Secteur = 3 },
                    new { Code = "11145310", AlternateCode = "-", Designation = "HK", Location = "3-L-10B", Secteur = 3 },
                    new { Code = "20711957", AlternateCode = "-", Designation = "RING GEAR", Location = "3-L-10B", Secteur = 3 },
                    new { Code = "55052694", AlternateCode = "11423474", Designation = "STARTER MOTOR", Location = "3-L-10A", Secteur = 3 },
                    new { Code = "11200628", AlternateCode = "-", Designation = "WIPPER BLANDE", Location = "3-L-11D", Secteur = 3 },
                    new { Code = "17352315", AlternateCode = "-", Designation = "PIPE SET", Location = "3-L-11A", Secteur = 3 },
                    new { Code = "17214077", AlternateCode = "-", Designation = "OIL RETURN PIPE", Location = "3-L-11A", Secteur = 3 },
                    new { Code = "11447061", AlternateCode = "-", Designation = "DELIVERY PIPE", Location = "3-L-11B", Secteur = 3 },
                    new { Code = "16850310", AlternateCode = "-", Designation = "COOLING COIL", Location = "3-L-11B", Secteur = 3 },
                    new { Code = "17308860", AlternateCode = "17236615", Designation = "SEALING KIT", Location = "3-L-11B", Secteur = 3 },
                    new { Code = "21497512", AlternateCode = "-", Designation = "GASKET", Location = "3-L-11B", Secteur = 3 },
                    new { Code = "21456239", AlternateCode = "-", Designation = "BEARING", Location = "3-L-11C", Secteur = 3 },
                    new { Code = "20547257", AlternateCode = "-", Designation = "BEARING", Location = "3-L-11C", Secteur = 3 },
                    new { Code = "17220634", AlternateCode = "-", Designation = "OIL DIPSTICK", Location = "3-L-11C", Secteur = 3 },
                    new { Code = "17254302", AlternateCode = "-", Designation = "TEMPERATURE", Location = "3-L-11C", Secteur = 3 },
                    new { Code = "22134242", AlternateCode = "-", Designation = "COOLLER", Location = "3-L-12A", Secteur = 3 },
                    new { Code = "16801897", AlternateCode = "-", Designation = "GASKET", Location = "3-L-12A", Secteur = 3 },
                    new { Code = "17429683", AlternateCode = "-", Designation = "COOLANT PIPE", Location = "3-L-12A", Secteur = 3 },
                    new { Code = "11712793", AlternateCode = "-", Designation = "GASKET", Location = "3-L-12B", Secteur = 3 },
                    new { Code = "11999931", AlternateCode = "-", Designation = "RESERVOIR", Location = "3-L-12B", Secteur = 3 },
                    new { Code = "21119083", AlternateCode = "-", Designation = "GASKET", Location = "3-L-12C", Secteur = 3 },
                    new { Code = "16924751", AlternateCode = "-", Designation = "COOLANT PIPE", Location = "3-L-12C", Secteur = 3 },
                    new { Code = "16905469", AlternateCode = "-", Designation = "GASKET", Location = "3-L-12C", Secteur = 3 },
                    new { Code = "11707085", AlternateCode = "-", Designation = "VALVE", Location = "3-L-12C", Secteur = 3 },
                    new { Code = "11118857", AlternateCode = "-", Designation = "FILLER CAP", Location = "3-L-12C", Secteur = 3 },
                    new { Code = "16905466", AlternateCode = "-", Designation = "GASKET", Location = "3-L-12C", Secteur = 3 },
                    new { Code = "21302234", AlternateCode = "-", Designation = "GASKET", Location = "3-L-12C", Secteur = 3 },
                    new { Code = "16872333", AlternateCode = "-", Designation = "GASKET", Location = "3-L-12D", Secteur = 3 },
                    new { Code = "21575727", AlternateCode = "-", Designation = "GASKET", Location = "3-L-12D", Secteur = 3 },
                    new { Code = "17448737", AlternateCode = "-", Designation = "JAUGE", Location = "3-L-12D", Secteur = 3 },
                    new { Code = "270950", AlternateCode = "-", Designation = "SEALING", Location = "3-L-5B", Secteur = 3 },
                    new { Code = "21637266", AlternateCode = "-", Designation = "ROCKER ARM", Location = "3-L-5B", Secteur = 3 },
                    new { Code = "21881195", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-5C", Secteur = 3 },
                    new { Code = "21209650", AlternateCode = "-", Designation = "PLUG", Location = "3-L-5A", Secteur = 3 },
                    new { Code = "20898010", AlternateCode = "-", Designation = "PISTON BUSHING", Location = "3-L-5C", Secteur = 3 },
                    new { Code = "21054681", AlternateCode = "-", Designation = "COVER", Location = "3-R-8C", Secteur = 3 },
                    new { Code = "17200834", AlternateCode = "-", Designation = "SEALING RING", Location = "3-L-3C", Secteur = 3 },
                    new { Code = "15168735", AlternateCode = "-", Designation = "RING GEAR", Location = "3-R-5A", Secteur = 3 },
                    new { Code = "8131198", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "1-L-1C", Secteur = 3 },
                    new { Code = "17484267", AlternateCode = "-", Designation = "SUPPORT", Location = "3-L-3D", Secteur = 3 },
                    new { Code = "17238321", AlternateCode = "-", Designation = "CONTROL SYSTEME", Location = "3-R-6A", Secteur = 3 },
                    new { Code = "518-2319", AlternateCode = "-", Designation = "BOLT", Location = "7-L-3D", Secteur = 7 },
                    new { Code = "5217925", AlternateCode = "-", Designation = "NUT", Location = "7-L-3D", Secteur = 7 },
                    new { Code = "5440654", AlternateCode = "-", Designation = "GUARD DIRT", Location = "7-L-3D", Secteur = 7 },
                    new { Code = "538-3559", AlternateCode = "-", Designation = "THROTTLE", Location = "7-L-3D", Secteur = 7 },
                    new { Code = "266-7634", AlternateCode = "-", Designation = "CONT GP", Location = "7-L-3D", Secteur = 7 },
                    new { Code = "271-8528", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "581-0049", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "5370219", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "575-7317", AlternateCode = "-", Designation = "PIN", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0304", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-2986", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-2981", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "581-0050", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-1342", AlternateCode = "-", Designation = "RESSOR", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "555-9859", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-2880", AlternateCode = "-", Designation = "SEAL", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0680", AlternateCode = "-", Designation = "BEARING", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-4488", AlternateCode = "-", Designation = "BEARING", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0220", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-4529", AlternateCode = "-", Designation = "SEAL", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-3879", AlternateCode = "-", Designation = "ROLLER", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "577-6832", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-3026", AlternateCode = "-", Designation = "RETAIMER", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0700", AlternateCode = "-", Designation = "BEARING", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "581-0051", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "555-9858", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0439", AlternateCode = "-", Designation = "BEARING", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "548-6255", AlternateCode = "-", Designation = "RETAINER", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-4492", AlternateCode = "-", Designation = "BEARING", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0222", AlternateCode = "-", Designation = "RETAINER", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0064", AlternateCode = "-", Designation = "GASKET", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-4165", AlternateCode = "-", Designation = "RETAINER", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-1333", AlternateCode = "-", Designation = "SLEVE", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0226", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "536-2393", AlternateCode = "-", Designation = "BEARING", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "537-0184", AlternateCode = "-", Designation = "WASHER", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "555-9854", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3C", Secteur = 7 },
                    new { Code = "521-7533", AlternateCode = "-", Designation = "VALVE", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "5202594", AlternateCode = "-", Designation = "BOLT", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "5186593", AlternateCode = "-", Designation = "NUT", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "537-0565", AlternateCode = "-", Designation = "SHIM", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "537-1209", AlternateCode = "-", Designation = "UMP GD FUEL INJECTION", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "536-2225", AlternateCode = "-", Designation = "DISC", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "534-6360", AlternateCode = "-", Designation = "BEARNG COVER", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "518-5365", AlternateCode = "-", Designation = "SEAL-SEM", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "523-1633", AlternateCode = "-", Designation = "CONNECTOR-SEM", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "5P3490", AlternateCode = "-", Designation = "BEARING", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "3289669", AlternateCode = "-", Designation = "WASHER", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "553-3545", AlternateCode = "-", Designation = "BOLT", Location = "7-L-3B", Secteur = 7 },
                    new { Code = "537-1524", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "572-1419", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "5182321", AlternateCode = "-", Designation = "BOLT", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "5362392", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "537-1523", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "536-2391", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "573-4752", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "5371051", AlternateCode = "-", Designation = "PUMP GP", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "548-6390", AlternateCode = "-", Designation = "GEAR", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "537-0514", AlternateCode = "-", Designation = "SHITTER", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "536-2228", AlternateCode = "-", Designation = "DISC", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "5383177", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "548-6417", AlternateCode = "-", Designation = "GEAR", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "533-7924", AlternateCode = "-", Designation = "MOTOR", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "533-7927", AlternateCode = "-", Designation = "MOTOR GP PAN", Location = "7-L-4B", Secteur = 7 },
                    new { Code = "552-2761", AlternateCode = "-", Designation = "PULLEY", Location = "7-L-4D", Secteur = 7 },
                    new { Code = "536-2962", AlternateCode = "-", Designation = "ALTERNATOR", Location = "7-L-4D", Secteur = 7 },
                    new { Code = "536-7903", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4D", Secteur = 7 },
                    new { Code = "538-3083", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4D", Secteur = 7 },
                    new { Code = "6177323", AlternateCode = "-", Designation = "DISC", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "8X-5108", AlternateCode = "-", Designation = "BEARING SLEEVE", Location = "7-L-4D", Secteur = 7 },
                    new { Code = "552-9688", AlternateCode = "-", Designation = "COUPLING", Location = "7-L-4D", Secteur = 7 },
                    new { Code = "580-6021", AlternateCode = "-", Designation = "SLEEVE", Location = "7-L-4D", Secteur = 7 },
                    new { Code = "536-2507", AlternateCode = "-", Designation = "PUMP GP", Location = "7-L-4D", Secteur = 7 },
                    new { Code = "5776-734", AlternateCode = "-", Designation = "SEAL", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "522-0519", AlternateCode = "-", Designation = "O-RING", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "6177321", AlternateCode = "-", Designation = "DISC", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "641-8974", AlternateCode = "-", Designation = "SEAL RING", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "580-4269", AlternateCode = "-", Designation = "BELT", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "5189600", AlternateCode = "-", Designation = "BELT", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "599-4361", AlternateCode = "-", Designation = "GASKET", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "536-4490", AlternateCode = "-", Designation = "BEARING", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "599-4358", AlternateCode = "-", Designation = "GASKET", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "536-2731", AlternateCode = "-", Designation = "DISC", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "536-2984", AlternateCode = "-", Designation = "SHIM", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "555-9855", AlternateCode = "-", Designation = "SHIM", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "5757318", AlternateCode = "-", Designation = "BOLT", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "53-0103", AlternateCode = "-", Designation = "WASHER", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "537-0221", AlternateCode = "-", Designation = "RING", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "548-6413", AlternateCode = "-", Designation = "WASHER", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "5362819", AlternateCode = "-", Designation = "PLATE", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "544-0657", AlternateCode = "-", Designation = "RETAINER", Location = "7-L-4C", Secteur = 7 },
                    new { Code = "580-4299", AlternateCode = "-", Designation = "TURBO CHARGER", Location = "7-L-5A", Secteur = 7 },
                    new { Code = "552-2764", AlternateCode = "-", Designation = ".", Location = "7-L-5A", Secteur = 7 },
                    new { Code = "5185505", AlternateCode = "-", Designation = ".", Location = "7-L-5A", Secteur = 7 },
                    new { Code = "5185488", AlternateCode = "-", Designation = "PIN", Location = "7-L-5A", Secteur = 7 },
                    new { Code = "521-7525", AlternateCode = "-", Designation = "BRAKE GP", Location = "7-L-5A", Secteur = 7 },
                    new { Code = "540-2681", AlternateCode = "-", Designation = "DEMAREUR", Location = "7-L-5A", Secteur = 7 },
                    new { Code = "362-1268", AlternateCode = "-", Designation = "PIN", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "537-1642", AlternateCode = "-", Designation = "BEARING", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "5371437", AlternateCode = "-", Designation = "PISTON", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "536-3878", AlternateCode = "-", Designation = "ROLLER", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "552-2609", AlternateCode = "-", Designation = "PLATE", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "536-2732", AlternateCode = "-", Designation = "DISC", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "5182324", AlternateCode = "-", Designation = "BOLT", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "552-2631", AlternateCode = "-", Designation = "CASE", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "565-8895", AlternateCode = "-", Designation = "ALTERNATOR", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "518-8191", AlternateCode = "-", Designation = "BEARING", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "517-4984", AlternateCode = "-", Designation = "PISTON", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "533-3475", AlternateCode = "-", Designation = "VALVE GP", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "548-6414", AlternateCode = "-", Designation = "PISTON", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "580-4262", AlternateCode = "-", Designation = "PUMP GP WATER", Location = "7-L-5B", Secteur = 7 },
                    new { Code = "518-2311", AlternateCode = "-", Designation = "BOLT", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "535-8195", AlternateCode = "-", Designation = "SHIM", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "522-0522", AlternateCode = "-", Designation = "GASKET", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "537-0101", AlternateCode = "-", Designation = "WSHER", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "537-0452", AlternateCode = "-", Designation = "SHIM", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "536-2878", AlternateCode = "-", Designation = "SEAL", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "536-4645", AlternateCode = "-", Designation = "GASKET KIT", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "535-9194", AlternateCode = "-", Designation = "SHIM", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "518-5373", AlternateCode = "-", Designation = "LOCK NUT", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "536-2158", AlternateCode = "-", Designation = "PLATE", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "548-6671", AlternateCode = "-", Designation = "BOLT", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "519-9686", AlternateCode = "-", Designation = "BOLT BANJO", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "523-1635", AlternateCode = "-", Designation = "GASKET", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "537-0247", AlternateCode = "-", Designation = "GASKET", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "559-0222", AlternateCode = "-", Designation = "GASKET", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "57-0149", AlternateCode = "-", Designation = "SEAL O-RING", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "53109420", AlternateCode = "-", Designation = "PLANET GEAR KIT", Location = "3-R-8-A", Secteur = 3 },
                    new { Code = "21012985", AlternateCode = "-", Designation = "HUB", Location = "2-R-5-C", Secteur = 2 },
                    new { Code = "11127950", AlternateCode = "-", Designation = "GEAR", Location = "3-L-2-D", Secteur = 3 },
                    new { Code = "21054149", AlternateCode = "-", Designation = "BALL SOCKET", Location = "3-R-2-B B1", Secteur = 3 },
                    new { Code = "984865", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "1-L-1-C", Secteur = 1 },
                    new { Code = "53981654", AlternateCode = "-", Designation = "HOUSING", Location = "3-L-7-A", Secteur = 3 },
                    new { Code = "20708889", AlternateCode = "-", Designation = "PRESSURE PIPE", Location = "3-L-3-C", Secteur = 3 },
                    new { Code = "22056437", AlternateCode = "-", Designation = "INLET MANIFOLD", Location = "3-L-10-A", Secteur = 3 },
                    new { Code = "17480800", AlternateCode = "-", Designation = "OIL FILLER PIPE", Location = "1-R-1-B", Secteur = 3 },
                    new { Code = "966790", AlternateCode = "-", Designation = "HEX SOCKET SCREW", Location = "2-L-6-B", Secteur = 1 },
                    new { Code = "537-0453", AlternateCode = "-", Designation = "GASKET", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "517-7856", AlternateCode = "-", Designation = "SHIM", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "518-2053", AlternateCode = "-", Designation = "SHIM", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "536-4541", AlternateCode = "-", Designation = "RETAINER", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "521-2250", AlternateCode = "-", Designation = "BOLT", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "537-0227", AlternateCode = "-", Designation = "RETAINER", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "2H-3088", AlternateCode = "-", Designation = "SEAL-O-RING", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "537-0090", AlternateCode = "-", Designation = "O-RING", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "264-4297", AlternateCode = "-", Designation = "SENSOR TEMP", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "536-2224", AlternateCode = "-", Designation = "DISC", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "5182326", AlternateCode = "-", Designation = "BOLT", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "521-0314", AlternateCode = "-", Designation = "SEAL", Location = "7-L-5C", Secteur = 7 },
                    new { Code = "5564779", AlternateCode = "-", Designation = "CYLINDER", Location = "7-L-4A", Secteur = 7 },
                    new { Code = "5529685", AlternateCode = "-", Designation = "HOSE", Location = "7-L-4A", Secteur = 7 },
                    new { Code = "5537689", AlternateCode = "-", Designation = "PIN", Location = "7-L-4A", Secteur = 7 },
                    new { Code = "517-7557", AlternateCode = "-", Designation = "SUPPORT", Location = "7-L-4A", Secteur = 7 },
                    new { Code = "538-5918", AlternateCode = "-", Designation = "JOINT GP", Location = "7-L-4A", Secteur = 7 },
                    new { Code = "553-7576", AlternateCode = "-", Designation = "SHAFT GP", Location = "7-L-4A", Secteur = 7 },
                    new { Code = "5537724", AlternateCode = "-", Designation = "PIN", Location = "7-L-4A", Secteur = 7 },
                    new { Code = "548-3546", AlternateCode = "-", Designation = "STARTER", Location = "7-L-4A", Secteur = 7 },
                    new { Code = "431-4609", AlternateCode = "-", Designation = "PLATE", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "6Y-2540", AlternateCode = "-", Designation = "CUP ROLLER", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "518-5269", AlternateCode = "-", Designation = "MOTOR GP FAN", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "2D-9455", AlternateCode = "-", Designation = "CONE ROLLER BEARING", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "536-45901537-1479", AlternateCode = "-", Designation = "SOLENOID", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "2D-9454", AlternateCode = "-", Designation = "CUP ROLLER BEARING", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "1J-4757", AlternateCode = "-", Designation = "BEARING CON", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "6Y-2539", AlternateCode = "-", Designation = "ROLLER BEARING", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "1J-2860", AlternateCode = "-", Designation = "BEARING CUP", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "534-6363", AlternateCode = "-", Designation = "COVER", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "560-4731", AlternateCode = "-", Designation = "BEARING RIGHT", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "552-2722", AlternateCode = "-", Designation = "NOZZLE", Location = "7-L-5D", Secteur = 7 },
                    new { Code = "5540363", AlternateCode = "-", Designation = "PIN", Location = "7-L-3A", Secteur = 7 },
                    new { Code = "5338011", AlternateCode = "-", Designation = "CYLINDER", Location = "7-L-3A", Secteur = 7 },
                    new { Code = "536-2945", AlternateCode = "-", Designation = "TURBO", Location = "7-L-3A", Secteur = 7 },
                    new { Code = "15070571", AlternateCode = "-", Designation = "WASHER", Location = "2-L-1B", Secteur = 2 },
                    new { Code = "17445867", AlternateCode = "-", Designation = "WASHER", Location = "2-R-12C", Secteur = 2 },
                    new { Code = "60113923", AlternateCode = "-", Designation = "HOSE", Location = "2-R-12C", Secteur = 2 },
                    new { Code = "17247668", AlternateCode = "15119849", Designation = "SNAP", Location = "2-L-6B", Secteur = 2 },
                    new { Code = "11103069", AlternateCode = "-", Designation = "HOSE", Location = "2-L-7B", Secteur = 2 },
                    new { Code = "15107882", AlternateCode = "-", Designation = "WHEEL BOLT", Location = "2-L-10A", Secteur = 2 },
                    new { Code = "20578932", AlternateCode = "-", Designation = "SNAP", Location = "2-L-8A", Secteur = 2 },
                    new { Code = "14906922", AlternateCode = "-", Designation = "WASHER", Location = "2-L-5B  B2", Secteur = 2 },
                    new { Code = "914465", AlternateCode = "-", Designation = "SNAP", Location = "2-L-5B  B2", Secteur = 2 },
                    new { Code = "975110", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "2-L-5B  B2", Secteur = 2 },
                    new { Code = "984762", AlternateCode = "-", Designation = "HOSE", Location = "2-L-5B B1", Secteur = 2 },
                    new { Code = "21352841", AlternateCode = "-", Designation = "HOSE", Location = "2-L-5B B1", Secteur = 2 },
                    new { Code = "15180210", AlternateCode = "-", Designation = "SNAP", Location = "2-L-5C", Secteur = 2 },
                    new { Code = "20807510", AlternateCode = "-", Designation = "HOSE", Location = "2-L-5B", Secteur = 2 },
                    new { Code = "20571452", AlternateCode = "-", Designation = "SNAP RING", Location = "2-L-5B B1", Secteur = 2 },
                    new { Code = "60113133", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "2-L-4C", Secteur = 2 },
                    new { Code = "15179446", AlternateCode = "-", Designation = "WASHER", Location = "2-L-4B B2", Secteur = 2 },
                    new { Code = "21527863", AlternateCode = "-", Designation = "CONNECTING ROD", Location = "2-L-8A", Secteur = 2 },
                    new { Code = "994447", AlternateCode = "-", Designation = "BOLT", Location = "1-L-2C BOX33", Secteur = 1 },
                    new { Code = "14529294", AlternateCode = "-", Designation = "SWICTH PRESSURE", Location = "1-L-3B B21", Secteur = 1 },
                    new { Code = "17510496", AlternateCode = "-", Designation = "PROPSHAFT", Location = "EXT", Secteur = 1 },
                    new { Code = "11127950", AlternateCode = "-", Designation = "GEAR", Location = "1-R-1C", Secteur = 1 },
                    new { Code = "935073", AlternateCode = "-", Designation = "ELBOW NIPPLE", Location = "1-L-2B B9", Secteur = 1 },
                    new { Code = "992521", AlternateCode = "-", Designation = "PLUG", Location = "1-L-3B BOX23", Secteur = 1 },
                    new { Code = "13966145", AlternateCode = "-", Designation = "PLUG", Location = "1-L-2C B15", Secteur = 1 },
                    new { Code = "22658275", AlternateCode = "-", Designation = "RUBBER MOULDING", Location = "1-L-3B BOX23", Secteur = 1 },
                    new { Code = "21285922", AlternateCode = "-", Designation = "SLEEVE", Location = "1-L-3B BOX25", Secteur = 1 },
                    new { Code = "17445617", AlternateCode = "-", Designation = "ACCUMULATOR", Location = "1-L-3A", Secteur = 1 },
                    new { Code = "16348893", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "1-L-2C B16", Secteur = 1 },
                    new { Code = "22340639", AlternateCode = "-", Designation = "INJECTORS", Location = "1-L-3A", Secteur = 1 },
                    new { Code = "21312237", AlternateCode = "-", Designation = "HOSE", Location = "1-L-3B", Secteur = 1 },
                    new { Code = "22560373", AlternateCode = "-", Designation = "HOSE", Location = "1-L-3B", Secteur = 1 },
                    new { Code = "21534385", AlternateCode = "-", Designation = "RIVER FMX", Location = "1-L-3B", Secteur = 1 },
                    new { Code = "4015000176", AlternateCode = "-", Designation = "WASHER", Location = "1-L-3B B25", Secteur = 1 },
                    new { Code = "1629550", AlternateCode = "-", Designation = "ANCHORAGE", Location = "1-L-3B", Secteur = 1 },
                    new { Code = "17264483", AlternateCode = "-", Designation = "HOSE", Location = "EXT", Secteur = 1 },
                    new { Code = "17239652", AlternateCode = "-", Designation = "HOSE", Location = "EXIT", Secteur = 1 },
                    new { Code = "11045024", AlternateCode = "-", Designation = "LOCK RING", Location = "EXIT", Secteur = 1 },
                    new { Code = "15046239", AlternateCode = "-", Designation = "OIL SUMP", Location = "EXIT", Secteur = 1 },
                    new { Code = "16261563", AlternateCode = "-", Designation = "RUBBER BEARING", Location = "EXIT", Secteur = 1 },
                    new { Code = "15137763", AlternateCode = "-", Designation = "INTERLOCUTAIRE", Location = "EXIT", Secteur = 1 },
                    new { Code = "23039408", AlternateCode = "-", Designation = "CENTER ROD", Location = "EXIT", Secteur = 1 },
                    new { Code = "16848496", AlternateCode = "-", Designation = "XEHAUSTE PIPE", Location = "EXIT", Secteur = 1 },
                    new { Code = "16839540", AlternateCode = "-", Designation = "PIN", Location = "EXIT", Secteur = 1 },
                    new { Code = "20950804", AlternateCode = "-", Designation = "SHAFT", Location = "EXIT", Secteur = 1 },
                    new { Code = "14612482", AlternateCode = "-", Designation = "SWING MOTOR", Location = "EXIT", Secteur = 1 },
                    new { Code = "17501524", AlternateCode = "-", Designation = "HYDRAULIC CYLINDER", Location = "EXIT", Secteur = 1 },
                    new { Code = "22737", AlternateCode = "-", Designation = "SHAFT", Location = "EXIT", Secteur = 1 },
                    new { Code = "14557191", AlternateCode = "-", Designation = "TRAVEL MOTOR", Location = "EXIT", Secteur = 1 },
                    new { Code = "17225232", AlternateCode = "-", Designation = "OVERHAUL KIT", Location = "EXIT", Secteur = 1 },
                    new { Code = "15174562", AlternateCode = "-", Designation = "HOUSING", Location = "EXIT", Secteur = 1 },
                    new { Code = "17507437", AlternateCode = "-", Designation = "HOUSING", Location = "EXIT", Secteur = 1 },
                    new { Code = "4789997", AlternateCode = "-", Designation = "LOCATING  RING", Location = "EXIT", Secteur = 1 },
                    new { Code = "15137759", AlternateCode = "-", Designation = "RADIATOR", Location = "EXIT", Secteur = 1 },
                    new { Code = "17426603", AlternateCode = "-", Designation = "SUNCTION PIPE", Location = "EXIT", Secteur = 1 },
                    new { Code = "15132240", AlternateCode = "-", Designation = "FENDER ATTACHEMENT", Location = "EXIT", Secteur = 1 },
                    new { Code = "16902675", AlternateCode = "-", Designation = "COVER", Location = "EXIT", Secteur = 1 },
                    new { Code = "16901558", AlternateCode = "-", Designation = "COVER", Location = "EXIT", Secteur = 1 },
                    new { Code = "16869576", AlternateCode = "-", Designation = "COVER", Location = "EXIT", Secteur = 1 },
                    new { Code = "15158596", AlternateCode = "-", Designation = "STAY", Location = "EXIT", Secteur = 1 },
                    new { Code = "4789996", AlternateCode = "-", Designation = "LOCK RING", Location = "EXIT", Secteur = 1 },
                    new { Code = "17246480", AlternateCode = "-", Designation = "DRIVER GEAR SET", Location = "EXIT", Secteur = 1 },
                    new { Code = "1069500", AlternateCode = "-", Designation = "PROPSHAFT", Location = "EXIT", Secteur = 1 },
                    new { Code = "17430104", AlternateCode = "-", Designation = "RADIATOR", Location = "EXIT", Secteur = 1 },
                    new { Code = "16833005", AlternateCode = "-", Designation = "FOOT STEP", Location = "EXIT", Secteur = 1 },
                    new { Code = "16905145", AlternateCode = "-", Designation = "STEP", Location = "EXIT", Secteur = 1 },
                    new { Code = "16848651", AlternateCode = "-", Designation = "COVER", Location = "EXIT", Secteur = 1 },
                    new { Code = "16873719", AlternateCode = "-", Designation = "LADDER", Location = "EXIT", Secteur = 1 },
                    new { Code = "1501334", AlternateCode = "-", Designation = "PROPSHAFT", Location = "EXIT", Secteur = 1 },
                    new { Code = "15013312", AlternateCode = "-", Designation = "PROPSHAFT", Location = "EXIT", Secteur = 1 },
                    new { Code = "16837551", AlternateCode = "-", Designation = "BEARING", Location = "EXIT", Secteur = 1 },
                    new { Code = "17429531", AlternateCode = "-", Designation = "MIRROR ARM", Location = "EXT", Secteur = 1 },
                    new { Code = "8131198", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "1-L-1C", Secteur = 1 },
                    new { Code = "11145256", AlternateCode = "-", Designation = "PRESSURE PLATE", Location = "3-L-1A", Secteur = 3 },
                    new { Code = "11054015", AlternateCode = "-", Designation = "ORING", Location = "3-L-1C B1", Secteur = 3 },
                    new { Code = "925057", AlternateCode = "-", Designation = "O-RING", Location = "3-L-1C B1", Secteur = 3 },
                    new { Code = "15160326", AlternateCode = "-", Designation = "SNAP", Location = "3-L-1D", Secteur = 3 },
                    new { Code = "11205358", AlternateCode = "-", Designation = "WINDOW GLASS", Location = "3-L-1D", Secteur = 3 },
                    new { Code = "15067331", AlternateCode = "-", Designation = "DISC FRICTION", Location = "3-L-2A", Secteur = 3 },
                    new { Code = "1156396", AlternateCode = "-", Designation = "GASKET", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "60112997", AlternateCode = "-", Designation = "BEARING", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "15764133", AlternateCode = "-", Designation = "SNAP", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "11103035", AlternateCode = "-", Designation = "SNAP RING", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "11418577", AlternateCode = "-", Designation = "SPACER RING", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "11996233", AlternateCode = "-", Designation = "SEAL", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "6011296", AlternateCode = "-", Designation = "BEARING", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "17231040", AlternateCode = "-", Designation = "SNAP", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "11418207", AlternateCode = "-", Designation = "WASHER", Location = "3-L-2B B2", Secteur = 3 },
                    new { Code = "11418343", AlternateCode = "-", Designation = "GASKET", Location = "3-L-2B", Secteur = 3 },
                    new { Code = "1508873", AlternateCode = "-", Designation = "SPRING KIT", Location = "3-L-2D", Secteur = 3 },
                    new { Code = "3970616", AlternateCode = "-", Designation = "GASKET", Location = "3-L-3C", Secteur = 3 },
                    new { Code = "4966259", AlternateCode = "-", Designation = "COMPRESSION", Location = "3-L-4A", Secteur = 3 },
                    new { Code = "20429430", AlternateCode = "-", Designation = "GASKET", Location = "2-R-6D", Secteur = 3 },
                    new { Code = "22040500", AlternateCode = "-", Designation = "MOTEUR PUMP", Location = "3-R-7C", Secteur = 3 },
                    new { Code = "54950067", AlternateCode = "-", Designation = "NUT", Location = "3-L-4C", Secteur = 3 },
                    new { Code = "11114139", AlternateCode = "-", Designation = "OIL FILLER PIPE", Location = "3-L-4C", Secteur = 3 },
                    new { Code = "949901", AlternateCode = "-", Designation = "NIPPLE", Location = "3-L-5B", Secteur = 3 },
                    new { Code = "17501361", AlternateCode = "-", Designation = "MONITOR", Location = "2-R-6B", Secteur = 2 },
                    new { Code = "23469624", AlternateCode = "-", Designation = "SPIDER KIT", Location = "3-L-10-A", Secteur = 3 },
                    new { Code = "17487754", AlternateCode = "-", Designation = "HYD PUMP", Location = "3-L-6-A", Secteur = 3 },
                    new { Code = "17234955", AlternateCode = "-", Designation = "GEAR UNIT", Location = "3-R-7-A", Secteur = 3 },
                    new { Code = "17231569", AlternateCode = "-", Designation = "HYD VALVE", Location = "3-L-5-D", Secteur = 3 },
                    new { Code = "17482625", AlternateCode = "-", Designation = "CONTROL VALVE", Location = "3-L-R-2-D", Secteur = 3 },
                    new { Code = "11196899", AlternateCode = "-", Designation = "WASHER", Location = "3-L-9-C", Secteur = 3 },
                    new { Code = "15071272", AlternateCode = "-", Designation = "POSITION LAMP", Location = "2-R-12D", Secteur = 2 },
                    new { Code = "17445858", AlternateCode = "-", Designation = "WASHER", Location = "2-R-12C", Secteur = 2 },
                    new { Code = "17438703", AlternateCode = "53962568", Designation = "VIDE", Location = "2-R-12C", Secteur = 2 },
                    new { Code = "11143297", AlternateCode = "-", Designation = "ROLLER BEARING", Location = "2-R-12D", Secteur = 2 },
                    new { Code = "17514927", AlternateCode = "11143290", Designation = "BRAKE DISC", Location = "2-R-12A", Secteur = 2 },
                    new { Code = "11143287", AlternateCode = "-", Designation = "STATOR", Location = "2-R-12B", Secteur = 2 },
                    new { Code = "17476482", AlternateCode = "-", Designation = "SPACER", Location = "2-R-12C", Secteur = 2 },
                    new { Code = "17264219", AlternateCode = "-", Designation = "SEALING RING", Location = "2-R-11C", Secteur = 2 },
                    new { Code = "13949737", AlternateCode = "-", Designation = "O-RING", Location = "2-R-11C B1", Secteur = 2 },
                    new { Code = "945506", AlternateCode = "-", Designation = "SPRING", Location = "2-R-11B", Secteur = 2 },
                    new { Code = "948642", AlternateCode = "-", Designation = "SEALING RING", Location = "2-R-11C", Secteur = 2 },
                    new { Code = "17239263", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-11B B3", Secteur = 2 },
                    new { Code = "17286476", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-11C", Secteur = 2 },
                    new { Code = "11143350", AlternateCode = "-", Designation = "SEALING RING", Location = "2-R-11D", Secteur = 2 },
                    new { Code = "17386372", AlternateCode = "-", Designation = "EXHAUST BRAKE", Location = "2-R-11A", Secteur = 2 },
                    new { Code = "15144848", AlternateCode = "-", Designation = "RING", Location = "2-R-11D", Secteur = 2 },
                    new { Code = "17412687", AlternateCode = "-", Designation = "SLEEVE", Location = "2-R-11C", Secteur = 2 },
                    new { Code = "17286488", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-11C", Secteur = 2 },
                    new { Code = "914526", AlternateCode = "-", Designation = "RETAINING RING", Location = "2-R-11C B1", Secteur = 2 },
                    new { Code = "941293", AlternateCode = "-", Designation = "SHIM", Location = "2-R-11B", Secteur = 2 },
                    new { Code = "941291", AlternateCode = "-", Designation = "SHIM", Location = "2-R-11B", Secteur = 2 },
                    new { Code = "17286492", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-11B", Secteur = 2 },
                    new { Code = "11143349", AlternateCode = "-", Designation = "O-RING", Location = "2-R-11C", Secteur = 2 },
                    new { Code = "914478", AlternateCode = "-", Designation = "RETAINNINNG", Location = "2-R-11B B1", Secteur = 2 },
                    new { Code = "53872869", AlternateCode = "11143309", Designation = "SEALING RING", Location = "2-R-11A", Secteur = 2 },
                    new { Code = "960256", AlternateCode = "-", Designation = "O-RING", Location = "2-R-11C", Secteur = 2 },
                    new { Code = "960242", AlternateCode = "-", Designation = "O-RING", Location = "2-R-11C B1", Secteur = 2 },
                    new { Code = "11143224", AlternateCode = "-", Designation = "SHIM", Location = "2-R-11B", Secteur = 2 },
                    new { Code = "993432", AlternateCode = "-", Designation = "O-RING", Location = "2-R-11C B1", Secteur = 2 },
                    new { Code = "15144849", AlternateCode = "-", Designation = "RING", Location = "2-R-11D", Secteur = 2 },
                    new { Code = "14506921", AlternateCode = "-", Designation = "SLEEVE", Location = "2-R-11B", Secteur = 2 },
                    new { Code = "15133905", AlternateCode = "-", Designation = "VIDE", Location = "2-R-11B B2", Secteur = 2 },
                    new { Code = "11143307", AlternateCode = "-", Designation = "NUT", Location = "2-R-11B B2", Secteur = 2 },
                    new { Code = "17286465", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-11B B3", Secteur = 2 },
                    new { Code = "11143291", AlternateCode = "-", Designation = "SHIM", Location = "2-R-11B B3", Secteur = 2 },
                    new { Code = "15143043", AlternateCode = "-", Designation = "SLEEVE", Location = "2-R-11B B2", Secteur = 2 },
                    new { Code = "17461355", AlternateCode = "11143337", Designation = "WATER INDICATOR", Location = "2-R-11B B2", Secteur = 2 },
                    new { Code = "1523124", AlternateCode = "-", Designation = "SEAL", Location = "2-R-11C B2", Secteur = 2 },
                    new { Code = "11103132", AlternateCode = "-", Designation = "SEAL", Location = "2-R-11C B3", Secteur = 2 },
                    new { Code = "976047", AlternateCode = "-", Designation = "O-RING", Location = "2-R-11C B4", Secteur = 2 },
                    new { Code = "17443835", AlternateCode = "-", Designation = "HEXAGON NUT", Location = "2-R-11C B4", Secteur = 2 },
                    new { Code = "980827", AlternateCode = "-", Designation = "O-RING", Location = "2-R-11C B4", Secteur = 2 },
                    new { Code = "914480", AlternateCode = "-", Designation = "RETAINING RING", Location = "2-R-10C B4", Secteur = 2 },
                    new { Code = "15133794", AlternateCode = "-", Designation = "COVER", Location = "2-R-10D", Secteur = 2 },
                    new { Code = "1523317", AlternateCode = "-", Designation = "WASHER", Location = "2-R-10C B4", Secteur = 2 },
                    new { Code = "13949851", AlternateCode = "-", Designation = "WASHER", Location = "2-R-10C B2", Secteur = 2 },
                    new { Code = "914470", AlternateCode = "-", Designation = "RETAINING RING", Location = "2-R-10C B2", Secteur = 2 },
                    new { Code = "1523318", AlternateCode = "-", Designation = "WASHER LOCK", Location = "2-R-10C B3", Secteur = 2 },
                    new { Code = "1522102", AlternateCode = "-", Designation = "WASHER", Location = "2-R-10C B1", Secteur = 2 },
                    new { Code = "914484", AlternateCode = "-", Designation = "WASHER", Location = "2-R-10C B1", Secteur = 2 },
                    new { Code = "17286494", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "17286490", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "1523319", AlternateCode = "-", Designation = "WASHER LOCK", Location = "2-R-10C", Secteur = 2 },
                    new { Code = "8171107", AlternateCode = "-", Designation = "GASKET", Location = "2-R-10C", Secteur = 2 },
                    new { Code = "17287237", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "17287236", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "382779", AlternateCode = "-", Designation = "WASHER", Location = "2-R-10C B6", Secteur = 2 },
                    new { Code = "14506922", AlternateCode = "-", Designation = "RING", Location = "2-R-10C B6", Secteur = 2 },
                    new { Code = "8171104", AlternateCode = "-", Designation = "PISTON", Location = "2-R-10C", Secteur = 2 },
                    new { Code = "948650", AlternateCode = "-", Designation = "THRUST WASHER", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "8172968", AlternateCode = "-", Designation = "PUSH ROD", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "384615", AlternateCode = "-", Designation = "SPACER RING", Location = "2-R-10C B4", Secteur = 2 },
                    new { Code = "384613", AlternateCode = "-", Designation = "SPACER RING", Location = "2-R-10C B4", Secteur = 2 },
                    new { Code = "384616", AlternateCode = "-", Designation = "SPACER RING", Location = "2-R-10C B3", Secteur = 2 },
                    new { Code = "17496657", AlternateCode = "-", Designation = "WIRINNING HARNES", Location = "2-R-10C", Secteur = 2 },
                    new { Code = "16873214", AlternateCode = "-", Designation = "RUBBER BEARING", Location = "2-R-10A", Secteur = 2 },
                    new { Code = "8171103", AlternateCode = "-", Designation = "SPRING", Location = "2-R-10C", Secteur = 2 },
                    new { Code = "17250318", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "17245352", AlternateCode = "-", Designation = "SPRING", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "17287238", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "15133329", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10C B2", Secteur = 2 },
                    new { Code = "15133333", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10C B2", Secteur = 2 },
                    new { Code = "15132915", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10C B2", Secteur = 2 },
                    new { Code = "17293703", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-10A", Secteur = 2 },
                    new { Code = "15133330", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10C B2", Secteur = 2 },
                    new { Code = "16907667", AlternateCode = "-", Designation = "T-NIPPLE", Location = "2-R-10C B2", Secteur = 2 },
                    new { Code = "13943467", AlternateCode = "-", Designation = "SNAP RING", Location = "2-R-10C B3", Secteur = 2 },
                    new { Code = "1522355", AlternateCode = "-", Designation = "WASHER", Location = "2-R-10C B2", Secteur = 2 },
                    new { Code = "15145555", AlternateCode = "-", Designation = "O-RING", Location = "2-R-10D", Secteur = 2 },
                    new { Code = "384617", AlternateCode = "-", Designation = "SPACER RING", Location = "2-R-10C B4", Secteur = 2 },
                    new { Code = "17297551", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "941700", AlternateCode = "-", Designation = "WASHER", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "384612", AlternateCode = "-", Designation = "SPACER RING", Location = "2-R-10C B5", Secteur = 2 },
                    new { Code = "384614", AlternateCode = "-", Designation = "SPACER RING", Location = "2-R-10C B4", Secteur = 2 },
                    new { Code = "17286480", AlternateCode = "-", Designation = "SLEEVE", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "17286479", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "17293705", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "941292", AlternateCode = "-", Designation = "SHIM", Location = "2-R-10B", Secteur = 2 },
                    new { Code = "17277909", AlternateCode = "-", Designation = "YOKE", Location = "2-R-10D", Secteur = 2 },
                    new { Code = "17286482", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-10D", Secteur = 2 },
                    new { Code = "11430048", AlternateCode = "-", Designation = "COVER", Location = "2-R-10D", Secteur = 2 },
                    new { Code = "17209371", AlternateCode = "-", Designation = "PROTECTING CAS", Location = "2-R-10C", Secteur = 2 },
                    new { Code = "17502844", AlternateCode = "-", Designation = "VIDE", Location = "2-R-10A", Secteur = 2 },
                    new { Code = "11143283", AlternateCode = "-", Designation = "RETAINER", Location = "2-R-9D", Secteur = 2 },
                    new { Code = "17239266", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-9D", Secteur = 2 },
                    new { Code = "17466489", AlternateCode = "-", Designation = "PARKING BRAKE", Location = "2-R-9D", Secteur = 2 },
                    new { Code = "17251354", AlternateCode = "-", Designation = "COMP FLANGE", Location = "2-R-9D", Secteur = 2 },
                    new { Code = "17239952", AlternateCode = "-", Designation = "SPIDER", Location = "2-R-9D", Secteur = 2 },
                    new { Code = "17240332", AlternateCode = "-", Designation = "DIFF SIDE GEAR", Location = "2-R-9D", Secteur = 2 },
                    new { Code = "17240333", AlternateCode = "-", Designation = "DIFF PINION", Location = "2-R-9D", Secteur = 2 },
                    new { Code = "17241744", AlternateCode = "-", Designation = "FORR", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "984657", AlternateCode = "-", Designation = "PLUG", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "935605", AlternateCode = "-", Designation = "T-NIPPLE", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "17239556", AlternateCode = "-", Designation = "LOWER GEAR", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "11034156", AlternateCode = "-", Designation = "PLUG", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "4870265", AlternateCode = "-", Designation = "LOCK RING", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "11143271", AlternateCode = "-", Designation = "SEALING RING", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "17380348", AlternateCode = "-", Designation = "BUSHING", Location = "2-R-9C", Secteur = 2 },
                    new { Code = "11143365", AlternateCode = "-", Designation = "STATOR", Location = "2-R-9A", Secteur = 2 },
                    new { Code = "53308652", AlternateCode = "17461758", Designation = "CIRCUIT BOARD", Location = "2-R-9A", Secteur = 2 },
                    new { Code = "17437430", AlternateCode = "-", Designation = "DIFF HOUSW", Location = "2-R-9A", Secteur = 2 },
                    new { Code = "17437279", AlternateCode = "-", Designation = "DIFFERENTIAL HOUSING", Location = "2-R-9A", Secteur = 2 },
                    new { Code = "11143330", AlternateCode = "-", Designation = "BEARING", Location = "2-R-9A", Secteur = 2 },
                    new { Code = "15144938", AlternateCode = "-", Designation = "LOCKING DEVICE", Location = "2-R-9B B1", Secteur = 2 },
                    new { Code = "20487859", AlternateCode = "-", Designation = "BOLT", Location = "2-R-9B B1", Secteur = 2 },
                    new { Code = "15133325", AlternateCode = "-", Designation = "SHIM", Location = "2-R-9B B2", Secteur = 2 },
                    new { Code = "17200291", AlternateCode = "-", Designation = "SHIM", Location = "2-R-9B B2", Secteur = 2 },
                    new { Code = "931217", AlternateCode = "-", Designation = "BACK-UP RING", Location = "2-R-9B B2", Secteur = 2 },
                    new { Code = "17286484", AlternateCode = "-", Designation = "SPACER SLEEVE", Location = "2-R-9B  B3", Secteur = 2 },
                    new { Code = "17439173", AlternateCode = "-", Designation = "SPRING", Location = "2-R-12C", Secteur = 2 },
                    new { Code = "11102187", AlternateCode = "-", Designation = "VIDE", Location = "2-R-9B B4", Secteur = 2 },
                    new { Code = "17420372", AlternateCode = "-", Designation = "BUSHING", Location = "2-R-9B B4", Secteur = 2 },
                    new { Code = "11143293", AlternateCode = "-", Designation = "SHIM", Location = "2-R-9B", Secteur = 2 },
                    new { Code = "15133332", AlternateCode = "-", Designation = "SHIM", Location = "2-R-9B B1", Secteur = 2 },
                    new { Code = "20487921", AlternateCode = "-", Designation = "NUT", Location = "2-R-9B B1", Secteur = 2 },
                    new { Code = "17297549", AlternateCode = "-", Designation = "SHIM", Location = "2-R-9B", Secteur = 2 },
                    new { Code = "11102409", AlternateCode = "-", Designation = "COMPANI ON FLANGE", Location = "2-R-9B", Secteur = 2 },
                    new { Code = "17406753", AlternateCode = "-", Designation = "0-RING", Location = "2-R-9B B5", Secteur = 2 },
                    new { Code = "1523087", AlternateCode = "-", Designation = "PIN", Location = "2-R-9B B3", Secteur = 2 },
                    new { Code = "1522293", AlternateCode = "-", Designation = "NUT", Location = "2-R-9B", Secteur = 2 },
                    new { Code = "17420380", AlternateCode = "-", Designation = "BUSHING", Location = "2-R-9B B4", Secteur = 2 },
                    new { Code = "17421759", AlternateCode = "1523372", Designation = "LOCK BRAKE", Location = "2-R-9B B5", Secteur = 2 },
                    new { Code = "11168132", AlternateCode = "-", Designation = "GUIDE RING", Location = "2-R-9B B3", Secteur = 2 },
                    new { Code = "17485975", AlternateCode = "-", Designation = "O-RING", Location = "2-R-9B B4", Secteur = 2 },
                    new { Code = "983499", AlternateCode = "-", Designation = "O-RING", Location = "2-R-9B B5", Secteur = 2 },
                    new { Code = "21415409", AlternateCode = "-", Designation = "ROCKER ARM", Location = "3-L-5C", Secteur = 3 },
                    new { Code = "984819", AlternateCode = "-", Designation = "FLANGE SCREW", Location = "3-L-3C", Secteur = 3 },
                    new { Code = "17245228", AlternateCode = "-", Designation = "THRUST WASHER", Location = "2-R-9B", Secteur = 2 },
                    new { Code = "17438016", AlternateCode = "-", Designation = "WASHER", Location = "2-R-9B", Secteur = 2 },
                    new { Code = "17420382", AlternateCode = "-", Designation = "BUSHING", Location = "2-R-9B B4", Secteur = 2 },
                    new { Code = "983025", AlternateCode = "-", Designation = "O-RING", Location = "2-R-9B B1", Secteur = 2 },
                    new { Code = "11103273", AlternateCode = "-", Designation = "TOOTH WHEEL", Location = "2-R-9B", Secteur = 2 },
                    new { Code = "943805", AlternateCode = "-", Designation = "HEXAGON NUT", Location = "2-R-9B", Secteur = 2 },
                    new { Code = "949659", AlternateCode = "-", Designation = "O-RING", Location = "2-R-9B B1", Secteur = 2 },
                    new { Code = "8171101", AlternateCode = "-", Designation = "SPRING PIN", Location = "2-R-9B B2", Secteur = 2 },
                    new { Code = "190289", AlternateCode = "-", Designation = "SNAP RING", Location = "2-R-9B B3", Secteur = 2 },
                    new { Code = "13968816", AlternateCode = "-", Designation = "SCREW", Location = "2-R-8A", Secteur = 2 },
                    new { Code = "11143329", AlternateCode = "-", Designation = "BEARING", Location = "2-R-8A", Secteur = 2 },
                    new { Code = "20483919", AlternateCode = "-", Designation = "SOCKET", Location = "2-R-8A", Secteur = 2 },
                    new { Code = "17239725", AlternateCode = "-", Designation = "GEAR", Location = "2-R-8A", Secteur = 2 },
                    new { Code = "17239687", AlternateCode = "-", Designation = "BEARING", Location = "2-R-8A", Secteur = 2 },
                    new { Code = "54723193", AlternateCode = "7011071", Designation = "BEARING", Location = "2-R-8B", Secteur = 2 },
                    new { Code = "11103274", AlternateCode = "-", Designation = "SHAFT", Location = "2-R-8B", Secteur = 2 },
                    new { Code = "183688", AlternateCode = "-", Designation = "BEARING", Location = "2-R-8B", Secteur = 2 },
                    new { Code = "17488284", AlternateCode = "184637", Designation = "ROLLER BEARING", Location = "2-R-8B", Secteur = 2 },
                    new { Code = "4880126", AlternateCode = "-", Designation = "NEEDLE BEARING", Location = "2-R-8B", Secteur = 2 },
                    new { Code = "17247192", AlternateCode = "-", Designation = "FORK", Location = "2-R-8C", Secteur = 2 },
                    new { Code = "17241558", AlternateCode = "-", Designation = "PISTON", Location = "2-R-8C", Secteur = 2 },
                    new { Code = "17239358", AlternateCode = "-", Designation = "ADJUSTING NUT", Location = "2-R-8C", Secteur = 2 },
                    new { Code = "11036504", AlternateCode = "-", Designation = "COMPANION", Location = "2-R-8C", Secteur = 2 },
                    new { Code = "70369704", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-6D", Secteur = 2 },
                    new { Code = "11192582", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-6D", Secteur = 2 },
                    new { Code = "15038957", AlternateCode = "-", Designation = "LAMP", Location = "2-R-6D", Secteur = 2 },
                    new { Code = "20438083", AlternateCode = "-", Designation = "LAMP", Location = "2-R-6D", Secteur = 2 },
                    new { Code = "11383910", AlternateCode = "-", Designation = "ECU", Location = "2-R-6D", Secteur = 2 },
                    new { Code = "54685490", AlternateCode = "16290819", Designation = "CONTROLE PANNEL", Location = "2-R-7A", Secteur = 2 },
                    new { Code = "15082727", AlternateCode = "14659238", Designation = "CONPRESSOR", Location = "2-R-7A", Secteur = 2 },
                    new { Code = "16262089", AlternateCode = "-", Designation = "SCREW SET", Location = "2-R-7B", Secteur = 2 },
                    new { Code = "15103658", AlternateCode = "-", Designation = "SENSOR PRESSURE", Location = "2-R-7B", Secteur = 2 },
                    new { Code = "15129798", AlternateCode = "-", Designation = "PIN", Location = "2-R-7B BOX2", Secteur = 2 },
                    new { Code = "17477057", AlternateCode = "-", Designation = "SLEEVE", Location = "2-R-7B BOX2", Secteur = 2 },
                    new { Code = "969223", AlternateCode = "-", Designation = "BOLT", Location = "2-R-7B BOX2", Secteur = 2 },
                    new { Code = "11710801", AlternateCode = "-", Designation = "O-RING", Location = "2-R-7B BOX2", Secteur = 2 },
                    new { Code = "11116700", AlternateCode = "-", Designation = "NUT", Location = "2-R-7B BOX2", Secteur = 2 },
                    new { Code = "20443758", AlternateCode = "-", Designation = "O-RING", Location = "2-R-7B BOX1", Secteur = 2 },
                    new { Code = "11713324", AlternateCode = "-", Designation = "LEVER KIT", Location = "2-R-7B", Secteur = 2 },
                    new { Code = "17257349", AlternateCode = "-", Designation = "CABLE", Location = "2-R-7B", Secteur = 2 },
                    new { Code = "16852636", AlternateCode = "-", Designation = "COVER", Location = "2-R-7B", Secteur = 2 },
                    new { Code = "17256387", AlternateCode = "-", Designation = "CABLE", Location = "2-R-7B", Secteur = 2 },
                    new { Code = "11707767", AlternateCode = "-", Designation = "O-RING", Location = "2-R-7B BOX1", Secteur = 2 },
                    new { Code = "15147177", AlternateCode = "-", Designation = "ACTUATOR", Location = "2-R-7B BOX1", Secteur = 2 },
                    new { Code = "15147182", AlternateCode = "-", Designation = "ACTUATOR", Location = "2-R-7B BOX1", Secteur = 2 },
                    new { Code = "11006632", AlternateCode = "-", Designation = "TUBE", Location = "2-R-7B BOX1", Secteur = 2 },
                    new { Code = "3537521", AlternateCode = "-", Designation = "O-RING", Location = "2-R-7B BOX1", Secteur = 2 },
                    new { Code = "25350489", AlternateCode = "-", Designation = "FUSE WEDGE", Location = "2-R-7B BOX2", Secteur = 2 },
                    new { Code = "15154461", AlternateCode = "-", Designation = "SLEEVE", Location = "2-R-7B BOX2", Secteur = 2 },
                    new { Code = "11713325", AlternateCode = "-", Designation = "SPRING OIL KIT", Location = "2-R-7B BOX3", Secteur = 2 },
                    new { Code = "17507989", AlternateCode = "-", Designation = "HARNESS", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "14650712", AlternateCode = "-", Designation = "OLUTCH", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "16271772", AlternateCode = "-", Designation = "VALVE", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "11164457", AlternateCode = "-", Designation = "RECEIVER DRYER", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "762681", AlternateCode = "-", Designation = "RUBBER MOULD", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "16917931", AlternateCode = "-", Designation = "PIPE", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "17428948", AlternateCode = "-", Designation = "VALVE WASHER", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "16917938", AlternateCode = "-", Designation = "PIPE", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "17532112", AlternateCode = "17444664", Designation = "CONTROL PANNEL", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "16813251", AlternateCode = "-", Designation = "PIPE", Location = "2-R-7C", Secteur = 2 },
                    new { Code = "16879421", AlternateCode = "-", Designation = "HOSE ASSEMBLE", Location = "2-R-7D", Secteur = 2 },
                    new { Code = "16688256", AlternateCode = "-", Designation = "EVAPORATOR", Location = "2-R-7D", Secteur = 2 },
                    new { Code = "16874055", AlternateCode = "-", Designation = "HOSE ASSEMBLE", Location = "2-R-7D", Secteur = 2 },
                    new { Code = "16873273", AlternateCode = "-", Designation = "HOSE", Location = "2-R-7D", Secteur = 2 },
                    new { Code = "184866", AlternateCode = "-", Designation = "BEARING", Location = "2-R-8D", Secteur = 2 },
                    new { Code = "17434923", AlternateCode = "-", Designation = "BEARING", Location = "2-R-8D", Secteur = 2 },
                    new { Code = "11035994", AlternateCode = "-", Designation = "BEARING", Location = "2-R-8D", Secteur = 2 },
                    new { Code = "184178", AlternateCode = "-", Designation = "BEARING", Location = "2-R-8D", Secteur = 2 },
                    new { Code = "11102411", AlternateCode = "-", Designation = "BEARING", Location = "2-R-8C", Secteur = 2 },
                    new { Code = "11103128", AlternateCode = "-", Designation = "COMPANION FLANGE", Location = "2-R-8C", Secteur = 2 },
                    new { Code = "17432428", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-5A", Secteur = 2 },
                    new { Code = "15113565", AlternateCode = "-", Designation = "CABLE", Location = "2-R-5A", Secteur = 2 },
                    new { Code = "17498933", AlternateCode = "-", Designation = "HARNESS", Location = "2-R-5A", Secteur = 2 },
                    new { Code = "16895921", AlternateCode = "-", Designation = "BATTERY CABLE", Location = "2-R-5A", Secteur = 2 },
                    new { Code = "17405567", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-5A", Secteur = 2 },
                    new { Code = "17428621", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-5A", Secteur = 2 },
                    new { Code = "15116457", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-5A", Secteur = 2 },
                    new { Code = "17435037", AlternateCode = "-", Designation = "CABLE", Location = "2-R-5A", Secteur = 2 },
                    new { Code = "15162916", AlternateCode = "-", Designation = "SENSOR", Location = "2-R-5B", Secteur = 2 },
                    new { Code = "16895937", AlternateCode = "-", Designation = "CABLE", Location = "2-R-5B", Secteur = 2 },
                    new { Code = "17461137", AlternateCode = "-", Designation = "CABLE", Location = "2-R-5B", Secteur = 2 },
                    new { Code = "16877631", AlternateCode = "-", Designation = "FLASERS", Location = "2-R-5B", Secteur = 2 },
                    new { Code = "17461815", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-5B", Secteur = 2 },
                    new { Code = "15193441", AlternateCode = "-", Designation = "HARNESS", Location = "2-R-5B", Secteur = 2 },
                    new { Code = "17496137", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-5B", Secteur = 2 },
                    new { Code = "17260663", AlternateCode = "-", Designation = "CABLE", Location = "2-R-5B", Secteur = 2 },
                    new { Code = "3091202", AlternateCode = "-", Designation = "ELECTRIC MOTOR", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "20724975", AlternateCode = "-", Designation = "VOLTAGE CONERTE", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "15099184", AlternateCode = "-", Designation = "CONTROL LEVER", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "17226785", AlternateCode = "-", Designation = "RELEAY", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "13966122", AlternateCode = "-", Designation = "HANPLE BALL", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "11198021", AlternateCode = "-", Designation = "ELECTRO HYDRAULIC", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "17205981", AlternateCode = "-", Designation = "GROUND CABLE", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "70324423", AlternateCode = "-", Designation = "DIRECTION INDIE", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "54681985", AlternateCode = "16290828", Designation = "WIRING HARNESS", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "20514313", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "17416939", AlternateCode = "-", Designation = "CONTROL LEVER", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "15196672", AlternateCode = "-", Designation = "LIGHT", Location = "2-R-5C", Secteur = 2 },
                    new { Code = "17433921", AlternateCode = "-", Designation = "SWITCH LEVER", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "15194876", AlternateCode = "-", Designation = "BELLOWS", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "11170010", AlternateCode = "-", Designation = "WORK LAMP", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "17497050", AlternateCode = "-", Designation = "CAMERA", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "17474647", AlternateCode = "-", Designation = "LAMP", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "11712843", AlternateCode = "-", Designation = "COVER", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "17468188", AlternateCode = "-", Designation = "BACK-UP WARNING", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "17206737", AlternateCode = "-", Designation = "FLASHER", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "17433758", AlternateCode = "-", Designation = "EMERGENCY STOP", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "15147746", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "15196670", AlternateCode = "-", Designation = "LAMP", Location = "2-R-5D", Secteur = 2 },
                    new { Code = "4803748", AlternateCode = "-", Designation = "HOSE", Location = "2-R-6A", Secteur = 2 },
                    new { Code = "17499536", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-6A", Secteur = 2 },
                    new { Code = "17521387", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-6A", Secteur = 2 },
                    new { Code = "17508091", AlternateCode = "-", Designation = "HARNESS", Location = "2-R-6A", Secteur = 2 },
                    new { Code = "21244697", AlternateCode = "-", Designation = "RELAY", Location = "2-R-6B BOX1", Secteur = 2 },
                    new { Code = "21244698", AlternateCode = "-", Designation = "RELAY", Location = "2-R-6B", Secteur = 2 },
                    new { Code = "23150684", AlternateCode = "-", Designation = "HORN", Location = "2-R-6B", Secteur = 2 },
                    new { Code = "17409533", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-6B", Secteur = 2 },
                    new { Code = "994913", AlternateCode = "-", Designation = "FUSE 8OA", Location = "2-R-6B", Secteur = 2 },
                    new { Code = "17508123", AlternateCode = "-", Designation = "HARNESS", Location = "2-R-6B", Secteur = 2 },
                    new { Code = "17256385", AlternateCode = "-", Designation = "CABLE", Location = "2-R-6B", Secteur = 2 },
                    new { Code = "70369707", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-6B BOX2", Secteur = 2 },
                    new { Code = "997379", AlternateCode = "-", Designation = "WASHER", Location = "2-R-6B BOX2", Secteur = 2 },
                    new { Code = "70377101", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-6B BOX2", Secteur = 2 },
                    new { Code = "982317", AlternateCode = "-", Designation = "FUSE", Location = "2-R-6B BOX1", Secteur = 2 },
                    new { Code = "70369702", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "17221460", AlternateCode = "-", Designation = "HOSE ASSEMBLY", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "15180716", AlternateCode = "-", Designation = "BATTERY", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "17501364", AlternateCode = "-", Designation = "CABLE", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "11412544", AlternateCode = "-", Designation = "ACTUATOR", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "16910210", AlternateCode = "-", Designation = "WIRING HARNESS", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "11388082", AlternateCode = "11443993", Designation = "ELECTRONIC UNIT", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "17201798", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "15144740", AlternateCode = "-", Designation = "SWITCH", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "11383480", AlternateCode = "-", Designation = "ELECTRONIC UNIT", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "17261408", AlternateCode = "-", Designation = "SENSOR", Location = "2-R-6C", Secteur = 2 },
                    new { Code = "17489846", AlternateCode = "-", Designation = "PRESSURE MONLTOR", Location = "2-R-6C", Secteur = 2 }
                   
                };

                int insertedCount = 0;
                foreach (var article in articles)
                {
                    using (var cmd = new SqliteCommand(insertSql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Code", article.Code);
                        cmd.Parameters.AddWithValue("@AlternateCode", article.AlternateCode == "-" ? string.Empty : article.AlternateCode);
                        cmd.Parameters.AddWithValue("@Designation", article.Designation);
                        cmd.Parameters.AddWithValue("@Location", article.Location);
                        cmd.Parameters.AddWithValue("@Secteur", article.Secteur);

                        await cmd.ExecuteNonQueryAsync();
                        insertedCount++;
                    }
                }

                Console.WriteLine($"{insertedCount} articles insérés avec succès !");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de l'insertion des articles : " + ex.Message);
                throw;
            }
        }

        private static async Task InsererUtilisateursAsync(SqliteConnection connection)
        {
            try
            {
                // Vérifier si la table Utilisateur est vide
                string checkSql = "SELECT COUNT(*) FROM Utilisateur";
                using (var checkCmd = new SqliteCommand(checkSql, connection))
                {
                    var count = (long?)await checkCmd.ExecuteScalarAsync();
                    if (count > 0)
                    {
                        Console.WriteLine($"La table Utilisateur contient déjà {count} enregistrements. Aucun nouvel utilisateur inséré.");
                        return;
                    }
                }

                string insertSql = @"
                INSERT INTO Utilisateur (Nom, Postnom, Prenom, Role, Password, Sexe)
                VALUES (@Nom, @Postnom, @Prenom, @Role, @Password, @Sexe)";

                // Liste des utilisateurs
                var utilisateurs = new[]
                {
                    new { Nom = "NABI", Postnom = "NKE", Prenom = "NKE", Role = "Administrateur", Password = "123456", Sexe = "M" },
                    new { Nom = "KASONGO", Postnom = "WA NKULU", Prenom = "HUGO", Role = "Administrateur", Password = "123456", Sexe = "M" },
                    new { Nom = "DIKE", Postnom = "KAMBILA", Prenom = "JOSEPH", Role = "Administrateur", Password = "710579", Sexe = "M" }
                };

                foreach (var user in utilisateurs)
                {
                    using (var cmd = new SqliteCommand(insertSql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nom", user.Nom);
                        cmd.Parameters.AddWithValue("@Postnom", user.Postnom);
                        cmd.Parameters.AddWithValue("@Prenom", user.Prenom);
                        cmd.Parameters.AddWithValue("@Role", user.Role);
                        cmd.Parameters.AddWithValue("@Password", user.Password);
                        cmd.Parameters.AddWithValue("@Sexe", user.Sexe);

                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                Console.WriteLine($"{utilisateurs.Length} utilisateurs insérés avec succès !");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de l'insertion des utilisateurs : " + ex.Message);
                throw;
            }
        }

        // Méthode pour obtenir le chemin de la base de données (utile pour déboguer)
        public static string GetDatabasePath()
        {
            return dbPath;
        }

        // Méthode pour supprimer la base de données (pour les tests)
        public static async Task ResetDatabaseAsync()
        {
            try
            {
                if (File.Exists(dbPath))
                {
                    File.Delete(dbPath);
                    Console.WriteLine("Base de données supprimée !");
                }
                await InitialiserAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la réinitialisation : " + ex.Message);
                throw;
            }
        }

        public static async Task<int> GetTotalProduitsAsync()
        {
            try
            {
                var dbPath = GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT COUNT(*) FROM Article";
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

        public static async Task<int> GetTotalUtilisateursAsync()
        {
            try
            {
                var dbPath = GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT COUNT(*) FROM Utilisateur";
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

        public static async Task<Dictionary<string, int>> GetStatsUtilisateursAsync()
        {
            var stats = new Dictionary<string, int>();

            try
            {
                var dbPath = GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Total utilisateurs
                    string sqlTotal = "SELECT COUNT(*) FROM Utilisateur";
                    using (var cmd = new SqliteCommand(sqlTotal, connection))
                    {
                        stats["Total"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }

                    // Administrateurs
                    string sqlAdmin = "SELECT COUNT(*) FROM Utilisateur WHERE Role = 'Administrateur'";
                    using (var cmd = new SqliteCommand(sqlAdmin, connection))
                    {
                        stats["Administrateurs"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }

                    // Utilisateurs normaux
                    string sqlUser = "SELECT COUNT(*) FROM Utilisateur WHERE Role = 'Utilisateur'";
                    using (var cmd = new SqliteCommand(sqlUser, connection))
                    {
                        stats["Utilisateurs"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }

                    // Par sexe
                    string sqlMale = "SELECT COUNT(*) FROM Utilisateur WHERE Sexe = 'M'";
                    using (var cmd = new SqliteCommand(sqlMale, connection))
                    {
                        stats["Hommes"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }

                    string sqlFemale = "SELECT COUNT(*) FROM Utilisateur WHERE Sexe = 'F'";
                    using (var cmd = new SqliteCommand(sqlFemale, connection))
                    {
                        stats["Femmes"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }
                }
            }
            catch
            {
                stats["Total"] = 0;
                stats["Administrateurs"] = 0;
                stats["Utilisateurs"] = 0;
                stats["Hommes"] = 0;
                stats["Femmes"] = 0;
            }

            return stats;
        }

        // Méthode pour obtenir le nombre de produits par secteur
        public static async Task<int> GetProduitsParSecteurAsync(int secteur)
        {
            try
            {
                var dbPath = GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string sql = "SELECT COUNT(*) FROM Article WHERE Secteur = @Secteur";
                    using (var cmd = new SqliteCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Secteur", secteur);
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

        public static async Task<Dictionary<string, string>> GetDatabaseInfoAsync()
        {
            var info = new Dictionary<string, string>();

            try
            {
                var dbPath = GetDatabasePath();
                info["Chemin"] = dbPath;

                if (File.Exists(dbPath))
                {
                    var fileInfo = new FileInfo(dbPath);
                    info["Taille"] = $"{fileInfo.Length} octets";
                    info["DateModification"] = fileInfo.LastWriteTime.ToString("dd/MM/yyyy HH:mm");
                    info["Existe"] = "Oui";
                }
                else
                {
                    info["Existe"] = "Non";
                }

                // Tester la connexion
                var connectionString = $"Data Source={dbPath};";
                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();
                    info["Connection"] = "OK";
                }
            }
            catch (Exception ex)
            {
                info["Erreur"] = ex.Message;
            }

            return info;
        }

        public static async Task<bool> EstAdmin(string nom)
        {
            try
            {
                var dbPath = GetDatabasePath();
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

        public static async Task<bool> VerifierCredentials(string nom, string motDePasse)
        {
            try
            {
                var dbPath = GetDatabasePath();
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

        // Méthode pour obtenir des statistiques complètes
        public static async Task<Dictionary<string, int>> GetStatistiquesAsync()
        {
            var stats = new Dictionary<string, int>();

            try
            {
                var dbPath = GetDatabasePath();
                var connectionString = $"Data Source={dbPath};";

                using (var connection = new SqliteConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Total produits
                    string sqlProduits = "SELECT COUNT(*) FROM Article";
                    using (var cmd = new SqliteCommand(sqlProduits, connection))
                    {
                        stats["TotalProduits"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }

                    // Total utilisateurs
                    string sqlUtilisateurs = "SELECT COUNT(*) FROM Utilisateur";
                    using (var cmd = new SqliteCommand(sqlUtilisateurs, connection))
                    {
                        stats["TotalUtilisateurs"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }

                    // Produits secteur 3
                    string sqlSecteur3 = "SELECT COUNT(*) FROM Article WHERE Secteur = 3";
                    using (var cmd = new SqliteCommand(sqlSecteur3, connection))
                    {
                        stats["ProduitsSecteur3"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    }

                    // Produits par secteur
                    for (int i = 1; i <= 7; i++)
                    {
                        string sqlSecteur = "SELECT COUNT(*) FROM Article WHERE Secteur = @Secteur";
                        using (var cmd = new SqliteCommand(sqlSecteur, connection))
                        {
                            cmd.Parameters.AddWithValue("@Secteur", i);
                            stats[$"Secteur{i}"] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                        }
                    }
                }
            }
            catch
            {
                // Valeurs par défaut en cas d'erreur
                stats["TotalProduits"] = 0;
                stats["TotalUtilisateurs"] = 0;
                stats["ProduitsSecteur3"] = 0;
            }

            return stats;
        }
    }
}