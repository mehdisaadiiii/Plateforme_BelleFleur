# Plateforme BelleFleur

Application console de gestion pour la fleuristerie **BelleFleur** (projet CHEVREAU – SAADI). Elle permet aux clients de passer des commandes (compositions florales, bouquets personnalisés) et aux gérants de gérer le catalogue, les stocks et les commandes.

## Fonctionnalités

### Côté client
- **Connexion** avec email et mot de passe
- **Catalogue** : fleurs unitaires, accessoires, compositions florales
- **Réductions** (niveaux bronze / or) appliquées au panier
- **Commandes** :
  - Composition florale du catalogue
  - Commande personnalisée (fleurs + accessoires au choix)
  - Commande sur idée vague avec budget maximum
- **Suivi des commandes** et mise à jour du profil (nom, prénom, téléphone, adresse, CB)

### Côté fleuriste (administration)
- **Statistiques** : prix moyen par client, bouquet le plus vendu, produit le moins vendu, meilleur client, meilleure boutique
- **Stock** : consultation par boutique, alertes stock, mise à jour des stocks
- **Commandes** : statuts, mise à jour de l’état, ventes sur une période
- **Clients** : liste, suppression, recherche (ex. clients ayant commandé un produit donné)
- **Commandes similaires** entre clients

## Prérequis

- **.NET Framework 4.7.2**
- **MySQL** (serveur local ou distant)
- Base de données **BelleFleur** créée et peuplée (tables : `Client`, `Fleurs`, `Accessoire`, `Produit`, `BondeCommande`, `DispoMagasin`, `Boutique`, etc.)

## Configuration

La chaîne de connexion MySQL est définie dans `Program.cs` :

```csharp
string connectionString = "SERVER=localhost;PORT=3306;DATABASE=BelleFleur;UID=root;PASSWORD=Azerty123;";
```

À adapter selon votre serveur, base, utilisateur et mot de passe.

## Dépendances (NuGet)

- MySql.Data
- Portable.BouncyCastle
- Google.Protobuf
- K4os.Compression.LZ4 / K4os.Compression.LZ4.Streams / K4os.Hash.xxHash
- System.Memory, System.Buffers, System.Numerics.Vectors, System.Runtime.CompilerServices.Unsafe
- System.Console, System.Drawing.Common

Les paquets sont listés dans `packages.config` et restaurés via NuGet (Visual Studio ou `nuget restore`).

## Compilation et exécution

1. Ouvrir la solution / le projet dans **Visual Studio** (ou MSBuild).
2. Restaurer les paquets NuGet.
3. Compiler le projet (`Projet_BelleFleur_SAADI.csproj`).
4. Lancer l’exécutable généré dans `bin\Debug` (ou `bin\Release`).

L’application démarre en console : connexion client ou création de compte, puis accès au catalogue et aux commandes. Le compte fleuriste (accès administration) utilise l’email `fleuriste@influence.fr` et le mot de passe défini dans le code.

## Structure du projet

- `Program.cs` : point d’entrée et logique métier (connexion, catalogue, commandes, stats, stock, etc.)
- `Projet_BelleFleur_SAADI.csproj` : fichier projet C#
- `packages.config` : dépendances NuGet
- `Properties/AssemblyInfo.cs` : informations d’assembly

## Auteurs

Projet BelleFleur – CHEVREAU & SAADI.
