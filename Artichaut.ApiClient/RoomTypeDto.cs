namespace Artichaut.ApiClient.Models;

/// <summary>
/// Modélisation de la réponse de GET /api/room-types
/// </summary>
public record RoomTypeDto
{
    /// <summary>
    /// UUID côté api
    /// </summary>
    public Guid Id { get; init; }

    public string Name { get; init; } = "";
    
    public string Description { get; init; } = "";
    
    public decimal Price { get; init; }
    
    public double RoomSize { get; init; }
    
    public int Total { get; init; }
    
    public int Availables { get; init; }
}