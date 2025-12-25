namespace NetFlowManager.Models;

/// <summary>
/// Représente un processus en cours d'exécution avec accès réseau
/// </summary>
public class ProcessInfo
{
    /// <summary>
    /// ID du processus
    /// </summary>
    public int ProcessId { get; set; }
    
    /// <summary>
    /// Nom du processus
    /// </summary>
    public string ProcessName { get; set; } = string.Empty;
    
    /// <summary>
    /// Chemin complet de l'exécutable
    /// </summary>
    public string ExecutablePath { get; set; } = string.Empty;
    
    /// <summary>
    /// Indique si le processus a actuellement des connexions réseau actives
    /// </summary>
    public bool HasActiveConnections { get; set; }
    
    /// <summary>
    /// Nombre de connexions réseau actives
    /// </summary>
    public int ConnectionCount { get; set; }
    
    /// <summary>
    /// Statut actuel (Autorisé, Bloqué, Non configuré)
    /// </summary>
    public NetworkStatus Status { get; set; } = NetworkStatus.NotConfigured;
    
    /// <summary>
    /// Chemin de l'icône de l'application
    /// </summary>
    public string? IconPath { get; set; }
    
    /// <summary>
    /// Catégorie détectée automatiquement
    /// </summary>
    public string Category { get; set; } = "Autre";
}

/// <summary>
/// Statut réseau d'une application
/// </summary>
public enum NetworkStatus
{
    /// <summary>
    /// Application autorisée à accéder à Internet
    /// </summary>
    Allowed,
    
    /// <summary>
    /// Application bloquée (pas d'accès Internet)
    /// </summary>
    Blocked,
    
    /// <summary>
    /// Aucune règle configurée pour cette application
    /// </summary>
    NotConfigured
}
