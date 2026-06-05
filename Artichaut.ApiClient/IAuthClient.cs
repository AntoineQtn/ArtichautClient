using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>Inscription et authentification.</summary>
public interface IAuthClient
{
    /// <summary>Indique si la session courante est authentifiée.</summary>
    bool IsAuthenticated { get; }

    /// <summary>Inscrit un nouvel utilisateur (ne nécessite pas d'authentification).</summary>
    Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    /// <summary>Authentifie l'utilisateur et mémorise le token JWT dans la session.</summary>
    Task<bool> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
}