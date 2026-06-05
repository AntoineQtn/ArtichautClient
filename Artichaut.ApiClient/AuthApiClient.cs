using System.Net.Http.Json;
using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>Client de la ressource d'authentification (<c>/api/auth</c>).</summary>
public sealed class AuthApiClient : ApiClientBase, IAuthClient
{
    private readonly ArtichautSession _session;

    public AuthApiClient(HttpClient http, ArtichautSession session) : base(http)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
    }

    public bool IsAuthenticated => _session.IsAuthenticated;

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Username);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Password);

        using var response = await Http.PostAsJsonAsync(ApiRoutes.Register, request, cancellationToken);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<RegisterResponse>(cancellationToken)
            ?? throw new InvalidOperationException("Réponse d'inscription vide ou non désérialisable.");
    }

    public async Task<bool> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var credentials = new LoginRequest(username, password);

        using var response = await Http.PostAsJsonAsync(ApiRoutes.Login, credentials, cancellationToken);
        await EnsureSuccessAsync(response);

        var login = await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken);
        if (login is null || !login.Success || string.IsNullOrWhiteSpace(login.Token))
            return false;

        // On dépose le token dans la session ; le AuthHeaderHandler l'attachera aux requêtes suivantes.
        _session.Token = login.Token;
        return true;
    }
}