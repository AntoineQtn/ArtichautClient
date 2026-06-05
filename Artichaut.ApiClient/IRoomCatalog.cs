using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>Consultation du catalogue des types de chambres (endpoints publics).</summary>
public interface IRoomCatalog
{
    /// <summary>Types de chambres disponibles sur une période.</summary>
    Task<IReadOnlyList<RoomTypeDto>> GetAvailableRoomTypesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    /// <summary>Un type de chambre par son nom.</summary>
    Task<RoomTypeDto> GetRoomTypeByNameAsync(string name, CancellationToken cancellationToken = default);
}