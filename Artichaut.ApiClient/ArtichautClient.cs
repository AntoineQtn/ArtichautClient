using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>
/// Implémentation réelle de l'interface IArtichautClient, communication avec l'api via le client 'HttpClient'.
/// Gestion du cycle de vie du JWT, une instance représente une session d'utilisateur connecté'
/// </summary>
public class ArtichautClient : IArtichautClient
{
    private readonly HttpClient _httpClient;
    private string? _token;
    
    /// <summary>
    /// Injection du client qui pointe vers l'api, permet de mocker le client dans les tests
    /// </summary>
    /// <param name="httpClient"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public ArtichautClient(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
    }
    
    public bool IsAuthenticated => _token is not null;

    public async Task<bool> LoginAsync(string username, string password)
    {
        // Garde défensive
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        
        var credentials = new LoginRequest(username, password);

        // Sérialisation de l'objet en json puis POST par System.Text.Json natif
        using var response = await _httpClient.PostAsJsonAsync("/api/auth/login", credentials);

        // Exception si statut pas succès
        response.EnsureSuccessStatusCode();

        // Désérialisation du body en objet
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();

        if (login is null || !login.Success || string.IsNullOrWhiteSpace(login.Token))
            return false;

        // On stocke le token pour les requêtes suivantes
        _token = login.Token;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        
        return true;
    }

    public async Task<IReadOnlyList<RoomTypeDto>> GetAvailableRoomTypesAsync(DateOnly from, DateOnly to)
    {
        // Garde défensive
        if (to < from)
            throw new ArgumentException("La date ed départ doit être postérieure à celle d'arrivée", nameof(to));
        
        // Format ISO yyyy-MM-dd attendu par le LocalDate de Spring, en InvariantCulture.
        var fromStr = from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var toStr = to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
 
        var url = $"/api/room-type?from={fromStr}&to={toStr}";
 
        // GetFromJsonAsync fait le GET + la désérialisation ; lève si le statut HTTP est en échec.
        var rooms = await _httpClient.GetFromJsonAsync<List<RoomTypeDto>>(url);
        return rooms ?? [];
    }

    public async Task<BookingResponse> CreateBookingAsync(BookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!IsAuthenticated)
            throw new InvalidOperationException("Authentification requise");

        if (request.RoomTypes is null || request.RoomTypes.Count == 0)
            throw new ArgumentException("Au moins un type de chambre doit être demandé.", nameof(request));

        if (request.Departure < request.Arrival)
            throw new ArgumentException("La date de départ doit être postérieure à l'arrivée.", nameof(request));

        using var response = await _httpClient.PostAsJsonAsync("/api/booking", request);
        response.EnsureSuccessStatusCode();
        
        var booking = await response.Content.ReadFromJsonAsync<BookingResponse>()
            ?? throw new InvalidOperationException("Réponse de réservation vide ou non désérialisable.");

        return booking;
    }
}