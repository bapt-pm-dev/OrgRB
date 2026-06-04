# OrgRB

Application WinForms minimaliste pour trier transactions bancaires depuis des PDF exportés et générer des CSV par titulaire.

Prérequis : .NET 10 SDK installé.

Dépendances NuGet à ajouter avant compilation :

```bash
dotnet add package UglyToad.PdfPig
```

Commande utile pour tester le demo (depuis la racine du projet) :

```bash
dotnet build
dotnet run --project .\OrgRB.csproj
```

Pour tester le runner demo (ligne de commande) :

```bash
# Compiler puis exécuter DemoRunner (exécutable simple non intégré à l'UI)
dotnet build
```


Utilisation :
- Lancer l'application.
- Glisser/déposer les PDFs ou parcourir un dossier.
- Charger un fichier CSV de mots-clés (format : `Type;motcle1|motcle2|...`, séparateur `;` et `|` pour plusieurs mots).
- Cliquer `Traiter` et choisir dossier de sortie. Des fichiers `Personne1.csv`, `Personne2.csv`, `Commun.csv` (ou autres propriétaires détectés) seront générés.

Format CSV de sortie : `Type;Dépense;Revenu` (séparateur `;`, valeurs numériques en format `fr-FR`).

Exemple de mots-clés fourni : `demo/mots_cles_exemple.csv`.
