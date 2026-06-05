namespace Artichaut.ApiClient;

/// <summary>
/// État partagé d'une session : porte le token JWT obtenu à la connexion.
/// Volontairement une classe concrète (un simple porteur d'état, pas un service à
/// comportement variable) : on ne crée pas d'interface là où il n'y a rien à abstraire.
/// </summary>
public sealed class ArtichautSession
{
    /// <summary>Token JWT courant, ou <c>null</c> si non connecté.</summary>
    public string? Token { get; set; }

    /// <summary>Indique si un token est présent.</summary>
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token);

    /// <summary>Efface le token (déconnexion).</summary>
    public void Clear() => Token = null;
}