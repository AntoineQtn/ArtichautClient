using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>Création de réservations (nécessite d'être authentifié).</summary>
public interface IBookingClient
{
    Task<BookingResponse> CreateBookingAsync(BookingRequest request, CancellationToken cancellationToken = default);
}