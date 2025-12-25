using NetFlowManager.Models;
using Microsoft.EntityFrameworkCore;

namespace NetFlowManager.Services;

/// <summary>
/// Moteur de gestion des règles et profils
/// </summary>
public class RulesEngine
{
    private readonly FirewallManager _firewallManager;
    private readonly AppDbContext _dbContext;
    private NetworkProfile? _activeProfile;

    public event EventHandler<NetworkProfile>? ProfileActivated;
    public event EventHandler<ApplicationRule>? RuleApplied;

    public RulesEngine(FirewallManager firewallManager, AppDbContext dbContext)
    {
        _firewallManager = firewallManager;
        _dbContext = dbContext;
        LoadActiveProfile();
    }

    /// <summary>
    /// Charge le profil actif depuis la base de données
    /// </summary>
    private void LoadActiveProfile()
    {
        _activeProfile = _dbContext.Profiles
            .Include(p => p.Rules)
            .FirstOrDefault(p => p.IsActive);
    }

    /// <summary>
    /// Obtient le profil actuellement actif
    /// </summary>
    public NetworkProfile? GetActiveProfile()
    {
        return _activeProfile;
    }

    /// <summary>
    /// Active un profil
    /// </summary>
    public async Task<bool> ActivateProfile(int profileId)
    {
        try
        {
            // Désactiver tous les profils
            var allProfiles = await _dbContext.Profiles.ToListAsync();
            foreach (var profile in allProfiles)
            {
                profile.IsActive = false;
            }

            // Activer le profil sélectionné
            var targetProfile = await _dbContext.Profiles
                .Include(p => p.Rules)
                .FirstOrDefaultAsync(p => p.Id == profileId);

            if (targetProfile == null)
                return false;

            targetProfile.IsActive = true;
            targetProfile.LastActivated = DateTime.Now;
            await _dbContext.SaveChangesAsync();

            _activeProfile = targetProfile;

            // Appliquer les règles du profil
            await ApplyProfileRules(targetProfile);

            ProfileActivated?.Invoke(this, targetProfile);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erreur lors de l'activation du profil: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Applique les règles d'un profil au pare-feu
    /// </summary>
    private async Task ApplyProfileRules(NetworkProfile profile)
    {
        // Supprimer toutes les règles existantes
        _firewallManager.RemoveAllRules();

        if (profile.Mode == FilterMode.Whitelist)
        {
            // Mode Whitelist : bloquer tout sauf les applications autorisées
            var allowedExecutables = profile.Rules
                .Where(r => r.IsAllowed && r.IsActive)
                .Select(r => r.ExecutablePath)
                .ToList();

            _firewallManager.EnableWhitelistMode(allowedExecutables);
        }
        else
        {
            // Mode Blacklist : autoriser tout sauf les applications bloquées
            _firewallManager.DisableWhitelistMode();

            // Appliquer les règles de blocage individuelles
            foreach (var rule in profile.Rules.Where(r => !r.IsAllowed && r.IsActive))
            {
                _firewallManager.SetApplicationRule(rule);
            }
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// Ajoute ou met à jour une règle
    /// </summary>
    public async Task<bool> SetRule(ApplicationRule rule)
    {
        try
        {
            var existingRule = await _dbContext.ApplicationRules
                .FirstOrDefaultAsync(r => r.ExecutablePath == rule.ExecutablePath);

            if (existingRule != null)
            {
                // Mettre à jour la règle existante
                existingRule.IsAllowed = rule.IsAllowed;
                existingRule.IsActive = rule.IsActive;
                existingRule.Priority = rule.Priority;
                existingRule.Category = rule.Category;
            }
            else
            {
                // Ajouter une nouvelle règle
                _dbContext.ApplicationRules.Add(rule);
            }

            await _dbContext.SaveChangesAsync();

            // Appliquer la règle au pare-feu
            _firewallManager.SetApplicationRule(rule);

            RuleApplied?.Invoke(this, rule);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erreur lors de la définition de la règle: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Supprime une règle
    /// </summary>
    public async Task<bool> RemoveRule(string executablePath)
    {
        try
        {
            var rule = await _dbContext.ApplicationRules
                .FirstOrDefaultAsync(r => r.ExecutablePath == executablePath);

            if (rule != null)
            {
                _dbContext.ApplicationRules.Remove(rule);
                await _dbContext.SaveChangesAsync();
            }

            _firewallManager.RemoveApplicationRule(executablePath);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erreur lors de la suppression de la règle: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Obtient toutes les règles
    /// </summary>
    public async Task<List<ApplicationRule>> GetAllRules()
    {
        return await _dbContext.ApplicationRules.ToListAsync();
    }

    /// <summary>
    /// Crée un nouveau profil
    /// </summary>
    public async Task<NetworkProfile> CreateProfile(string name, string description, FilterMode mode)
    {
        var profile = new NetworkProfile
        {
            Name = name,
            Description = description,
            Mode = mode,
            IsActive = false
        };

        _dbContext.Profiles.Add(profile);
        await _dbContext.SaveChangesAsync();

        return profile;
    }

    /// <summary>
    /// Créer les profils par défaut
    /// </summary>
    public async Task CreateDefaultProfiles()
    {
        var existingProfiles = await _dbContext.Profiles.AnyAsync();
        if (existingProfiles)
            return;

        // Profil par défaut : Tout autoriser
        var normalProfile = new NetworkProfile
        {
            Name = "Mode Normal",
            Description = "Autoriser toutes les applications",
            Mode = FilterMode.Blacklist,
            IsActive = true
        };

        // Profil Focus : Seulement navigateur
        var focusProfile = new NetworkProfile
        {
            Name = "Mode Focus",
            Description = "Autoriser uniquement les navigateurs web",
            Mode = FilterMode.Whitelist
        };

        // Profil Gaming
        var gamingProfile = new NetworkProfile
        {
            Name = "Mode Gaming",
            Description = "Bloquer les mises à jour et applications secondaires",
            Mode = FilterMode.Blacklist
        };

        _dbContext.Profiles.AddRange(normalProfile, focusProfile, gamingProfile);
        await _dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// Obtient tous les profils
    /// </summary>
    public async Task<List<NetworkProfile>> GetAllProfiles()
    {
        return await _dbContext.Profiles
            .Include(p => p.Rules)
            .ToListAsync();
    }
}
