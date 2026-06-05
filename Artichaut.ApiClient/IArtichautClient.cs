using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>
/// Contrat du client de communication avec l'API Artichaut.
/// L'abstraction permet de mocker le client dans les tests des couches supérieures
/// (console, application desktop), et de tester l'implémentation réelle via un faux HttpClient.
/// </summary>
public interface IArtichautClient
{
    /// <summary>Indique si un token JWT a été obtenu et est prêt à l'emploi.</summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// Inscrit un nouvel utilisateur. Ne nécessite pas d'authentification.
    /// </summary>
    /// <param name="request">Les informations d'inscription.</param>
    /// <returns>L'utilisateur créé (sans mot de passe).</returns>
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);

    /// <summary>
    /// Authentifie l'utilisateur auprès de l'API et mémorise le token JWT
    /// pour l'attacher automatiquement aux requêtes protégées suivantes.
    /// </summary>
    /// <param name="username">Identifiant de connexion.</param>
    /// <param name="password">Mot de passe.</param>
    /// <returns><c>true</c> si la connexion a réussi.</returns>
    Task<bool> LoginAsync(string username, string password);

    /// <summary>
    /// Récupère le profil de l'utilisateur actuellement connecté. Nécessite d'être authentifié.
    /// </summary>
    /// <returns>Le profil (identité, infos personnelles, adresses).</returns>
    Task<UserResponse> GetCurrentUserAsync();

    /// <summary>
    /// Récupère les types de chambres disponibles pour une période donnée.
    /// </summary>
    /// <param name="from">Date d'arrivée.</param>
    /// <param name="to">Date de départ.</param>
    /// <returns>La liste des types de chambres disponibles (vide si aucune).</returns>
    Task<IReadOnlyList<RoomTypeDto>> GetAvailableRoomTypesAsync(DateOnly from, DateOnly to);

    /// <summary>
    /// Récupère un type de chambre par son nom.
    /// </summary>
    /// <param name="name">Le nom du type de chambre (ex. "suite").</param>
    /// <returns>Le type de chambre correspondant.</returns>
    Task<RoomTypeDto> GetRoomTypeByNameAsync(string name);

    /// <summary>
    /// Crée une réservation. Nécessite d'être authentifié au préalable.
    /// </summary>
    /// <param name="request">Le détail de la réservation à créer.</param>
    /// <returns>La réservation créée, telle que renvoyée par l'API.</returns>
    Task<BookingResponse> CreateBookingAsync(BookingRequest request);
}