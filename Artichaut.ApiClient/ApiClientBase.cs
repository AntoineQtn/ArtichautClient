namespace Artichaut.ApiClient;

/// <summary>
/// Plomberie commune à tous les clients de ressource : accès au <see cref="HttpClient"/>
/// et gestion uniforme des erreurs HTTP (remontée du corps d'erreur de l'API).
/// </summary>
public abstract class ApiClientBase
{
    protected HttpClient Http { get; }

    protected ApiClientBase(HttpClient http)
    {
        ArgumentNullException.ThrowIfNull(http);
        Http = http;
    }

    /// <summary>
    /// Vérifie le statut HTTP. En cas d'échec, lit le corps de la réponse et le joint à
    /// l'exception, pour ne jamais perdre le message d'erreur renvoyé par l'API.
    /// </summary>
    protected static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            $"Requête échouée ({(int)response.StatusCode}) : {body}");
    }
}