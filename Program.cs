using System;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Timers;


namespace Projet_BelleFleur_CHEVREAU_SAADI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "SERVER=localhost;PORT=3306;DATABASE=BelleFleur;UID=root;PASSWORD=Azerty123;";
            MySqlConnection connection = new MySqlConnection(connectionString);
            connection.Open();
            Main(connection);
            connection.Close();
            Console.ReadLine();
        }

        static string ChoixFleurs(MySqlConnection connection)
        //liste des marques
        {
            connection.Close();
            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idFleurs, nom_fleurs " +
                                  "FROM Fleurs " +
                                  "WHERE idFleurs IN (SELECT idFleurs FROM Produit WHERE typeBouquet = 'FleurUnitaire') ;";

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            string idFleurs = "";
            string nom_fleurs = "";
            while (reader.Read())// parcourt ligne par ligne
            {
                idFleurs = reader.GetString(0);
                nom_fleurs = reader.GetString(1);
                Console.WriteLine("La fleur associée à l'identifiant : " + idFleurs + "  ; est : " + nom_fleurs);
            }
            connection.Close();
            Console.WriteLine("Veuillez saisir les fleurs que vous souhaitez commander (en indiquant son identifiant en majuscule)");
            Console.WriteLine("\n");
            Console.WriteLine("Si vous souhaitez commander plusieurs fleurs identiques, écrivez : AAA pour 3 fleurs de type A");
            Console.WriteLine("Si vous ne souhaitez pas commander de fleurs, entrer Z");
            Console.ForegroundColor = ConsoleColor.Blue;
            string code = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            return code;
        }

        public static decimal CalculerPrixFleurs(MySqlConnection connection, string code, string email, string mdp)
        {

            decimal nouveauPrix = 0.00m;

            string[] idFleurs = new string[code.Length];

            for (int i = 0; i < code.Length; i++)
            {
                idFleurs[i] = Convert.ToString(code[i]); //Création du tableau de caractères de 'prénom'
            }

            connection.Close();
            connection.Open();
            // Pour chaque idFleurs contenu dans le code produit, on récupère le prix unitaire depuis la table Produit
            for (int i = 0; i < code.Length; i++)
            {
                MySqlCommand command = new MySqlCommand("SELECT prixProduit FROM Produit WHERE idFleurs=@id", connection);
                command.Parameters.AddWithValue("@id", idFleurs[i]);

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    nouveauPrix += Convert.ToDecimal(result); // On ajoute le prix unitaire au nouveau prix total
                }
            }
            decimal prixFinal1 = nouveauPrix - AfficherReducUniquement(connection, email, mdp) * (nouveauPrix / 100);
            connection.Close();

            return prixFinal1;
        }

        public static decimal CalculerNouveauPrixCompo(MySqlConnection connection, string code, string email, string mdp)//Cas où le client dispose d'une réduction (or ou bronze)
        {
            decimal nouveauPrix = 0.00m;
            connection.Close();
            connection.Open();

                MySqlCommand command = new MySqlCommand("SELECT prixProduit FROM Produit WHERE idFleurs=@id", connection);
                command.Parameters.AddWithValue("@id", code);
                object result = command.ExecuteScalar();

                if (result != null)
                {
                    nouveauPrix += Convert.ToDecimal(result); // On ajoute le prix unitaire au nouveau prix total
                }
            decimal prixFinal1 = nouveauPrix - AfficherReducUniquement(connection, email, mdp) * (nouveauPrix / 100);
            connection.Close();

            return prixFinal1;
        }

        static string ChoixAccessoires(MySqlConnection connection) 
        //liste des marques
        {
            connection.Close();
            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idAccessoire, nom_accessoire " +
                                  "FROM Accessoire " +
                                  "WHERE idAccessoire IN (SELECT idAccessoire FROM Produit WHERE typeBouquet = 'AccessoireUnitaire'); ";

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            string idAccessoire = "";
            string nom_accessoire = "";
            while (reader.Read())// parcourt ligne par ligne
            {
                idAccessoire = reader.GetString(0);
                nom_accessoire = reader.GetString(1);
                Console.WriteLine("L'accessoire associé à l'identifiant : " + idAccessoire + "  ; est : " + nom_accessoire);
            }

            connection.Close();
            Console.WriteLine("Veuillez saisir les accessoires que vous souhaitez commander (en indiquant son identifiant en majuscule)");
            Console.WriteLine("\n");
            Console.WriteLine("Si vous souhaitez commander plusieurs accessoires identiques, écrivez : NNN pour 3 accessoires de type N");
            Console.WriteLine("Si vous ne souhaitez pas commander d'accessoires, entrer Z");
            Console.ForegroundColor = ConsoleColor.Blue;
            string code1 = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            return code1;
        }

        static string ChoixCompo(MySqlConnection connection) //Cas Composition Florale
        //liste des marques
        {
            connection.Close();
            connection.Open();
            Console.WriteLine("Quelle composition florale souhaitez-vous ?");

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT nom_fleurs, idFleurs " +
                                  "FROM Fleurs " +
                                  "WHERE idFleurs IN (SELECT idFleurs FROM Produit WHERE typeBouquet = 'Standard'); ";

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            string nom_fleurs = "";
            string idFleurs = "";
            while (reader.Read())// parcourt ligne par ligne
            {
                nom_fleurs = reader.GetString(0);
                idFleurs = reader.GetString(1);
                Console.WriteLine("Composition : " + nom_fleurs + " dont l'identifiant est : " + idFleurs);
            }

            connection.Close();
            Console.WriteLine("Veuillez saisir la composition florale que vous souhaitez commander (en indiquant son identifiant en majuscule)");
            Console.WriteLine("\n");
            Console.ForegroundColor = ConsoleColor.Blue;
            string code2 = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            return code2;
        }

        public static decimal CalculerPrixAccessoires(MySqlConnection connection, string code, string email, string mdp)
        {
            decimal nouveauPrix = 0.00m;

            string[] idAccess = new string[code.Length];

            for (int i = 0; i < code.Length; i++)
            {
                idAccess[i] = Convert.ToString(code[i]); //Création du tableau de caractères de 'prénom'
            }

            connection.Close();
            connection.Open();
            // Pour chaque idFleurs contenu dans le code produit, on récupère le prix unitaire depuis la table Produit
            for (int i = 0; i < code.Length; i++)
            {
                MySqlCommand command = new MySqlCommand("SELECT prixProduit FROM Produit WHERE idFleurs=@id", connection);
                command.Parameters.AddWithValue("@id", idAccess[i]);

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    nouveauPrix += Convert.ToDecimal(result); // On ajoute le prix unitaire au nouveau prix total
                }
            }
            decimal prixFinal1 = nouveauPrix - AfficherReducUniquement(connection, email, mdp) * (nouveauPrix / 100);
            connection.Close();

            return prixFinal1;
        } //retourne le prix du choix d'accessoire


        //Cas des commandes persos + commandes compositions

        public static void CalculerNouveauStockFleurs(MySqlConnection connection, string code, int idBoutique)
        {
            int[] nouveauStock = new int[code.Length];

            string[] idAccess = new string[code.Length];

            for (int i = 0; i < code.Length; i++)
            {
                idAccess[i] = Convert.ToString(code[i]); //Création du tableau de caractères de 'prénom'
            }
            connection.Close();
            connection.Open();
            // Pour chaque idFleurs contenu dans le code produit, on récupère le prix unitaire depuis la table Produit
            for (int i = 0; i < code.Length; i++)
            {
                MySqlCommand command = new MySqlCommand("UPDATE DispoMagasin SET stock_magasin = stock_magasin - 1 WHERE idFleurs=@id AND idBoutique = @id_boutique ", connection);
                command.Parameters.AddWithValue("@id", idAccess[i]);
                command.Parameters.AddWithValue("@id_boutique", idBoutique);
                command.ExecuteNonQuery();
            }

            connection.Close();
        }

        public static void CalculerNouveauStockAccess(MySqlConnection connection, string code, int idBoutique)
        {
            int[] nouveauStock = new int[code.Length];

            string[] idAccess = new string[code.Length];

            for (int i = 0; i < code.Length; i++)
            {
                idAccess[i] = Convert.ToString(code[i]); //Création du tableau de caractères de 'prénom'
            }
            connection.Close();
            connection.Open();
            // Pour chaque idFleurs contenu dans le code produit, on récupère le prix unitaire depuis la table Produit
            for (int i = 0; i < code.Length; i++)
            {
                MySqlCommand command = new MySqlCommand("UPDATE DispoMagasin SET stock_magasin = stock_magasin - 1 WHERE idAccessoire=@id AND idBoutique = @id_boutique ", connection);
                command.Parameters.AddWithValue("@id", idAccess[i]);
                command.Parameters.AddWithValue("@id_boutique", idBoutique);
                command.ExecuteNonQuery();
            }

            connection.Close();
        }



        static void NewFleurPerso(MySqlConnection connection, string idFleurs)
        {
            string nom_fleurs = "Fleurs Perso";

            connection.Close();

            connection.Open();
            // Obtenir le plus grand idProduit existant et ajouter 1 pour le nouveau produit
            MySqlCommand command = connection.CreateCommand();

            command.CommandText = "INSERT INTO Fleurs (idFleurs, nom_fleurs) " +
                                    "VALUES (@idFleurs, @nom_fleurs)";
            command.Parameters.AddWithValue("@idFleurs", idFleurs);
            command.Parameters.AddWithValue("@nom_fleurs", nom_fleurs);
            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                Console.WriteLine($"Le produit {idFleurs} {nom_fleurs} a été créé avec succès.");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création du produit.");
            }
            connection.Close();
        }

        static void NewAccessPerso(MySqlConnection connection, string idAccess)
        {
            string nom_accessoires = "Accessoire Perso";
            connection.Close();

            connection.Open();
            // Obtenir le plus grand idProduit existant et ajouter 1 pour le nouveau produit
            MySqlCommand command = connection.CreateCommand();

            command.CommandText = "INSERT INTO Accessoire (idAccessoire, nom_accessoire) " +
                                    "VALUES (@idAccess, @nom_accessoire)";
            command.Parameters.AddWithValue("@idAccess", idAccess);
            command.Parameters.AddWithValue("@nom_accessoire", nom_accessoires);
            int rowsAffected = command.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                Console.WriteLine($"Le produit {idAccess} {nom_accessoires} a été créé avec succès.");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création du produit.");
            }
            connection.Close();
        }

        static int NewProduitPerso(MySqlConnection connection, string email, string mdp, int idBoutique)
        {
            connection.Close();
            string idFleurs = ChoixFleurs(connection);

            string idAccess = ChoixAccessoires(connection);

            decimal prix = CalculerPrixFleurs(connection, idFleurs, email, mdp) + CalculerPrixAccessoires(connection, idAccess, email, mdp);

            string typeBouquet = "BouquetPerso";

            connection.Open();
            MySqlCommand command1 = connection.CreateCommand();
            command1.CommandText = "SELECT COUNT(*) FROM Fleurs WHERE idFleurs = @idFleurs ";
            command1.Parameters.AddWithValue("@idFleurs", idFleurs);
            int count = Convert.ToInt32(command1.ExecuteScalar());

            if (count == 0)
            {
                NewFleurPerso(connection, idFleurs);
            }
            connection.Close();
            connection.Open();
            MySqlCommand command2 = connection.CreateCommand();
            command2.CommandText = "SELECT COUNT(*) FROM Accessoire WHERE idAccessoire = @idAccessoire ";
            command2.Parameters.AddWithValue("@idAccessoire", idAccess);
            int count1 = Convert.ToInt32(command2.ExecuteScalar());
            if (count1 == 0)
            {
                NewAccessPerso(connection, idAccess);
            }
            connection.Close();


            connection.Open();
            // Obtenir le plus grand idProduit existant et ajouter 1 pour le nouveau produit
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(idProduit) FROM Produit";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO Produit (idProduit, typeBouquet, prixProduit, idFleurs, idAccessoire) " +
                                    "VALUES (@idProduit, @typeBouquet, @prixProduit, @idFleurs, @idAccessoire)";
            command.Parameters.AddWithValue("@idProduit", newId);
            command.Parameters.AddWithValue("@typeBouquet", typeBouquet);
            command.Parameters.AddWithValue("@prixProduit", prix);
            command.Parameters.AddWithValue("@idFleurs", idFleurs);
            command.Parameters.AddWithValue("@idAccessoire", idAccess);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Le produit {idFleurs} {idAccess} a été créé avec succès.");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création du produit.");
            }
            connection.Close();
            CalculerNouveauStockFleurs(connection, idFleurs, idBoutique);
            CalculerNouveauStockAccess(connection, idAccess, idBoutique);
            return newId;
        }

        static int NewProduitCompo(MySqlConnection connection, string email, string mdp, int idBoutique)
        {
            connection.Close();
            string idFleurs = ChoixCompo(connection);

            string idAccess = "Z";

            decimal prix = CalculerNouveauPrixCompo(connection, idFleurs, email, mdp);

            string typeBouquet = "Standard";

            connection.Open();
            MySqlCommand command1 = connection.CreateCommand();
            command1.CommandText = "SELECT COUNT(*) FROM Fleurs WHERE idFleurs = @idFleurs ";
            command1.Parameters.AddWithValue("@idFleurs", idFleurs);
            int count = Convert.ToInt32(command1.ExecuteScalar());

            if (count == 0)
            {
                NewFleurPerso(connection, idFleurs);
            }
            connection.Close();
            connection.Open();
            MySqlCommand command2 = connection.CreateCommand();
            command2.CommandText = "SELECT COUNT(*) FROM Accessoire WHERE idAccessoire = @idAccessoire ";
            command2.Parameters.AddWithValue("@idAccessoire", idAccess);
            int count1 = Convert.ToInt32(command2.ExecuteScalar());
            if (count1 == 0)
            {
                NewAccessPerso(connection, idAccess);
            }
            connection.Close();


            connection.Open();
            // Obtenir le plus grand idProduit existant et ajouter 1 pour le nouveau produit
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(idProduit) FROM Produit";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO Produit (idProduit, typeBouquet, prixProduit, idFleurs, idAccessoire) " +
                                    "VALUES (@idProduit, @typeBouquet, @prixProduit, @idFleurs, @idAccessoire)";
            command.Parameters.AddWithValue("@idProduit", newId);
            command.Parameters.AddWithValue("@typeBouquet", typeBouquet);
            command.Parameters.AddWithValue("@prixProduit", prix);
            command.Parameters.AddWithValue("@idFleurs", idFleurs);
            command.Parameters.AddWithValue("@idAccessoire", idAccess);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Le produit {idFleurs} {idAccess} a été créé avec succès.");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création du produit.");
            }
            connection.Close();
            CalculerNouveauStockFleurs(connection, idFleurs, idBoutique);
            return newId;
        }


        public static int RetourneridClient(MySqlConnection connection, string email, string mdp)
        {
            connection.Close();
            connection.Open();
            int idClient = 001;
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idClient FROM Client WHERE email = @Email AND mdp = @Mdp";
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Mdp", mdp);

            object result = command.ExecuteScalar();
                if (result != null)
                {
                    idClient = Convert.ToInt32(result); 
                }
            connection.Close();

            return idClient;
        }

        public static string RetournerAdresse(MySqlConnection connection, string email, string mdp)
        {
            connection.Close();
            connection.Open();
            string adresse_liv = "";
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT adresse FROM Client WHERE email = @Email AND mdp = @Mdp";
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Mdp", mdp);

            object result = command.ExecuteScalar();
            if (result != null)
            {
                adresse_liv = Convert.ToString(result);
            }
            connection.Close();

            return adresse_liv;
        }

        static decimal AfficherPrixProduit(MySqlConnection connection, int idProduit)
        {
            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT prixProduit, idProduit FROM Produit WHERE idProduit IN (SELECT idProduit FROM BondeCommande WHERE idProduit = @idProduit) ; ";
            command.Parameters.AddWithValue("@idProduit", idProduit);

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            decimal prixProduit = 0.00m;
            while (reader.Read())// parcourt ligne par ligne
            {
                prixProduit = reader.GetDecimal(0);
            }
            connection.Close();
            return prixProduit;
        }



        static int NewCommandePerso(MySqlConnection connection, string email, string mdp)
        {
            connection.Close();


            Console.WriteLine("Dans quelle boutique voulez-vous commander ? ");
            Console.WriteLine("Influence 1, Influence 2, ou Influence 3 ?");
            Console.WriteLine("Taper 1, 2 ou 3");
            Console.ForegroundColor = ConsoleColor.Blue;
            int choix = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            int idBoutique;
            switch(choix)
            {
                case 1:
                    idBoutique = 111;
                    break;
                case 2:
                    idBoutique = 222;
                    break;
                case 3:
                    idBoutique = 333;
                    break;
                default:
                    idBoutique = 111;
                    break;
            }
            int idProduit = NewProduitPerso(connection, email, mdp, idBoutique);
            Console.WriteLine("Saisissez le message qui accompagnera ce produit : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string message = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            DateTime date_commande = DateTime.Today;
            DateTime date_liv = date_commande.AddDays(10);

            string description_produit = "Commande Perso";

            int idClient = RetourneridClient(connection, email, mdp);
            string adresse_liv = RetournerAdresse(connection, email, mdp);

            connection.Open();
            // Obtenir le plus grand idProduit existant et ajouter 1 pour le nouveau produit
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(num_bc) FROM BondeCommande";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null && maxId != DBNull.Value)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO BondeCommande (num_bc, adresse_liv, message, date_liv, date_commande, description_produit, idProduit, idClient, idBoutique) " +
                                    "VALUES (@num_bc, @adresse_liv, @message, @date_liv, @date_commande, @description_produit, @idProduit, @idClient, @idBoutique)";
            command.Parameters.AddWithValue("@num_bc", newId);
            command.Parameters.AddWithValue("@adresse_liv", adresse_liv);
            command.Parameters.AddWithValue("@message", message);
            command.Parameters.AddWithValue("@date_liv", date_liv);
            command.Parameters.AddWithValue("@date_commande", date_commande);
            command.Parameters.AddWithValue("@description_produit", description_produit);
            command.Parameters.AddWithValue("@idProduit", idProduit);
            command.Parameters.AddWithValue("@idClient", idClient);
            command.Parameters.AddWithValue("@idBoutique", idBoutique);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"La commande {newId} qui sera livré à l'adresse : {adresse_liv} a été créée avec succès.");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création de la commande.");
            }
            connection.Close();
            decimal prixProduit = AfficherPrixProduit(connection, idProduit);
            Console.WriteLine("Le produit que vous avez commandé a un prix égal à : " + prixProduit + " euros.");
            return newId;
        } //Nouvelle commande, or commande de compositions florales déjà existantes

        static int NewCommandeCompo(MySqlConnection connection, string email, string mdp)
        {
            connection.Close();



            Console.WriteLine("Dans quelle boutique voulez-vous commander ? ");
            Console.WriteLine("Influence 1, Influence 2, ou Influence 3 ?");
            Console.WriteLine("Taper 1, 2 ou 3");
            Console.ForegroundColor = ConsoleColor.Blue;
            int choix = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            int idBoutique;
            switch (choix)
            {
                case 1:
                    idBoutique = 111;
                    break;
                case 2:
                    idBoutique = 222;
                    break;
                case 3:
                    idBoutique = 333;
                    break;
                default:
                    idBoutique = 111;
                    break;
            }
            int idProduit = NewProduitCompo(connection, email, mdp, idBoutique);

            Console.WriteLine("Saisissez le message qui accompagnera ce produit : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string message = Convert.ToString(Console.ReadLine());
            Console.ResetColor();

            DateTime date_commande = DateTime.Today;
            DateTime date_liv = date_commande.AddDays(10);

            string description_produit = "Commande Composition Florale";

            int idClient = RetourneridClient(connection, email, mdp);
            string adresse_liv = RetournerAdresse(connection, email, mdp);

            connection.Open();
            // Obtenir le plus grand idProduit existant et ajouter 1 pour le nouveau produit
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(num_bc) FROM BondeCommande";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null && maxId != DBNull.Value)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO BondeCommande (num_bc, adresse_liv, message, date_liv, date_commande, description_produit, idProduit, idClient, idBoutique) " +
                                    "VALUES (@num_bc, @adresse_liv, @message, @date_liv, @date_commande, @description_produit, @idProduit, @idClient, @idBoutique)";
            command.Parameters.AddWithValue("@num_bc", newId);
            command.Parameters.AddWithValue("@adresse_liv", adresse_liv);
            command.Parameters.AddWithValue("@message", message);
            command.Parameters.AddWithValue("@date_liv", date_liv);
            command.Parameters.AddWithValue("@date_commande", date_commande);
            command.Parameters.AddWithValue("@description_produit", description_produit);
            command.Parameters.AddWithValue("@idProduit", idProduit);
            command.Parameters.AddWithValue("@idClient", idClient);
            command.Parameters.AddWithValue("@idBoutique", idBoutique);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"La commande {newId} qui sera livré à l'adresse : {adresse_liv} a été créée avec succès.");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création de la commande.");
            }
            connection.Close();
            decimal prixProduit = AfficherPrixProduit(connection, idProduit);
            Console.WriteLine("Le produit que vous avez commandé a un prix égal à : " + prixProduit + " euros.");
            return newId;
        } //Nouvelle commande - composition florale

        static int NewCommandePerso2(MySqlConnection connection, string email, string mdp)
        {
            Console.WriteLine("Les délais de livraison sont estimés à 20 jours pour une commande de ce type");
            connection.Close();
            int idProduit = 000;

            Console.WriteLine("Dans quelle boutique voulez-vous commander ? ");
            Console.WriteLine("Influence 1, Influence 2, ou Influence 3 ?");
            Console.WriteLine("Taper 1, 2 ou 3");
            Console.ForegroundColor = ConsoleColor.Blue;
            int choix = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            int idBoutique;
            switch (choix)
            {
                case 1:
                    idBoutique = 111;
                    break;
                case 2:
                    idBoutique = 222;
                    break;
                case 3:
                    idBoutique = 333;
                    break;
                default:
                    idBoutique = 111;
                    break;
            }

            Console.WriteLine("Écrivez le message qui acompagnera cette création : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string message = Convert.ToString(Console.ReadLine());
            Console.ResetColor();

            DateTime date_commande = DateTime.Today;
            DateTime date_liv = date_commande.AddDays(20);

            Console.WriteLine("Donnez-nous une description précise de ce que vous souhaitez, accompagné d'un prix");
            Console.ForegroundColor = ConsoleColor.Blue;
            string description_produit = Convert.ToString(Console.ReadLine());
            Console.ResetColor();

            int idClient = RetourneridClient(connection, email, mdp);
            string adresse_liv = RetournerAdresse(connection, email, mdp);

            connection.Open();
            // Obtenir le plus grand idProduit existant et ajouter 1 pour le nouveau produit
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(num_bc) FROM BondeCommande";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null && maxId != DBNull.Value)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO BondeCommande (num_bc, adresse_liv, message, date_liv, date_commande, description_produit, idProduit, idClient, idBoutique) " +
                                    "VALUES (@num_bc, @adresse_liv, @message, @date_liv, @date_commande, @description_produit, @idProduit, @idClient, @idBoutique)";
            command.Parameters.AddWithValue("@num_bc", newId);
            command.Parameters.AddWithValue("@adresse_liv", adresse_liv);
            command.Parameters.AddWithValue("@message", message);
            command.Parameters.AddWithValue("@date_liv", date_liv);
            command.Parameters.AddWithValue("@date_commande", date_commande);
            command.Parameters.AddWithValue("@description_produit", description_produit);
            command.Parameters.AddWithValue("@idProduit", idProduit);
            command.Parameters.AddWithValue("@idClient", idClient);
            command.Parameters.AddWithValue("@idBoutique", idBoutique);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"La commande {newId} qui sera livré à l'adresse : {adresse_liv} a été créée avec succès. Elle va à présent être traitée par nos fleuristes.");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création de la commande.");
            }
            connection.Close();
            Console.WriteLine("Nous vous tiendrons informés de l'avancée de votre création. Monsieur Bellefleur vous remercie pour votre confiance.");
            return newId;
        } //Nouvelle commande - composition existante (belle maman, la mariée...) avec maj des stocks




        static void Union(MySqlConnection connection)
        {
            connection.Close();
            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "(SELECT idProduit, prixProduit " +
                                  "FROM Produit " +
                                  "WHERE idFleurs LIKE '%A%' " +
                                  "AND idAccessoire = 'Z') " +
                                  "UNION " +
                                  "(SELECT idProduit, prixProduit " +
                                  "FROM Produit " +
                                  "WHERE idAccessoire LIKE '%N%')";


            MySqlDataReader reader;
            reader = command.ExecuteReader();

            int idProduit;
            //string idFleurs = "";
            int prixProduit;
            //string idAccessoire = "";
            Console.WriteLine("Voici la liste des produits (identifants) et leur prix :");
            Console.WriteLine("\n");
            while (reader.Read())   // parcours ligne par ligne
            {
                idProduit = reader.GetInt32(0); // récupération 1ère colonne (selon la requête !)
                prixProduit = reader.GetInt32(1);  // récupération 3ème colonne colonne (selon la requête !) "prixProduit"

                Console.WriteLine("Le produit ayant l'identifiant : " + idProduit + " coûte : " + prixProduit + " euros.");
            }

            connection.Close();
        } 

        static void CommandesEntreCertainesDates1(MySqlConnection connection) //sans dates personnalisables
        // moyenne de prix de journée
        {
            connection.Close();
            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT C.nom, C.prenom, P.typeBouquet, P.prixProduit, BC.date_liv " +
                                  "FROM Client C " +
                                  "INNER JOIN BondeCommande BC ON C.idClient = BC.idClient " +
                                  "INNER JOIN Produit P ON BC.idProduit = P.idProduit " +
                                  "WHERE BC.date_liv BETWEEN '2023/04/15' AND '2023/04/26' ";

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            string nom = "";
            string prenom = "";
            string typeBouquet = "";
            int prixProduit;
            DateTime date_liv;
            while (reader.Read())                           // parcours ligne par ligne
            {
                nom = reader.GetString(0);  // récupération de la 1nde colonne (selon la requête !)
                prenom = reader.GetString(1);
                typeBouquet = reader.GetString(2);
                prixProduit = reader.GetInt32(3);
                date_liv = reader.GetDateTime(4);
                Console.WriteLine("Le client " + nom + " " + prenom + " a commandé " + typeBouquet + " qui coûte " + prixProduit + " euros à la date " + date_liv);
            }


            connection.Close();
        }
        static void CommandesEntreCertainesDates(MySqlConnection connection)
        {
            connection.Close();
            connection.Open();
            Console.Write("Entrez la date de début (format AAAA-MM-JJ) : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            DateTime dateDebut = DateTime.Parse(Console.ReadLine());
            Console.ResetColor();
            Console.Write("Entrez la date de fin (format AAAA-MM-JJ) : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            DateTime dateFin = DateTime.Parse(Console.ReadLine());
            Console.ResetColor();
            connection.Close();
            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT C.nom, C.prenom, P.typeBouquet, P.prixProduit, BC.date_liv " +
                                  "FROM Client C " +
                                  "INNER JOIN BondeCommande BC ON C.idClient = BC.idClient " +
                                  "INNER JOIN Produit P ON BC.idProduit = P.idProduit " +
                                  "WHERE BC.date_liv BETWEEN @dateDebut AND @dateFin";
            command.Parameters.AddWithValue("@dateDebut", dateDebut);
            command.Parameters.AddWithValue("@dateFin", dateFin);

            MySqlDataReader reader = command.ExecuteReader();

            if (reader.HasRows) // Vérification si le résultat de la requête n'est pas vide
            {
                while (reader.Read()) // parcours ligne par ligne
                {
                    string nom = reader.GetString(0); // récupération de la 1nde colonne (selon la requête !)
                    string prenom = reader.GetString(1);
                    string typeBouquet = reader.GetString(2);
                    int prixProduit = reader.GetInt32(3);
                    DateTime date_liv = reader.GetDateTime(4);
                    Console.WriteLine("Le client " + nom + " " + prenom + " a commandé " + typeBouquet + " qui coûte " + prixProduit + " euros à la date " + date_liv);
                }
            }
            else
            {
                Console.WriteLine("Il n'y a pas eu de commandes entre " + dateDebut.ToString("yyyy-MM-dd") + " et " + dateFin.ToString("yyyy-MM-dd"));
            }

            connection.Close();
        } //avec choix des dates par l'utilisateur




        //Méthodes dans le Main - Client :

        static void Affichage(MySqlConnection connection, string email, string mdp)
        // min de prix de journée
        {
            connection.Close();
            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idClient, nom, prenom "
                                + "FROM Client "
                                + "WHERE email = @Email AND mdp = @Mdp; ";
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Mdp", mdp);

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            int idClient;
            string nom = "";
            string prenom = "";
            while (reader.Read())                           // parcours ligne par ligne
            {
                idClient = reader.GetInt32(0);  // récupération de la 1nde colonne (selon la requête !)
                nom = reader.GetString(1);
                prenom = reader.GetString(2);
                Console.WriteLine("Connexion réussie. Bienvenue " + nom + " " + prenom + " (idClient : " + idClient + ")");
            }


            connection.Close();
        }

        static void InfoCommande(MySqlConnection connection, string email)
        // min de prix de journée
        {
            connection.Close();
            connection.Open();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT num_bc, message, date_liv, date_commande, idProduit, idBoutique " +
                                  "FROM BondeCommande " +
                                  "WHERE idClient = (SELECT idClient FROM Client WHERE email = @Email); ";
            command.Parameters.AddWithValue("@Email", email);

            MySqlDataReader reader;
            reader = command.ExecuteReader();
            Console.WriteLine("Voici vos commandes passées :");
            Console.WriteLine("\n");
            int num_bc;
            string message = "";
            DateTime date_liv;
            DateTime date_commande;
            int idProduit;
            int idBoutique;
            while (reader.Read())                           // parcours ligne par ligne
            {
                num_bc = reader.GetInt32(0);
                message = reader.GetString(1);
                date_liv = reader.GetDateTime(2);
                date_commande = reader.GetDateTime(3);
                idProduit = reader.GetInt32(4);
                idBoutique = reader.GetInt32(5);
                Console.WriteLine("Code Commande : " + num_bc + " ; Message : " + message + " ; Date de livraison : " + date_liv + " ; Date de Commande : " + date_commande + " ; Identifiant Produit : " + idProduit + " ; Boutique : " + idBoutique);
            }


            connection.Close();
        }

        static void CreerNouveauClient(MySqlConnection connection)
        {
            Console.WriteLine("Création d'un nouveau client");
            Console.WriteLine("Veuillez renseigner les informations suivantes :");

            Console.Write("Nom : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string nom = Console.ReadLine();
            Console.ResetColor();

            Console.Write("Prénom : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string prenom = Console.ReadLine();
            Console.ResetColor();

            Console.Write("Téléphone : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            int num_tel = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();

            Console.Write("Email : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string email = Console.ReadLine();
            Console.ResetColor();

            Console.Write("Mot de passe : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string mdp = Console.ReadLine();
            Console.ResetColor();

            Console.Write("Adresse : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string adresse = Console.ReadLine();
            Console.ResetColor();

            Console.Write("Numéro de carte bancaire (4 derniers chiffres) : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            int num_cb = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();

            string statut = "Pas de statut";

            // Obtenir le plus grand idClient existant et ajouter 1 pour le nouveau client
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(idClient) FROM Client";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null && maxId != DBNull.Value)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO Client (idClient, nom, prenom, num_tel, email, mdp, adresse, num_cb, statut) " +
                                    "VALUES (@idClient, @nom, @prenom, @num_tel, @email, @mdp, @adresse, @num_cb, @statut)";
            command.Parameters.AddWithValue("@idClient", newId);
            command.Parameters.AddWithValue("@nom", nom);
            command.Parameters.AddWithValue("@prenom", prenom);
            command.Parameters.AddWithValue("@num_tel", num_tel);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@mdp", mdp);
            command.Parameters.AddWithValue("@adresse", adresse);
            command.Parameters.AddWithValue("@num_cb", num_cb);
            command.Parameters.AddWithValue("@statut", statut);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Le client {prenom} {nom} a été créé avec succès.");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création du client.");
            }
        }

        static void NouveauProduit(MySqlConnection connection)
        //liste des marques
        {
            connection.Close();
            connection.Open();
            Console.WriteLine("Si vous souhaitez commander une fleur unitaire, tapez 1 : ");
            Console.WriteLine("Si vous souhaitez commander un accessoire unitaire, tapez 2 : ");
            Console.WriteLine("Si vous souhaitez passer une commande personnalisée avec des produits que vous connaissez déjà, tapez 3 : ");
            Console.WriteLine("Si vous souhaitez passer une commande personnalisée en ne sachant pas exactement ce que vous voulez, tapez 4 :");
            Console.ForegroundColor = ConsoleColor.Blue;
            int choix = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            switch(choix)
            {
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    string code1 = ChoixAccessoires(connection);
                    string code2 = ChoixFleurs(connection);

                    string code3 = code1 + code2; //code produit
                    break;
                case 4:
                    break;
            }
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = " SELECT idFleurs FROM Fleurs ;";

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            string idFleurs;
            while (reader.Read())// parcourt ligne par ligne
            {
                // prix = Convert.ToInt32(Console.ReadLine());
                idFleurs = reader.GetString(0);  // récupération de la 1ère colonne (il n'y en a qu'une dans la requête !)
                Console.WriteLine(idFleurs);
            }
          connection.Close();
        }

        static void CreerNouveauStatutNewCommandePerso(MySqlConnection connection, string email, string mdp)
        {

            string etat_commande = "VINV";

            int num_bc = NewCommandePerso(connection, email, mdp);
            connection.Close();
            connection.Open();

            // Obtenir le plus grand idClient existant et ajouter 1 pour le nouveau client
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(idCommande) FROM StatutCommande";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null && maxId != DBNull.Value)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO StatutCommande (idCommande, etat_commande, num_bc) " +
                                    "VALUES (@newId, @etat_commande, @num_bc)";
            command.Parameters.AddWithValue("@newId", newId);
            command.Parameters.AddWithValue("@etat_commande", etat_commande);
            command.Parameters.AddWithValue("@num_bc", num_bc);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Votre commande porte le statut {etat_commande}");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création du statut commande.");
            }
            connection.Close();
        }
        static void CreerNouveauStatutNewCommandeCompo(MySqlConnection connection, string email, string mdp)
        {

            string etat_commande = "VINV";

            int num_bc = NewCommandeCompo(connection, email, mdp);
            connection.Close();
            connection.Open();
            // Obtenir le plus grand idClient existant et ajouter 1 pour le nouveau client
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(idCommande) FROM StatutCommande";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null && maxId != DBNull.Value)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO StatutCommande (idCommande, etat_commande, num_bc) " +
                                    "VALUES (@newId, @etat_commande, @num_bc)";
            command.Parameters.AddWithValue("@newId", newId);
            command.Parameters.AddWithValue("@etat_commande", etat_commande);
            command.Parameters.AddWithValue("@num_bc", num_bc);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Votre commande porte le statut {etat_commande}");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création du statut commande.");
            }
            connection.Close();
        }
        static void CreerNouveauStatutNewCommandePerso2(MySqlConnection connection, string email, string mdp)
        {

            string etat_commande = "VINV";

            int num_bc = NewCommandePerso2(connection, email, mdp);
            connection.Close();
            connection.Open();
            // Obtenir le plus grand idClient existant et ajouter 1 pour le nouveau client
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT MAX(idCommande) FROM StatutCommande";
            object maxId = command.ExecuteScalar();
            int newId = 1;
            if (maxId != null && maxId != DBNull.Value)
            {
                newId = (int)maxId + 1;
            }


            // Insérer le nouveau client dans la table Client
            command.CommandText = "INSERT INTO StatutCommande (idCommande, etat_commande, num_bc) " +
                                    "VALUES (@newId, @etat_commande, @num_bc)";
            command.Parameters.AddWithValue("@newId", newId);
            command.Parameters.AddWithValue("@etat_commande", etat_commande);
            command.Parameters.AddWithValue("@num_bc", num_bc);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Votre commande porte le statut {etat_commande}");
            }
            else
            {
                Console.WriteLine("Une erreur est survenue lors de la création du statut commande.");
            }
            connection.Close();
        }
        static void CommandeSimilaire(MySqlConnection connection)
        {
            // connection.Open();
            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT C1.nom, C2.nom " +
                                  "FROM Client C1 " +
                                  "INNER JOIN BondeCommande B1 ON B1.idClient = C1.idClient " +
                                  "INNER JOIN BondeCommande B2 ON B1.description_produit = B2.description_produit " +
                                  "INNER JOIN Client C2 ON B2.idClient = C2.idClient " +
                                  "WHERE C1.nom < C2.nom ";

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            string nom1 = "";
            string nom2 = "";

            while (reader.Read())                           // parcours ligne par ligne
            {
                nom1 = reader.GetString(0);
                nom2 = reader.GetString(1);
                // récupération de la 1nde colonne (selon la requête !)
                Console.WriteLine(nom1 + " a les mêmes commandes que " + nom2);
            }
            connection.Close();
        }



        //Statistiques

        static void PrixMoyen(MySqlConnection connection)
        {

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText =
                                   "SELECT AVG(prixProduit) AS prixMoyen " +
                                   "FROM Produit; ";

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            Double prixProduit;
            while (reader.Read())// parcourt ligne par ligne
            {
                prixProduit = reader.GetDouble(0);
                Console.WriteLine("Le prix moyen des commandes dans toutes les boutique est de : " + prixProduit + " euros.");
            }
            connection.Close();

        }

        static void BouquetPlusVendu(MySqlConnection connection)
        {

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText =
                                   "SELECT Produit.idProduit, COUNT(*) as tot_vente " +
                                   "FROM BondeCommande " +
                                   "INNER JOIN Produit ON BondeCommande.idProduit = Produit.idProduit " +
                                   "GROUP BY Produit.idProduit " +
                                   "HAVING tot_vente = ( " +
                                   "SELECT MAX(ventes.tot_vente) " +
                                   "FROM( " +
                                   "SELECT COUNT(*) as tot_vente " +
                                   "FROM BondeCommande " +
                                   "INNER JOIN Produit ON BondeCommande.idProduit = Produit.idProduit " +
                                   "GROUP BY Produit.idProduit " +
                                   ")AS ventes); ";


            MySqlDataReader reader;
            reader = command.ExecuteReader();

            string idProduit = "";
            int tot_vente;
            while (reader.Read())// parcourt ligne par ligne
            {
                idProduit = reader.GetString(0);
                tot_vente = reader.GetInt32(1); // récupération de la 1ère colonne (il n'y en a qu'une dans la requête !)
                Console.WriteLine("Le bouquet le plus vendu a pour identifiant " + idProduit + " avec " + tot_vente + " ventes.");
            }
            connection.Close();
        }

        static void ProduitMoinsVendu(MySqlConnection connection)
        {

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText =
                                   "SELECT Produit.idProduit, COUNT(*) as tot_vente " +
                                   "FROM BondeCommande " +
                                   "INNER JOIN Produit ON BondeCommande.idProduit = Produit.idProduit " +
                                   "GROUP BY Produit.idProduit " +
                                   "HAVING tot_vente = ( " +
                                   "SELECT MIN(ventes.tot_vente) " +
                                   "FROM( " +
                                   "SELECT COUNT(*) as tot_vente " +
                                   "FROM BondeCommande " +
                                   "INNER JOIN Produit ON BondeCommande.idProduit = Produit.idProduit " +
                                   "GROUP BY Produit.idProduit " +
                                   ")AS ventes); ";


            MySqlDataReader reader;
            reader = command.ExecuteReader();

            string idProduit = "";
            int tot_vente;
            while (reader.Read())// parcourt ligne par ligne
            {
                idProduit = reader.GetString(0);
                tot_vente = reader.GetInt32(1); // récupération de la 1ère colonne (il n'y en a qu'une dans la requête !)
                Console.WriteLine("Le bouquet le moins vendu a pour identifiant " + idProduit + " avec " + tot_vente + " vente.");
            }
            connection.Close();
        }

        static void LeMeilleurClient(MySqlConnection connection)
        {

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText =
                                   "SELECT Client.idClient, prenom, nom, COUNT(*) AS NbCommande " +
                                   "FROM BondeCommande " +
                                   "INNER JOIN Client ON BondeCommande.idClient = Client.idClient " +
                                   "GROUP BY idClient " +
                                   "HAVING COUNT(*) = ( " +
                                   "SELECT MAX(NbCommande) " +
                                   "FROM( " +
                                   "SELECT COUNT(*) AS NbCommande " +
                                   "FROM BondeCommande " +
                                   "GROUP BY idClient " +
                                   ")AS LeMeilleurClient); ";


            MySqlDataReader reader;
            reader = command.ExecuteReader();

            int idClient;
            string prenom = "";
            string nom = "";
            int NbCommande;
            while (reader.Read())// parcourt ligne par ligne
            {
                idClient = reader.GetInt32(0);
                prenom = reader.GetString(1);
                nom = reader.GetString(2);
                NbCommande = reader.GetInt32(3);
                Console.WriteLine("Le/la meilleur(e) client(e) est : " + prenom + " " + nom + " , a pour identifant " + idClient + " et a effectué " + NbCommande + " commandes.");
            }
            connection.Close();
        }

        static void LaMeilleureBoutique(MySqlConnection connection)
        {

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText =
                                   "SELECT Boutiques.idBoutique, nom_boutique, SUM(prixProduit) AS ChiffreAffaires " +
                                   "FROM BondeCommande " +
                                   "INNER JOIN Produit ON BondeCommande.idProduit = Produit.idProduit " +
                                   "INNER JOIN Boutiques ON BondeCommande.idBoutique = Boutiques.idBoutique " +
                                   "GROUP BY Boutiques.idBoutique " +
                                   "HAVING SUM(prixProduit) = ( " +
                                   "SELECT MAX(ChiffreAffaires) " +
                                   "FROM( " +
                                   "SELECT SUM(prixProduit) AS ChiffreAffaires " +
                                   "FROM BondeCommande " +
                                   "INNER JOIN Produit ON BondeCommande.idProduit = Produit.idProduit  " +
                                   "INNER JOIN Boutiques ON BondeCommande.idBoutique = Boutiques.idBoutique " +
                                   "GROUP BY Boutiques.idBoutique " +
                                   ")AS MaxChiffresAffaires); ";



            MySqlDataReader reader;
            reader = command.ExecuteReader();

            int idBoutique;
            string nom_boutique = "";
            int ChiffreAffaires;
            while (reader.Read())// parcourt ligne par ligne
            {
                idBoutique = reader.GetInt32(0);
                nom_boutique = reader.GetString(1);
                ChiffreAffaires = reader.GetInt32(2);
                Console.WriteLine("La boutique qui a fait le plus de chiffre d'affaire est  : " + nom_boutique + " , ayant pour identfiant " + idBoutique + "  et a généré au total " + ChiffreAffaires + " euros.");
            }
            connection.Close();
        }

        //Méthodes pour le fleuriste

        static void StockBoutique(MySqlConnection connection)
        {
            //connection.Open();
            connection.Close();
            connection.Open();
            Console.WriteLine("Entrez l'id du magasin dont vous souhaitez afficher le stock : ");
            Console.WriteLine("Saisissez : 111 pour 'Influence 1',222 pour 'Influence ',333 pour 'Influence 3 ");
            Console.ForegroundColor = ConsoleColor.Blue;
            int idBoutique = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idFleurs,stock_magasin " +
                                  "FROM DispoMagasin " +
                                  "WHERE idAccessoire = 'Z' AND idBoutique=@idBoutique ";
            command.Parameters.AddWithValue("@idBoutique", idBoutique);

            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("Stock pour les fleurs :");
            while (reader.Read())
            {
                string idFleurs = reader.GetString(0);
                int stock_magasin = reader.GetInt32(1);
                Console.WriteLine("ID fleurs : " + idFleurs + ", Stock : " + stock_magasin);
            }

            reader.Close();

            command.CommandText = "SELECT idAccessoire, stock_magasin " +
                                  "FROM dispomagasin " +
                                  "WHERE idFleurs = 'Z' AND idBoutique=@idBoutique ";
            reader = command.ExecuteReader();

            Console.WriteLine("Stock pour les accessoires :");
            while (reader.Read())
            {
                string idAccessoire = reader.GetString(0);
                int stock_magasin = reader.GetInt32(1);
                Console.WriteLine("ID accessoire : " + idAccessoire + ", Stock : " + stock_magasin);
            }

            connection.Close();
        }

        static void SupprimerClient(MySqlConnection connection)
        {
            connection.Close();
            connection.Open();
            int idClient;
            Console.WriteLine("Entrez l'identifiant du client que vous souhaitez supprimer.");
            Console.ForegroundColor = ConsoleColor.Blue;
            idClient = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();

            //pas optimale mais permet de désactiver la contraine de clé étrangère et child row lors de la supression de la clé primaire idClient
            MySqlCommand desactiverCommand = connection.CreateCommand();
            desactiverCommand.CommandText = "SET foreign_key_checks = 0;";
            desactiverCommand.ExecuteNonQuery();

            MySqlCommand command = connection.CreateCommand();

            command.CommandText =
                                   "DELETE FROM Client " +
                                   "WHERE idClient = @idClient; ";
            command.Parameters.AddWithValue("@idClient", idClient);

            //vérifie si l'identifiant donné par l'utilisateur existe bien dans la bdd, compte sa présence : si =0 -> n'existe pas 
            int existanceC = command.ExecuteNonQuery();

            if (existanceC == 0)
            {
                Console.WriteLine("L'identifiant n'existe pas dans votre base de données");
                Console.WriteLine();
                Console.WriteLine("Souhaitez-vous réessayer? Répondez par oui ou par non !");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Blue;
                string reponse = Console.ReadLine().ToLower();
                Console.ResetColor();
                if (reponse == "oui")
                {
                    SupprimerClient(connection);

                }
            }
            else
            {
                Console.WriteLine("Le client qui a pour identifiant " + idClient + " a été supprimé de votre base de données");
            }
            connection.Close();
        }

        static void AlerteStock(MySqlConnection connection)
        {
            connection.Close();
            connection.Open();

            Console.WriteLine("Entrez l'id du magasin dont vous souhaitez connaître les alertes de stock: ");
            Console.WriteLine("Saisissez : 111 pour 'Influence 1',222 pour 'Influence 2 ',333 pour 'Influence 3' ");
            Console.ForegroundColor = ConsoleColor.Blue;
            int idBoutique = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idDispo,stock_magasin,idFleurs " +
                                  "FROM DispoMagasin " +
                                  "WHERE idAccessoire = 'Z' AND idBoutique=@idBoutique ";
            command.Parameters.AddWithValue("@idBoutique", idBoutique);

            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("Stock pour les fleurs :");
            while (reader.Read())
            {
                int idDispo = reader.GetInt32(0);
                int stock_magasin = reader.GetInt32(1);
                string idFleurs = reader.GetString(2);


                string alerte = "OK";
                if (stock_magasin < 10)
                {
                    alerte = "MANQUE DE STOCK";
                }
                Console.WriteLine("ID DIspo : " + idDispo + ", Produit: " + idFleurs + ", Stock: " + stock_magasin + ", Alerte de stock: " + alerte);
            }

            reader.Close();

            command.CommandText = "SELECT idDispo, idAccessoire, stock_magasin " +
                                  "FROM dispomagasin " +
                                  "WHERE idFleurs ='Z' AND idBoutique=@idBoutique ";
            reader = command.ExecuteReader();

            Console.WriteLine("Stock pour les accessoires :");
            while (reader.Read())
            {
                int idDispo = reader.GetInt32(0);
                string idAccessoire = reader.GetString(1);
                int stock_magasin = reader.GetInt32(2);

                string alerte = "OK";
                if (stock_magasin < 10)
                {
                    alerte = "MANQUE DE STOCK";
                }
                Console.WriteLine("ID DIspo : " + idDispo + ", Produit: " + idAccessoire + ", Stock: " + stock_magasin + ", Alerte de stock: " + alerte);
            }
            connection.Close();
        }

        static void VoirStatut(MySqlConnection connection)
        {
            connection.Close();
            connection.Open();

            Console.WriteLine("Entrez l'id du magasin dont vous souhaitez connaître les alertes de stock: ");
            Console.WriteLine("Saisissez : 111 pour 'Influence 1',222 pour 'Influence 2 ',333 pour 'Influence 3' ");
            Console.ForegroundColor = ConsoleColor.Blue;
            int idBoutique = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();

            Console.WriteLine("Entrez l'état des commandes que vous souhaitez voir : ");
            Console.WriteLine("Saisissez : 'CL' pour commande livrée, 'CAL' pour commande à livrer , 'CC' pour commande complète, 'VINV' pour commande standard ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string etat_commande = Convert.ToString(Console.ReadLine()).ToUpper();
            Console.ResetColor();
            Console.Clear();

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT sc.idCommande,sc.etat_commande,sc.num_bc " +
                                  "FROM StatutCommande sc " +
                                  "INNER JOIN BondeCommande bc ON sc.num_bc = bc.num_bc " +
                                  "WHERE sc.etat_commande = @etat_commande AND bc.idBoutique=@idBoutique; ";

            command.Parameters.AddWithValue("@idBoutique", idBoutique);
            command.Parameters.AddWithValue("@etat_commande", etat_commande);
            MySqlDataReader reader = command.ExecuteReader();

            int compteur = 0;
            while (reader.Read())
            {
                int idCommande = reader.GetInt32(0);
                etat_commande = reader.GetString(1);
                int num_bc = reader.GetInt32(2);
                Console.WriteLine("ID commmande : " + idCommande + ", ID bon de commande: " + num_bc + ", état de la commande : " + etat_commande);
                compteur += 1;
            }

            //passe dans la boucle s'il n'y pas de commande dans l'état souhaité
            if (compteur == 0)
            {
                Console.WriteLine("Il n'y a actuellement pas de commande sous cet état.");
            }
            connection.Close();

        }

        //Catalogue Client

        static void AfficheAcc(MySqlConnection connection)
        {
            //connection.Open();

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idAccessoire, nom_accessoire " +
                                  "FROM Accessoire WHERE idAccessoire IN (SELECT idAccessoire FROM Produit WHERE typeBouquet = 'AccessoireUnitaire'); ";


            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("Accessoires disponibles dans cette boutique :");
            while (reader.Read())
            {
                string idAccessoire = reader.GetString(0);
                string nomA = reader.GetString(1);
                Console.WriteLine(idAccessoire + " qui est un accessoire de type : " + nomA);
            }

            connection.Close();


        }

        static void AfficheEtatCommande(MySqlConnection connection)
        {
            //connection.Open();

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idCommande, etat_commande, num_bc " +
                                  "FROM StatutCommande WHERE NOT etat_commande = 'CL'; ";


            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("Commandes dont le statut reste à modifier (toutes les commandes n'ayant pas le staut CL :");
            while (reader.Read())
            {
                string idCommande = reader.GetString(0);
                string etatCommande = reader.GetString(1);
                string num_bc = reader.GetString(2);
                Console.WriteLine("numéro de commande : " + idCommande + " est une commande dont le statut est : " + etatCommande + " et associée au Bon de Commande : " + num_bc);
            }

            connection.Close();


        }

        static void AfficheClient(MySqlConnection connection)
        {
            //connection.Open();

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idClient, nom, prenom " +
                                  "FROM Client; ";


            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("Voici tous vos clients :");
            Console.WriteLine("\n");
            while (reader.Read())
            {
                int idClient = reader.GetInt32(0);
                string nom = reader.GetString(1);
                string prenom = reader.GetString(2);
                Console.WriteLine("Numéro de client : " + idClient + " ; s'appelle : " + nom + " " + prenom);
            }
            Console.WriteLine("\n");
            connection.Close();


        }

        static void AfficheFleurs(MySqlConnection connection)
        {
            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idFleurs, nom_fleurs " +
                                  "FROM Fleurs WHERE idFleurs IN (SELECT idFleurs FROM Produit WHERE typeBouquet = 'FleurUnitaire'); ";

            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("Fleurs disponibles dans cette boutique :");
            while (reader.Read())
            {
                string idFleurs = reader.GetString(0);
                string nomF = reader.GetString(1);
                Console.WriteLine(idFleurs + " qui est une fleur de type : " + nomF);

            }

            connection.Close();

        }

        static void AfficheCatalogue(MySqlConnection connection)
        {
            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idFleurs FROM Fleurs " +
                                  "UNION " +
                                  "SELECT idAccessoire FROM Accessoire";

            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("Tous les identifiants des fleurs et accessoires commandées par les clients : ");
            while (reader.Read())
            {
                string idFA = reader.GetString(0);
                Console.WriteLine(idFA);
            }
            Console.WriteLine("Il s'agit là de toutes les combinaisons créées par les clients.");

            connection.Close();
        }

        static void AfficheProduit(MySqlConnection connection)
        {

            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT idProduit, typeBouquet, idFleurs, prixProduit " +
                                  "FROM Produit " +
                                  "WHERE (typeBouquet = 'Standard' OR typeBouquet = 'FleurUnitaire') AND idAccessoire = 'Z' " +
                                  "ORDER BY prixProduit; ";


            MySqlDataReader reader = command.ExecuteReader();

            Console.WriteLine("Le Catalogue actuel par prix croissant:");
            while (reader.Read())
            {
                int idProduit = reader.GetInt32(0);
                string typeBouquet = reader.GetString(1);
                string idFleurs = reader.GetString(2);
                int prixProduit = reader.GetInt32(3);
                Console.WriteLine("ID produit : " + idProduit + ", type bouquet : " + typeBouquet + ", idFleurs : " + idFleurs + ", prix : " + prixProduit + " euros");
            }

            reader.Close();

            command.CommandText = "SELECT idProduit, typeBouquet, idAccessoire, prixProduit " +
                                "FROM Produit " +
                                "WHERE idFleurs = 'Z' " +
                                "ORDER BY prixProduit; ";

            reader = command.ExecuteReader();

            while (reader.Read())
            {
                int idProduit = reader.GetInt32(0);
                string typeBouquet = reader.GetString(1);
                string idAccessoire = reader.GetString(2);
                int prixProduit = reader.GetInt32(3);
                Console.WriteLine("ID produit : " + idProduit + ", type bouquet : " + typeBouquet + ", idAccesoire : " + idAccessoire + ", prix : " + prixProduit + " euros");
            }
            reader.Close();
            connection.Close();
        }

        //Réduction

        static int AfficherReduc(MySqlConnection connection, string email, string mdp)
        {
            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText =
                                   "SELECT idClient, prenom, nom, statut " +
                                   "FROM Client " +
                                   "WHERE email = @Email AND mdp = @Mdp; ";
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Mdp", mdp);
            command.ExecuteNonQuery();

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            int idClient;
            string prenom;
            string nom;
            string statut = "";

            int reduction = 0;
            while (reader.Read())
            {
                idClient = reader.GetInt32(0);
                prenom = reader.GetString(1);
                nom = reader.GetString(2);
                statut = reader.GetString(3);

                if (statut == "Bronze")
                {
                    reduction = 5;
                    Console.WriteLine("Vous avez le statut : ");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(statut); 
                    Console.ResetColor();
                    Console.Write(" et comme % de réduction : "); 
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(reduction);
                    Console.ResetColor();
                    Console.WriteLine(" % de réduction sur votre prochaine commande.");
                    Console.WriteLine("Nous sommes heureux de vous compter parmi nos clients les plus fidèles");
                }
                else if (statut == "Or")
                {
                    reduction = 15;
                    Console.WriteLine("Vous avez le statut : ");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write(statut);
                    Console.ResetColor();
                    Console.Write(" et comme % de réduction : ");
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write(reduction);
                    Console.ResetColor();
                    Console.WriteLine(" % de réduction sur votre prochaine commande.");
                    Console.WriteLine("Nous sommes heureux de vous compter parmi nos clients les plus fidèles");
                }
                else
                {
                    reduction = 0;
                    Console.WriteLine("Vous n'avez pas de staut 'or' ou 'bronze' et donc pas de rduction sur votre prochaine commande.");
                }



            }
            connection.Close();
            return reduction;

        } //retourne le pourcentage de réduction

        static string AfficherStatut(MySqlConnection connection, string email, string mdp) //Lié à la réduction
        {
            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText =
                                   "SELECT idClient, prenom, nom, statut " +
                                   "FROM Client " +
                                   "WHERE email = @Email AND mdp = @Mdp; ";
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Mdp", mdp);
            command.ExecuteNonQuery();

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            int idClient;
            string prenom;
            string nom;
            string statut = "";

            int compteur = 0;
            while (reader.Read())
            {
                idClient = reader.GetInt32(0);
                prenom = reader.GetString(1);
                nom = reader.GetString(2);
                string statutNull = reader.GetString(3);


                if (string.IsNullOrEmpty(statutNull))
                {
                    statut = "pas de statut";
                }
                else
                {
                    statut = statutNull;
                }

                Console.WriteLine("Vous avez le statut : " + statut);
                compteur += 1;
            }
            if (compteur == 0)
            {
                return "pas de statut";
            }
            else
            {
                return statut;
            }
            connection.Close();

        }

        static decimal AfficherReducUniquement(MySqlConnection connection, string email, string mdp)
        {
            connection.Close();
            connection.Open();
            MySqlCommand command = connection.CreateCommand();
            command.CommandText =
                                   "SELECT idClient, prenom, nom, statut " +
                                   "FROM Client " +
                                   "WHERE email = @Email AND mdp = @Mdp; ";
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Mdp", mdp);
            command.ExecuteNonQuery();

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            int idClient;
            string prenom;
            string nom;
            string statut = "";

            decimal reduction = 0.00m;
            while (reader.Read())
            {
                idClient = reader.GetInt32(0);
                prenom = reader.GetString(1);
                nom = reader.GetString(2);
                statut = reader.GetString(3);

                if (statut == "Bronze")
                {
                    reduction = 5.00m;
                }
                else if (statut == "Or")
                {
                    reduction = 15.00m;
                }
                else
                {
                    reduction = 0.00m;
                }
            }
            connection.Close();
            return reduction;

        } //Pour calculer le prix des produits

        //MAJ CLIENT

        public static void MAJNomClient(MySqlConnection connection, int idClient)
        {
            Console.WriteLine("Quel nom voulez-vous ? ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string nom = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            connection.Close();
            connection.Open();

                MySqlCommand command = new MySqlCommand("UPDATE Client SET nom = @nom WHERE idClient=@id ", connection);
                command.Parameters.AddWithValue("@nom", nom);
                command.Parameters.AddWithValue("@id", idClient);
                command.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine("Votre nom est maintenant : " + nom);
        }
        public static void MAJPrenomClient(MySqlConnection connection, int idClient)
        {
            Console.WriteLine("Quel prénom voulez-vous ? ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string prénom = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            connection.Close();
            connection.Open();

            MySqlCommand command = new MySqlCommand("UPDATE Client SET prenom = @prenom WHERE idClient=@id ", connection);
            command.Parameters.AddWithValue("@prenom", prénom);
            command.Parameters.AddWithValue("@id", idClient);
            command.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine("Votre prénom est maintenant : " + prénom);
        }
        public static void MAJNumTelClient(MySqlConnection connection, int idClient)
        {
            Console.WriteLine("Quel numéro de téléphone voulez-vous ? (sans espace)");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Blue;
            int num = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            Console.ResetColor();
            connection.Close();
            connection.Open();

            MySqlCommand command = new MySqlCommand("UPDATE Client SET num_tel = @num WHERE idClient=@id ", connection);
            command.Parameters.AddWithValue("@num", num);
            command.Parameters.AddWithValue("@id", idClient);
            command.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine("Votre numéro de téléphone est maintenant : " + num);
        }
        public static void MAJAdresseClient(MySqlConnection connection, int idClient)
        {
            Console.WriteLine("Quelle adresse voulez-vous ? ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string adresse = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            connection.Close();
            connection.Open();

            MySqlCommand command = new MySqlCommand("UPDATE Client SET adresse = @adresse WHERE idClient=@id ", connection);
            command.Parameters.AddWithValue("@adresse", adresse);
            command.Parameters.AddWithValue("@id", idClient);
            command.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine("Votre adresse est maintenant : " + adresse);
        }
        public static void MAJCBClient(MySqlConnection connection, int idClient)
        {
            Console.WriteLine("Quel numéro CB voulez-vous ? ");
            Console.ForegroundColor = ConsoleColor.Blue;
            int cb = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            connection.Close();
            connection.Open();

            MySqlCommand command = new MySqlCommand("UPDATE Client SET num_cb = @cb WHERE idClient=@id ", connection);
            command.Parameters.AddWithValue("@cb", cb);
            command.Parameters.AddWithValue("@id", idClient);
            command.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine("Votre numéro CB est maintenant : " + cb);
        }

        //MAJ FLEURISTE

        public static void MAJStock(MySqlConnection connection)
        {
            Console.WriteLine("MISE A JOUR DES STOCKS");
            Console.WriteLine("\n");
            Console.WriteLine("Dans quelle boutique souhaitez-vous mettre à jour les stocks ?");
            Console.WriteLine("Influence 1, Influence 2, ou Influence 3 ?");
            Console.WriteLine("Taper 1, 2 ou 3");
            Console.ForegroundColor = ConsoleColor.Blue;
            int choix = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            int idBoutique;
            switch (choix)
            {
                case 1:
                    idBoutique = 111;
                    break;
                case 2:
                    idBoutique = 222;
                    break;
                case 3:
                    idBoutique = 333;
                    break;
                default:
                    idBoutique = 111;
                    break;
            }
            Console.WriteLine("\n");
            Console.WriteLine("Quel est le type du produit dont vous souhaitez mettre à jour le stock ?");
            Console.WriteLine("Accessoire ou Fleur ? Taper le mot : accessoire ou fleur :");
            Console.ForegroundColor = ConsoleColor.Blue;
            string type = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            if(type == "fleur")
            {
                AfficheFleurs(connection);
                Console.WriteLine("Veuillez saisir l'identifiant de la fleur dont il faut changer le stock :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string idFleurs = Convert.ToString(Console.ReadLine());
                Console.ResetColor();
                Console.WriteLine("Quelle nouvelle valeur souhaitez-vous entrer pour le stock de cette fleur ?");
                Console.ForegroundColor = ConsoleColor.Blue;
                int stock = Convert.ToInt32(Console.ReadLine());
                Console.ResetColor();
                connection.Close();
                connection.Open();

                MySqlCommand command = new MySqlCommand("UPDATE DispoMagasin SET stock_magasin = @stock WHERE idFleurs=@id AND idBoutique = @idBoutique ", connection);
                command.Parameters.AddWithValue("@stock", stock);
                command.Parameters.AddWithValue("@id", idFleurs);
                command.Parameters.AddWithValue("@idBoutique", idBoutique);
                command.ExecuteNonQuery();
                connection.Close();
                Console.WriteLine("Le stock est maintenant à : " + stock);
            }
            else
            {
                AfficheAcc(connection);
                Console.WriteLine("Veuillez saisir l'identifiant de l'accessoire dont il faut changer le stock :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string idAccessoire = Convert.ToString(Console.ReadLine());
                Console.ResetColor();
                Console.WriteLine("Quelle nouvelle valeur souhaitez-vous entrer pour le stock de cet accessoire ?");
                Console.ForegroundColor = ConsoleColor.Blue;
                int stock = Convert.ToInt32(Console.ReadLine());
                Console.ResetColor();
                connection.Close();
                connection.Open();

                MySqlCommand command = new MySqlCommand("UPDATE DispoMagasin SET stock_magasin = @stock WHERE idAccessoire=@id AND idBoutique = @idBoutique ", connection);
                command.Parameters.AddWithValue("@stock", stock);
                command.Parameters.AddWithValue("@id", idAccessoire);
                command.Parameters.AddWithValue("@idBoutique", idBoutique);
                command.ExecuteNonQuery();
                connection.Close();
                Console.WriteLine("Le stock est maintenant à : " + stock);
            }
            Console.WriteLine("Le stock a bien été mis à jour.");

        }
        public static void MAJEtat(MySqlConnection connection)
        {
            Console.WriteLine("MISE A JOUR DE L'ÉTAT DES COMMANDES");
            Console.WriteLine("\n");
            AfficheEtatCommande(connection);
            Console.WriteLine("Veuillez saisir le numéro de commande de la commande dont il faut changer l'état :");
            Console.ForegroundColor = ConsoleColor.Blue;
            int idCommande = Convert.ToInt32(Console.ReadLine());
            Console.ResetColor();
            Console.WriteLine("Quel état souhaitez-vous donner à ce numéro de commande : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string etat = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            connection.Close();
            connection.Open();

            MySqlCommand command = new MySqlCommand("UPDATE StatutCommande SET etat_commande = @etat WHERE idCommande=@id ", connection);
                command.Parameters.AddWithValue("@etat", etat);
                command.Parameters.AddWithValue("@id", idCommande);
                command.ExecuteNonQuery();
                connection.Close();
                Console.WriteLine("L'état est maintenant à : " + etat);

            Console.WriteLine("L'état de la commande a bien été mis à jour.");

        } //Le fleuriste change manuellement le statut des commandes, en fonction de ce qu'il observe dans la vraie vie (commande livrée ou non...)
        static void CommandesProduitParticulierNomClient(MySqlConnection connection)
        {
            connection.Close();
            connection.Open();

            Console.WriteLine("Entrez la description du produit : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string descriptionProduit = Console.ReadLine();
            Console.ResetColor();
            Console.WriteLine("\n");

            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT C1.nom, C2.nom " +
                                  "FROM Client C1, BondeCommande B1, BondeCommande B2, Client C2 " +
                                  "WHERE B1.description_produit = @descriptionProduit " +
                                  "AND B1.idClient = C1.idClient " +
                                  "AND B1.description_produit = B2.description_produit " +
                                  "AND B2.idClient = C2.idClient " +
                                  "AND C1.nom < C2.nom";
            command.Parameters.AddWithValue("@descriptionProduit", descriptionProduit);

            MySqlDataReader reader;
            reader = command.ExecuteReader();

            while (reader.Read())
            {
                string nomClient1 = reader.GetString(0);
                string nomClient2 = reader.GetString(1);
                Console.WriteLine("Les clients " + nomClient1 + " et " + nomClient2 + " ont commandé des produits avec la description : " + descriptionProduit);
                Console.WriteLine("\n");
            }

            connection.Close();
        }


        static void Main(MySqlConnection connection)
        {

            Console.ForegroundColor = ConsoleColor.Red;
            //Console.WriteLine("Bonjour! Bienvenue chez Emilie & Mehdi ");
            string message = "Bonjour! Bienvenue chez Emilie & Mehdi";
            int leftPadding = (Console.WindowWidth - message.Length) / 2;
            Console.WriteLine(message.PadLeft(leftPadding + message.Length));
            Thread.Sleep(2000);
            Console.ResetColor();
            Console.WriteLine("\n");
            Console.WriteLine("Pour démarrer, merci de vous connecter :");
            Console.WriteLine("\n");
            Console.WriteLine("Email : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string email = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            Console.WriteLine("\n");
            Console.WriteLine("Mot de passe : ");
            Console.ForegroundColor = ConsoleColor.Blue;
            string mdp = Convert.ToString(Console.ReadLine());
            Console.ResetColor();
            Console.WriteLine("\n");
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Client WHERE email = @Email AND mdp = @Mdp";
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Mdp", mdp);

            int count = Convert.ToInt32(command.ExecuteScalar());

            if (count > 0) //interface client
            {

                Console.WriteLine("\n");
                Console.WriteLine("Connexion réussie !");
                Console.WriteLine("\n");
                Thread.Sleep(1000);
                Console.WriteLine("\n");
                Console.Clear();
                Console.WriteLine("\n");
                Affichage(connection, email, mdp);
                Console.WriteLine("\n");
                Thread.Sleep(2000);
                Console.WriteLine("\n");
                AfficherReduc(connection, email, mdp);
                Console.WriteLine("\n");
                Thread.Sleep(2000);
                Console.WriteLine("\n");
                InfoCommande(connection, email);
                Thread.Sleep(2000);
                Console.WriteLine("\n");
                Console.WriteLine("Voici le catalogue proposé par la boutique : "); 
                Console.WriteLine("\n");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("CATALOGUE");
                Console.ResetColor();
                Console.WriteLine("\n");
                AfficheProduit(connection);
                Thread.Sleep(2000);
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous passer une nouvelle commande ? OUI ou NON : ");
                Console.ForegroundColor = ConsoleColor.Blue;
                string reponse = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (reponse == "OUI") //Le client passe effectivement une nouvelle commande
                {
                    Console.Clear();
                    Console.WriteLine("Vous avez plusieurs choix pour votre commande :");
                    Console.WriteLine("\n");
                    Console.WriteLine("Saisissez le nombre associé au type de commande que vous souhaitez passer :");
                    Console.WriteLine("\n");
                    Console.WriteLine("1 - Commande d'une composition florale de notre catalogue" + "\n" + "2 - Commande personnalisée, composée de fleurs et d'accessoires choisis par vos soins" + "\n" + "3 - Commande personnalisée, basée sur une idée vague et un prix à ne pas dépasser :");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    int choix4 = Convert.ToInt32(Console.ReadLine());
                    Console.ResetColor();
                    switch (choix4)
                    {
                        case 1:
                            Console.Clear();
                            CreerNouveauStatutNewCommandeCompo(connection, email, mdp);
                            break;
                        case 2:
                            Console.Clear();
                            CreerNouveauStatutNewCommandePerso(connection, email, mdp);
                            break;
                        case 3:
                            Console.Clear();
                            CreerNouveauStatutNewCommandePerso2(connection, email, mdp);
                            break;
                        default:
                            break;
                    }
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous mettre à jour votre profil ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string reponse1 = Convert.ToString(Console.ReadLine()).ToUpper();
                int idClient = RetourneridClient(connection, email, mdp);
                Console.ResetColor();
                if (reponse1 == "OUI")
                {
                    Console.Clear();
                    Console.WriteLine("Que souhaitez-vous mettre à jour ?");

                    Console.WriteLine("\n");
                    Console.WriteLine("Vous pouvez mettre à jour : nom (1), prenom (2), num_tel (3), adresse (4) ou num_cb (5) : Veuillez saisir le nombre correspondant à ce que vous souhaitez modifier :");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    int choix = Convert.ToInt32(Console.ReadLine());
                    Console.ResetColor();
                    switch (choix)
                    {
                        case 1:
                            MAJNomClient(connection, idClient);
                            break;
                        case 2:
                            MAJPrenomClient(connection, idClient);
                            break;
                        case 3:
                            MAJNumTelClient(connection, idClient);
                            break;
                        case 4:
                            MAJAdresseClient(connection, idClient);
                            break;
                        case 5:
                            MAJCBClient(connection, idClient);
                            break;
                        default:
                            break;
                    }

                }
            }
            else if (email == "fleuriste@influence.fr" && mdp == "LemeilleurFleuriste")
            {
                Console.Clear();
                Console.WriteLine("Bonjour, bienvenue Fleuriste !");
                Console.WriteLine("\n");
                AfficheClient(connection);
                Console.WriteLine("\n");
                Console.WriteLine("Quelles statistiques voulez-vous consulter ?");
                Console.WriteLine("\n");
                Console.WriteLine("1 - Le prix moyen dépensé par les clients" + "\n" + "2 - Le bouquet le plus vendu" + "\n" + "3 - Le produit le moins vendu" + "\n" + "4 - Le meilleur client" + "\n" + "5 - La meilleure boutique" + "\n");
                Console.ForegroundColor = ConsoleColor.Blue;
                int choix = Convert.ToInt32(Console.ReadLine());
                Console.ResetColor();
                switch (choix)
                {
                    case 1:
                        PrixMoyen(connection);
                        break;
                    case 2:
                        BouquetPlusVendu(connection);
                        break;
                    case 3:
                        ProduitMoinsVendu(connection);
                        break;
                    case 4:
                        LeMeilleurClient(connection);
                        break;
                    case 5:
                        LaMeilleureBoutique(connection);
                        break;
                    default:
                        break;
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous accéder au stock par boutique ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep11 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep11 == "OUI")
                {
                    Console.Clear();
                    StockBoutique(connection);
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous supprimer un client ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep22 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep22 == "OUI")
                {
                    Console.Clear();
                    SupprimerClient(connection);
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous accéder à l'alerte stock ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep33 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep33 == "OUI")
                {
                    Console.Clear();
                    AlerteStock(connection);
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous accéder aux commandes similaires par clients ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep44 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep44 == "OUI")
                {
                    Console.Clear();
                    CommandeSimilaire(connection);
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous accéder aux statuts commandes ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep55 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep55 == "OUI")
                {
                    Console.Clear();
                    VoirStatut(connection);
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous accéder à tous les identifiants des produits commandées par les clients (identifants et prix) ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep999 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep999 == "OUI")
                {
                    Console.Clear();
                    AfficheCatalogue(connection);
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous rechercher les clients ayant commandé un produit particulier (composition florale) ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep9999 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep9999 == "OUI")
                {
                    Console.Clear();
                    CommandesProduitParticulierNomClient(connection);
                }
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous mettre à jour le stock d'un produit ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep == "OUI")
                {
                    Console.Clear();
                    MAJStock(connection);
                }
                Console.ResetColor();
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous mettre à jour l'état d'une commande ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep1 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.ResetColor();
                if (rep1 == "OUI")
                {
                    Console.Clear();
                    MAJEtat(connection);
                }
                Console.ResetColor();
                Console.WriteLine("\n");
                Console.WriteLine("Souhaitez-vous consulter les ventes sur certaines dates précises ? OUI ou NON :");
                Console.ForegroundColor = ConsoleColor.Blue;
                string rep2 = Convert.ToString(Console.ReadLine()).ToUpper();
                Console.ResetColor();
                if (rep2 == "OUI")
                {
                    Console.Clear();
                    CommandesEntreCertainesDates(connection);
                }
                Console.ResetColor();

            } //interface fleuriste
            else
            {
                Console.Clear();
                Console.WriteLine("Email ou mot de passe incorrect.");
                Console.WriteLine("\n");
                Console.WriteLine("Si vous souhaitez créer un compte, tapez 1, créez votre compte et relancez le programme :");
                Console.ForegroundColor = ConsoleColor.Blue;
                int choix = Convert.ToInt32(Console.ReadLine());
                Console.ResetColor();
                if (choix == 1)
                {
                    Console.WriteLine("\n");
                    CreerNouveauClient(connection);
                }
                Console.WriteLine("Votre profil a bien été créé. merci de vous reconnecter.");
                Console.Clear();
            }
            Console.ReadKey();

        }
    }
}



