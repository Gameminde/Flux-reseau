namespace NetFlowManager.Models;

/// <summary>
/// Représente une règle de pare-feu pour une application
/// </summary>
public class ApplicationRule
{
    public int Id { get; set; }
    
    /// <summary>
    /// Nom de l'application (ex: "Google Chrome")
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Chemin complet de l'exécutable (ex: C:\Program Files\Google\Chrome\Application\chrome.exe)
    /// </summary>
    public string ExecutablePath { get; set; } = string.Empty;
    
    /// <summary>
    /// Indique si l'application est autorisée à accéder à Internet
    /// </summary>
    public bool IsAllowed { get; set; }
    
    /// <summary>
    /// Catégorie de l'application (Navigateur, Jeu, Système, etc.)
    /// </summary>
    public string Category { get; set; } = "Autre";
    
    /// <summary>
    /// Priorité de la règle (plus élevé = plus prioritaire)
    /// </summary>
    public int Priority { get; set; }
    
    /// <summary>
    /// Nom du profil auquel appartient cette règle (null = règle globale)
    /// </summary>
    public string? ProfileName { get; set; }
    
    /// <summary>
    /// Date de création de la règle
    /// </summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    /// <summary>
    /// Indique si la règle est actuellement active
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Chemin de l'icône de l'application (optionnel)
    /// </summary>
    public string? IconPath { get; set; }
}
