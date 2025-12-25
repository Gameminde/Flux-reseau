# Network Flow Manager - Guide d'Utilisation

## 🚀 Démarrage Rapide

### Prérequis
1. **Installer .NET SDK 8.0** : https://dotnet.microsoft.com/download/dotnet/8.0
2. **Privilèges Administrateur** : L'application doit être exécutée en tant qu'administrateur

### Installation

```powershell
# 1. Naviguer vers le dossier du projet
cd "C:\Users\youcef cheriet\Desktop\flux\NetFlowManager"

# 2. Restaurer les packages
dotnet restore

# 3. Compiler le projet
dotnet build

# 4. Exécuter (en tant qu'administrateur)
dotnet run
```

## 📋 Fonctionnalités

### 1. **Modes de Filtrage**

#### Mode Normal
- Toutes les applications ont accès à Internet
- Aucune restriction appliquée

#### Mode Focus (Whitelist) 
- **Bloquer tout sauf les applications autorisées**
- Parfait pour limiter l'accès à Google Chrome uniquement
- Idéal pour se concentrer sur le travail

#### Mode Gaming
- Bloquer les mises à jour et applications secondaires
- Autoriser les jeux et plateformes de gaming

### 2. **Gestion des Applications**

#### Autoriser une Application
1. Trouvez l'application dans la liste
2. Cliquez sur le bouton **"✓ Autoriser"**
3. L'application aura accès à Internet

#### Bloquer une Application
1. Trouvez l'application dans la liste
2. Cliquez sur le bouton **"✗ Bloquer"**
3. L'accès Internet sera coupé pour cette application

### 3. **Exemple : Autoriser uniquement Google Chrome**

```
1. Sélectionner "Mode Focus (Whitelist)" dans le menu déroulant
2. Trouver "chrome" dans la liste des applications
3. Cliquer sur "✓ Autoriser" pour Chrome
4. Toutes les autres applications seront automatiquement bloquées
```

### 4. **Filtres**

Utilisez le filtre par catégorie pour trouver rapidement :
- **Navigateurs** : Chrome, Firefox, Edge, etc.
- **Gaming** : Steam, Epic Games, etc.
- **Communication** : Discord, Teams, Zoom, etc.
- **Système** : Services Windows

## 🔧 Cas d'Usage

### Cas 1 : Internet uniquement pour Google Chrome
```
Mode: Mode Focus (Whitelist)
Autoriser: Google Chrome
Résultat: Seul Chrome a accès Internet
```

### Cas 2 : Bloquer Steam pendant le travail
```
Mode: Mode Normal
Bloquer: Steam, Epic Games
Résultat: Tout fonctionne sauf les jeux
```

### Cas 3 : Gaming sans interruption
```
Mode: Mode Gaming
Bloquer: Windows Update, Steam Auto-Update
Autoriser: Jeux, Discord
Résultat: Pas de lag, pas de mise à jour
```

## ⚙️ Paramètres Avancés

### Base de Données
- **Emplacement** : `%APPDATA%\NetFlowManager\netflowmanager.db`
- **Type** : SQLite
- **Contenu** : Règles et profils sauvegardés

### Règles du Pare-feu
- **Préfixe** : `NetFlowManager_`
- **Emplacement** : Pare-feu Windows (Règles sortantes)
- **Gestion** : Via l'API Windows Firewall

## 🛠️ Dépannage

### L'application ne se lance pas
- Vérifiez que vous exécutez en tant qu'administrateur
- Assurez-vous que .NET 8.0 est installé

### Les règles ne s'appliquent pas
- Redémarrez l'application bloquée/autorisée
- Vérifiez dans le Pare-feu Windows que les règles existent
- Désactivez temporairement l'antivirus

### Processus non détecté
- Cliquez sur "Actualiser"
- Certains processus système ne peuvent pas être détectés

### Supprimer toutes les règles
- Cliquez sur "Supprimer Toutes les Règles" en bas
- Ou ouvrez le Pare-feu Windows et supprimez les règles commençant par `NetFlowManager_`

## 🔒 Sécurité

- L'application nécessite des privilèges administrateur pour gérer le pare-feu
- Toutes les règles sont appliquées via l'API officielle Windows
- Les données sont stockées localement sur votre machine
- Aucune connexion externe n'est effectuée

## 📊 Statistiques

L'interface affiche en temps réel :
- **Autorisées** : Nombre d'applications avec accès Internet
- **Bloquées** : Nombre d'applications sans accès Internet
- **Total** : Nombre total d'applications détectées

## 🆘 Support

Pour toute question ou problème :
1. Vérifiez la section Dépannage ci-dessus
2. Consultez les logs dans l'application
3. Vérifiez les règles dans le Pare-feu Windows
