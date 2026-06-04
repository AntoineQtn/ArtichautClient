namespace Artichaut.ApiClient.Models;

/// <summary>
/// Réponse de POST /api/auth/login : { "success": true, "token": "..." }.
/// </summary>
public record LoginResponse
{
    /// <summary>
    /// Indique si l'auth a réussi côté serveur
    /// </summary>
    public bool Success { get; init; }
    
    /// <summary>
    /// Le JWT à présenter sur les requêtes protégées
    /// </summary>
    public string? Token { get; init; }
}