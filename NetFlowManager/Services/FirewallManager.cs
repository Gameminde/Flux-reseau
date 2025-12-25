using System.Diagnostics;
using NetFwTypeLib;
using NetFlowManager.Models;

namespace NetFlowManager.Services;

/// <summary>
/// Service de gestion du pare-feu Windows
/// </summary>
public class FirewallManager
{
    private const string RULE_PREFIX = "NetFlowManager_";
    private readonly INetFwPolicy2 _firewallPolicy;

    public FirewallManager()
    {
        // Obtenir l'instance de la politique de pare-feu Windows
        var firewallPolicyType = Type.GetTypeFromProgID("HNetCfg.FwPolicy2");
        _firewallPolicy = (INetFwPolicy2)Activator.CreateInstance(firewallPolicyType!)!;
    }

    /// <summary>
    /// Crée ou met à jour une règle de pare-feu pour une application
    /// </summary>
    public bool SetApplicationRule(ApplicationRule rule)
    {
        try
        {
            // Supprimer l'ancienne règle si elle existe
            RemoveApplicationRule(rule.ExecutablePath);

            if (!rule.IsActive)
                return true; // Règle désactivée, ne rien faire

            // Créer une nouvelle règle
            var firewallRuleType = Type.GetTypeFromProgID("HNetCfg.FWRule");
            var firewallRule = (INetFwRule)Activator.CreateInstance(firewallRuleType!)!;

            var ruleName = $"{RULE_PREFIX}{Path.GetFileNameWithoutExtension(rule.ExecutablePath)}";
            
            firewallRule.Name = ruleName;
            firewallRule.Description = $"Règle créée par Network Flow Manager pour {rule.Name}";
            firewallRule.ApplicationName = rule.ExecutablePath;
            firewallRule.Enabled = true;

            // Direction : Sortant (pour bloquer l'accès Internet)
            firewallRule.Direction = NET_FW_RULE_DIRECTION_.NET_FW_RULE_DIR_OUT;

            // Action : Autoriser ou Bloquer
            firewallRule.Action = rule.IsAllowed 
                ? NET_FW_ACTION_.NET_FW_ACTION_ALLOW 
                : NET_FW_ACTION_.NET_FW_ACTION_BLOCK;

            // Profils : Tous les profils (Domaine, Privé, Public)
            firewallRule.Profiles = (int)NET_FW_PROFILE_TYPE2_.NET_FW_PROFILE2_ALL;

            // Ajouter la règle au pare-feu
            _firewallPolicy.Rules.Add(firewallRule);

            Debug.WriteLine($"Règle créée: {ruleName} - {(rule.IsAllowed ? "ALLOW" : "BLOCK")}");
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur lors de la création de la règle pour {rule.Name}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Supprime les règles de pare-feu pour une application
    /// </summary>
    public bool RemoveApplicationRule(string executablePath)
    {
        try
        {
            var ruleName = $"{RULE_PREFIX}{Path.GetFileNameWithoutExtension(executablePath)}";
            
            // Rechercher et supprimer toutes les règles correspondantes
            var rulesToRemove = new List<INetFwRule>();
            foreach (INetFwRule rule in _firewallPolicy.Rules)
            {
                if (rule.Name == ruleName || 
                    (rule.ApplicationName != null && 
                     rule.ApplicationName.Equals(executablePath, StringComparison.OrdinalIgnoreCase)))
                {
                    rulesToRemove.Add(rule);
                }
            }

            foreach (var rule in rulesToRemove)
            {
                _firewallPolicy.Rules.Remove(rule.Name);
                Debug.WriteLine($"Règle supprimée: {rule.Name}");
            }

            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur lors de la suppression de la règle: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Supprime toutes les règles créées par l'application
    /// </summary>
    public void RemoveAllRules()
    {
        try
        {
            var rulesToRemove = new List<string>();
            foreach (INetFwRule rule in _firewallPolicy.Rules)
            {
                if (rule.Name.StartsWith(RULE_PREFIX))
                {
                    rulesToRemove.Add(rule.Name);
                }
            }

            foreach (var ruleName in rulesToRemove)
            {
                _firewallPolicy.Rules.Remove(ruleName);
                Debug.WriteLine($"Règle supprimée: {ruleName}");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur lors de la suppression de toutes les règles: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtient toutes les règles créées par l'application
    /// </summary>
    public List<INetFwRule> GetManagedRules()
    {
        var managedRules = new List<INetFwRule>();

        try
        {
            foreach (INetFwRule rule in _firewallPolicy.Rules)
            {
                if (rule.Name.StartsWith(RULE_PREFIX))
                {
                    managedRules.Add(rule);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur lors de la récupération des règles: {ex.Message}");
        }

        return managedRules;
    }

    /// <summary>
    /// Vérifie si une application a une règle active
    /// </summary>
    public NetworkStatus GetApplicationStatus(string executablePath)
    {
        try
        {
            var ruleName = $"{RULE_PREFIX}{Path.GetFileNameWithoutExtension(executablePath)}";

            foreach (INetFwRule rule in _firewallPolicy.Rules)
            {
                if (rule.Name == ruleName && rule.Enabled)
                {
                    return rule.Action == NET_FW_ACTION_.NET_FW_ACTION_ALLOW
                        ? NetworkStatus.Allowed
                        : NetworkStatus.Blocked;
                }
            }

            return NetworkStatus.NotConfigured;
        }
        catch
        {
            return NetworkStatus.NotConfigured;
        }
    }

    /// <summary>
    /// Active le mode "Tout bloquer sauf..." (Whitelist)
    /// </summary>
    public void EnableWhitelistMode(List<string> allowedExecutables)
    {
        try
        {
            // Créer une règle globale pour bloquer tout le trafic sortant
            var globalBlockRuleType = Type.GetTypeFromProgID("HNetCfg.FWRule");
            var globalBlockRule = (INetFwRule)Activator.CreateInstance(globalBlockRuleType!)!;

            globalBlockRule.Name = $"{RULE_PREFIX}GlobalBlock";
            globalBlockRule.Description = "Bloquer tout le trafic sortant (mode liste blanche)";
            globalBlockRule.Direction = NET_FW_RULE_DIRECTION_.NET_FW_RULE_DIR_OUT;
            globalBlockRule.Action = NET_FW_ACTION_.NET_FW_ACTION_BLOCK;
            globalBlockRule.Enabled = true;
            globalBlockRule.Profiles = (int)NET_FW_PROFILE_TYPE2_.NET_FW_PROFILE2_ALL;

            // Supprimer l'ancienne règle globale si elle existe
            try
            {
                _firewallPolicy.Rules.Remove($"{RULE_PREFIX}GlobalBlock");
            }
            catch { }

            _firewallPolicy.Rules.Add(globalBlockRule);

            // Créer des règles d'autorisation pour les applications dans la liste blanche
            foreach (var executablePath in allowedExecutables)
            {
                var allowRule = new ApplicationRule
                {
                    ExecutablePath = executablePath,
                    Name = Path.GetFileNameWithoutExtension(executablePath),
                    IsAllowed = true,
                    IsActive = true,
                    Priority = 100 // Priorité élevée pour surpasser la règle globale
                };

                SetApplicationRule(allowRule);
            }

            Debug.WriteLine("Mode Whitelist activé");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur lors de l'activation du mode Whitelist: {ex.Message}");
        }
    }

    /// <summary>
    /// Désactive le mode Whitelist (retour au mode normal)
    /// </summary>
    public void DisableWhitelistMode()
    {
        try
        {
            _firewallPolicy.Rules.Remove($"{RULE_PREFIX}GlobalBlock");
            Debug.WriteLine("Mode Whitelist désactivé");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Erreur lors de la désactivation du mode Whitelist: {ex.Message}");
        }
    }
}
