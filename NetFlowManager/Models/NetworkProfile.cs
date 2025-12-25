namespace NetFlowManager.Models;

/// <summary>
/// Représente un profil de filtrage réseau prédéfini
/// </summary>
public class NetworkProfile
{
    public int Id { get; set; }
    
    /// <summary>
    /// Nom du profil (ex: "Mode Focus", "Gaming", "Économie")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Description du profil
    /// </summary>
    public string Description { get; set; } = string.Empty;
    
    /// <summary>
    /// Indique si le profil est actuellement actif
    /// </summary>
    public bool IsActive { get; set; }
    
    /// <summary>
    /// Mode de filtrage : "Whitelist" (autoriser seulement) ou "Blacklist" (bloquer seulement)
    /// </summary>
    public FilterMode Mode { get; set; } = FilterMode.Whitelist;
    
    /// <summary>
    /// Date de création du profil
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    /// <summary>
    /// Dernière date d'activation
    /// </summary>
    public DateTime? LastActivated { get; set; }
    
    /// <summary>
    /// Règles associées à ce profil
    /// </summary>
    public List<ApplicationRule> Rules { get; set; } = new();
}

/// <summary>
/// Mode de filtrage du profil
/// </summary>
public enum FilterMode
{
    /// <summary>
    /// Bloquer tout sauf les applications autorisées
    /// </summary>
    Whitelist,
    
    /// <summary>
    /// Autoriser tout sauf les applications bloquées
    /// </summary>
    Blacklist
}
