using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>
/// Implémentation réelle de <see cref="IArtichautClient"/> : communique avec l'API Artichaut
/// via <see cref="HttpClient"/> et gère le cycle de vie du token JWT.
/// Stateful : une instance représente une session (un utilisateur connecté).
/// </summary>
public class ArtichautClient : IArtichautClient
{
    private readonly HttpClient _httpClient;
    private string? _token;

    /// <summary>
    /// L'<see cref="HttpClient"/> est injecté (son <c>BaseAddress</c> doit déjà pointer vers l'API).
    /// L'injection rend le client testable (faux HttpClient en test) et réutilisable.
    /// </summary>
    public ArtichautClient(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
    }

    public bool IsAuthenticated => _token is not null;

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Username);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Password);

        using var response = await _httpClient.PostAsJsonAsync("/api/auth/register", request);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<RegisterResponse>()
            ?? throw new InvalidOperationException("Réponse d'inscription vide ou non désérialisable.");
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        // Gardes défensives : on rejette les entrées invalides avant tout appel réseau.
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var credentials = new LoginRequest(username, password);

        using var response = await _httpClient.PostAsJsonAsync("/api/auth/login", credentials);
        await EnsureSuccessAsync(response);

        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();

        if (login is null || !login.Success || string.IsNullOrWhiteSpace(login.Token))
            return false;

        // On mémorise le token et on l'attache par défaut à toutes les requêtes suivantes.
        _token = login.Token;
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _token);

        return true;
    }

    public async Task<UserResponse> GetCurrentUserAsync()
    {
        // GET authentifié : le token Bearer est déjà attaché depuis LoginAsync.
        if (!IsAuthenticated)
            throw new InvalidOperationException(
                "Authentification requise : appelez LoginAsync avant de consulter le profil.");

        using var response = await _httpClient.GetAsync("/api/user/me");
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<UserResponse>()
            ?? throw new InvalidOperationException("Réponse de profil vide ou non désérialisable.");
    }

    public async Task<IReadOnlyList<RoomTypeDto>> GetAvailableRoomTypesAsync(DateOnly from, DateOnly to)
    {
        // Garde défensive : la date de départ ne peut pas précéder l'arrivée.
        if (to < from)
            throw new ArgumentException("La date de départ doit être postérieure à l'arrivée.", nameof(to));

        // Format ISO yyyy-MM-dd attendu par le LocalDate de Spring, en InvariantCulture.
        var fromStr = from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var toStr = to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var url = $"/api/room-type?from={fromStr}&to={toStr}";

        var rooms = await _httpClient.GetFromJsonAsync<List<RoomTypeDto>>(url);
        return rooms ?? [];
    }

    public async Task<RoomTypeDto> GetRoomTypeByNameAsync(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        // Le nom passe dans le chemin de l'URL : on l'encode (espaces, accents, etc.).
        var encoded = Uri.EscapeDataString(name);

        using var response = await _httpClient.GetAsync($"/api/room-type/{encoded}");
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<RoomTypeDto>()
            ?? throw new InvalidOperationException("Réponse de type de chambre vide ou non désérialisable.");
    }

    public async Task<BookingResponse> CreateBookingAsync(BookingRequest request)
    {
        // Gardes défensives.
        ArgumentNullException.ThrowIfNull(request);

        if (!IsAuthenticated)
            throw new InvalidOperationException(
                "Authentification requise : appelez LoginAsync avant de réserver.");

        if (request.RoomTypes is null || request.RoomTypes.Count == 0)
            throw new ArgumentException("Au moins un type de chambre doit être demandé.", nameof(request));

        if (request.Departure < request.Arrival)
            throw new ArgumentException("La date de départ doit être postérieure à l'arrivée.", nameof(request));

        // POST du corps JSON ; le token Bearer est déjà attaché depuis LoginAsync.
        using var response = await _httpClient.PostAsJsonAsync("/api/booking", request);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<BookingResponse>()
            ?? throw new InvalidOperationException("Réponse de réservation vide ou non désérialisable.");
    }

    /// <summary>
    /// Vérifie le statut HTTP. En cas d'échec, lit le corps de la réponse et le joint à l'exception,
    /// pour ne jamais perdre le message d'erreur renvoyé par l'API.
    /// </summary>
    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            $"Requête échouée ({(int)response.StatusCode}) : {body}");
    }
}