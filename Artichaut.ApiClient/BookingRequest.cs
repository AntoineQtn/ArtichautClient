namespace Artichaut.ApiClient.Models;

public record BookingRequest
{
    public DateTime Arrival { get; init; }
    
    public DateTime Departure { get; init; }
    
    public IReadOnlyList<BookingRoomTypeRequest> RoomTypes { get; init; } = [];
    
    public IReadOnlyList<Guid>? OptionIds { get; init; }
    
    public Guid? PromotionId { get; init; }
}

/// <summary>
/// Un type de chambre demandé dans une réservation avec son nombre d'occupants
/// </summary>
/// <param name="RoomTypeId"></param>
/// <param name="Occupants"></param>
public record BookingRoomTypeRequest(Guid RoomTypeId, int Occupants);