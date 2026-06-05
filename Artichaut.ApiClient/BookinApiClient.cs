using System.Net.Http.Json;
using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>Client de la ressource des réservations (<c>/api/booking</c>).</summary>
public sealed class BookingApiClient : ApiClientBase, IBookingClient
{
    private readonly ArtichautSession _session;

    public BookingApiClient(HttpClient http, ArtichautSession session) : base(http)
    {
        ArgumentNullException.ThrowIfNull(session);
        _session = session;
    }

    public async Task<BookingResponse> CreateBookingAsync(BookingRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!_session.IsAuthenticated)
            throw new InvalidOperationException(
                "Authentification requise : connectez-vous avant de réserver.");

        if (request.RoomTypes is null || request.RoomTypes.Count == 0)
            throw new ArgumentException("Au moins un type de chambre doit être demandé.", nameof(request));

        if (request.Departure < request.Arrival)
            throw new ArgumentException("La date de départ doit être postérieure à l'arrivée.", nameof(request));

        using var response = await Http.PostAsJsonAsync(ApiRoutes.Booking, request, cancellationToken);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<BookingResponse>(cancellationToken)
               ?? throw new InvalidOperationException("Réponse de réservation vide ou non désérialisable.");
    }
}