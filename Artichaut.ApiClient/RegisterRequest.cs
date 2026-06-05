namespace Artichaut.ApiClient.Models;

/// <summary>
/// Body envoyé à POST /api/auth/register pour inscrire un nouvel utilisateur.
/// </summary>
public record RegisterRequest
{
    public required string Username { get; init; }
    public required string Password { get; init; }
    
    /// <summary>
    /// Info perso de l'utilisateur
    /// </summary>
    public UserInfo? UserInfo { get; init; }
    
    /// <summary>
    /// Adresses de l'utilisateur (possiblement vide)'
    /// </summary>
    public IReadOnlyList<Address> Addresses { get; init; } = [];
}