namespace Artichaut.ApiClient.Models;

/// <summary>
/// Réponse de POST /api/auth/register : l'utilisateur créé (sans le mot de passe).
/// </summary>
public record RegisterResponse
{
    public Guid Id { get; init; }
    public string Username { get; init; } = "";
    public UserInfo? UserInfo { get; init; }
    public IReadOnlyList<Address> Addresses { get; init; } = [];
}