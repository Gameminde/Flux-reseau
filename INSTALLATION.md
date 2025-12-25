# Network Flow Manager - Installation Guide

## Prérequis : Installation de .NET SDK

### Étape 1 : Télécharger .NET SDK

**Option A : Installation Recommandée (.NET 8.0)**
1. Visitez : https://dotnet.microsoft.com/download/dotnet/8.0
2. Téléchargez : "SDK x64" pour Windows
3. Exécutez le fichier d'installation
4. Redémarrez votre terminal après installation

**Option B : Via winget (si disponible)**
```powershell
winget install Microsoft.DotNet.SDK.8
```

### Étape 2 : Vérifier l'installation
```powershell
dotnet --version
# Devrait afficher : 8.0.x
```

## Création du Projet

### Étape 1 : Créer le projet WPF
```powershell
cd "C:\Users\youcef cheriet\Desktop\flux"
dotnet new wpf -n NetFlowManager
cd NetFlowManager
```

### Étape 2 : Ajouter les packages NuGet nécessaires
```powershell
# Pour la gestion du firewall Windows
dotnet add package System.Management

# Pour la base de données SQLite
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design

# Pour les icônes modernes
dotnet add package MahApps.Metro.IconPacks.Material
```

### Étape 3 : Construire le projet
```powershell
dotnet build
```

### Étape 4 : Exécuter en mode administrateur
```powershell
# IMPORTANT: Exécuter PowerShell en tant qu'Administrateur
dotnet run
```

## Structure du Projet

```
NetFlowManager/
├── NetFlowManager.csproj       # Configuration du projet
├── App.xaml                    # Application WPF
├── App.xaml.cs                 # Code-behind de l'application
├── MainWindow.xaml             # Interface principale
├── MainWindow.xaml.cs          # Logique de l'interface
│
├── Models/                     # Modèles de données
│   ├── ApplicationRule.cs      # Règle d'application
│   ├── NetworkProfile.cs       # Profil de filtrage
│   └── ProcessInfo.cs          # Information de processus
│
├── Services/                   # Services métier
│   ├── ProcessMonitor.cs       # Détection des processus
│   ├── FirewallManager.cs      # Gestion du firewall
│   ├── RulesEngine.cs          # Moteur de règles
│   └── DatabaseService.cs      # Persistance des données
│
├── Views/                      # Vues supplémentaires
│   ├── SettingsView.xaml       # Paramètres
│   └── StatsView.xaml          # Statistiques
│
└── Database/
    └── AppContext.cs           # Contexte Entity Framework
```

## Prochaines Étapes

Après l'installation de .NET SDK, les fichiers du projet seront générés automatiquement.

## Dépannage

### Erreur : "dotnet n'est pas reconnu"
- Assurez-vous d'avoir installé le .NET SDK (pas seulement le Runtime)
- Redémarrez votre terminal
- Vérifiez que .NET est dans le PATH : `echo $env:PATH`

### Erreur : "Accès refusé" lors de la création de règles firewall
- Exécutez l'application en tant qu'Administrateur
- Cliquez droit sur PowerShell → "Exécuter en tant qu'administrateur"
