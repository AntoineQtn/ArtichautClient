using System.Net.Http.Headers;

namespace Artichaut.ApiClient;

/// <summary>
/// Handler de pipeline qui attache automatiquement l'en-tête Authorization: Bearer
/// à chaque requête sortante, à partir du token de la <see cref="ArtichautSession"/>.
/// L'authentification devient ainsi un concern transversal : aucun client n'a à s'en soucier.
/// </summary>
public sealed class AuthHeaderHandler : DelegatingHandler
{
    private readonly ArtichautSession _session;

    public AuthHeaderHandler(ArtichautSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // On n'écrase pas un en-tête déjà posé explicitement.
        if (_session.IsAuthenticated && request.Headers.Authorization is null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.Token);

        return base.SendAsync(request, cancellationToken);
    }
}