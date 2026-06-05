namespace Artichaut.ApiClient.Models;


/// <summary>
/// Réponse de <c>GET /api/user/me</c> : le profil de l'utilisateur connecté.
/// Même forme que l'inscription — on réutilise <see cref="UserInfo"/> et <see cref="Address"/>.
/// </summary>
public record UserResponse
{
    public Guid Id { get; init; }
    public string Username { get; init; } = "";
    public UserInfo? UserInfo { get; init; }
    public IReadOnlyList<Address> Addresses { get; init; } = [];
}