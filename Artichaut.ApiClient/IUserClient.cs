using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>Accès au profil de l'utilisateur connecté (nécessite d'être authentifié).</summary>
public interface IUserClient
{
    Task<UserResponse> GetCurrentUserAsync(CancellationToken cancellationToken = default);
}