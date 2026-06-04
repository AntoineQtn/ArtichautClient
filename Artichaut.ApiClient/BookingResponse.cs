namespace Artichaut.ApiClient.Models;

public record BookingResponse
{
    public Guid Id { get; init; }
    public DateTime Arrival { get; init; }
    public DateTime Departure { get; init; }
    
    public IReadOnlyList<BookingRoomTypeResponse> RoomTypes { get; init; } = [];
    
    public IReadOnlyList<OptionInBooking> Options { get; init; } = [];
    
    public PromotionInBooking? Promotion { get; init; }
    
    public Guid? BillId { get; init; }
    
    public bool BillPaid { get; init; }
}

public record BookingRoomTypeResponse
{
   public Guid Id { get; init; }
   public Guid RoomTypeId { get; init; }
   public string RoomTypeName { get; init; } = "";
   public int Occupants { get; init; }
}

public record OptionInBooking
{
    public Guid Id { get; init; }
    public string Name { get; init; } = "";
    public decimal Price { get; init; }
}

public record PromotionInBooking
{
    public Guid Id { get; init; }
    public string Description { get; init; } = "";
    
    public decimal DiscountValue { get; init; }
}