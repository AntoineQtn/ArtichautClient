using System.Net.Http.Json;
using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>Client de la ressource utilisateur (<c>/api/user</c>).</summary>
public sealed class UserApiClient : ApiClientBase, IUserClient
{
    private readonly ArtichautSession _session;

    public UserApiClient(HttpClient http, ArtichautSession session) : base(http)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
    }

    public async Task<UserResponse> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        if (!_session.IsAuthenticated)
            throw new InvalidOperationException(
                "Authentification requise : connectez-vous avant de consulter le profil.");

        using var response = await Http.GetAsync(ApiRoutes.CurrentUser, cancellationToken);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<UserResponse>(cancellationToken)
               ?? throw new InvalidOperationException("Réponse de profil vide ou non désérialisable.");
    }
}