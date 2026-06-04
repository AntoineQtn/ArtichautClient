using Artichaut.ApiClient;
using Artichaut.ApiClient.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var http = new HttpClient { BaseAddress = new Uri("http://localhost:8080") };
var client = new ArtichautClient(http);

var arrivee = new DateOnly(2026, 7, 14);
var depart = new DateOnly(2026, 7, 17);

try
{
    // On essaye de se connecter
    bool connected = await client.LoginAsync("toto", "toto");
    Console.WriteLine(connected
        ? "Connecté ( token mémorisé, prêt pour les requêtes protégées)"
        : "Echec de connexion");

    // Chambres disponibles
    var rooms = await client.GetAvailableRoomTypesAsync(
        new DateOnly(2026, 7, 14),
        new DateOnly(2026, 7, 17)
        );
    
    Console.WriteLine($"\n{rooms.Count} type(s) de chambre disponible(s) :");
    foreach (var room in rooms)
        Console.WriteLine($"  - {room.Name} : {room.Price:C}/nuit, "
                          + $"{room.Availables}/{room.Total} dispo, {room.RoomSize} m²");
    
    var disponible = rooms.FirstOrDefault(r => r.Availables > 0);
    if (disponible is null)
    {
        Console.WriteLine("\nAucune chambre disponible sur cette période : pas de réservation testée.");
    }
    else
    {
        var booking = await client.CreateBookingAsync(new BookingRequest
        {
            Arrival = arrivee.ToDateTime(TimeOnly.MinValue),
            Departure = depart.ToDateTime(TimeOnly.MinValue),
            RoomTypes = [new BookingRoomTypeRequest(disponible.Id, 2)]
        });
        
        Console.WriteLine($"\nRéservation créée ✓ : {booking.Id}");
        Console.WriteLine($"  {booking.Arrival} → {booking.Departure}, "
                          + $"chambre {disponible.Name} pour 2 personnes");
    }

}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Erreur de connexion à l'api : {ex.Message}");
}