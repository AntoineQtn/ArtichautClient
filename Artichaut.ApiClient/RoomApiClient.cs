using System.Globalization;
using System.Net.Http.Json;
using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>Client de la ressource des types de chambres (<c>/api/room-type</c>).</summary>
public sealed class RoomApiClient : ApiClientBase, IRoomCatalog
{
    public RoomApiClient(HttpClient http) : base(http) { }

    public async Task<IReadOnlyList<RoomTypeDto>> GetAvailableRoomTypesAsync(
        DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
    {
        if (to < from)
            throw new ArgumentException("La date de départ doit être postérieure à l'arrivée.", nameof(to));

        var fromStr = from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var toStr = to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var url = $"{ApiRoutes.RoomTypes}?from={fromStr}&to={toStr}";

        using var response = await Http.GetAsync(url, cancellationToken);
        await EnsureSuccessAsync(response);

        var rooms = await response.Content.ReadFromJsonAsync<List<RoomTypeDto>>(cancellationToken);
        return rooms ?? [];
    }

    public async Task<RoomTypeDto> GetRoomTypeByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        using var response = await Http.GetAsync(ApiRoutes.RoomTypeByName(name), cancellationToken);
        await EnsureSuccessAsync(response);

        return await response.Content.ReadFromJsonAsync<RoomTypeDto>(cancellationToken)
               ?? throw new InvalidOperationException("Réponse de type de chambre vide ou non désérialisable.");
    }
}