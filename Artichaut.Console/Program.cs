using Artichaut.ApiClient;
using Artichaut.ApiClient.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Le HttpClient pointe vers l'API ; il est injecté dans le client.
using var http = new HttpClient { BaseAddress = new Uri("http://localhost:8080") };
var client = new ArtichautClient(http);

var arrivee = new DateOnly(2026, 7, 14);
var depart = new DateOnly(2026, 7, 17);

try
{
    // 1. Connexion
    bool connected = await client.LoginAsync("toto", "toto");
    Console.WriteLine(connected ? "Connecté ✓ (token mémorisé)" : "Échec de connexion ✗");

    // 2. Chambres disponibles sur la période
    var rooms = await client.GetAvailableRoomTypesAsync(arrivee, depart);
    Console.WriteLine($"\n{rooms.Count} type(s) de chambre disponible(s) :");
    foreach (var room in rooms)
        Console.WriteLine($"  - {room.Name} : {room.Price:C}/nuit, "
                          + $"{room.Availables}/{room.Total} dispo, {room.RoomSize} m²");

    // 3. Un type de chambre par son nom
    var luxe = await client.GetRoomTypeByNameAsync("luxe");
    Console.WriteLine($"\nType '{luxe.Name}' : {luxe.Price:C}/nuit, {luxe.RoomSize} m², {luxe.Total} chambres");

    // 4. Inscription d'un nouvel utilisateur (valeurs uniques à chaque exécution)
    var nouveau = await client.RegisterAsync(new RegisterRequest
    {
        Username = $"user_{Guid.NewGuid():N}"[..12],
        Password = "secret123",
        UserInfo = new UserInfo
        {
            FirstName = "Jean",
            LastName = "Test",
            Mail = $"{Guid.NewGuid():N}@test.fr",
            Birthday = new DateOnly(2000, 5, 15),
            PhoneNumber = "0600000000",
            Newsletter = false
        }
        // Addresses laissé vide : pas nécessaire pour un test de base
    });
    Console.WriteLine($"\nUtilisateur créé ✓ : {nouveau.Username} ({nouveau.Id})");

    // 5. Profil de l'utilisateur connecté
    var me = await client.GetCurrentUserAsync();
    Console.WriteLine($"\nProfil : {me.Username} — {me.UserInfo?.FirstName} {me.UserInfo?.LastName}");
    if (me.Addresses.Count > 0)
    {
        var adr = me.Addresses[0];
        Console.WriteLine($"  Adresse : {adr.StreetNum} {adr.StreetName}, {adr.ZipCode} {adr.City}");
    }

    // 6. Réservation du premier type réellement disponible (étape indépendante de l'adresse)
    var disponible = rooms.FirstOrDefault(r => r.Availables > 0);
    if (disponible is null)
    {
        Console.WriteLine("\nAucune chambre disponible : pas de réservation testée.");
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
        Console.WriteLine($"  {booking.Arrival:yyyy-MM-dd} → {booking.Departure:yyyy-MM-dd}, "
                          + $"chambre {disponible.Name} pour 2 personnes");
    }
}
catch (HttpRequestException ex)
{
    // Grâce à EnsureSuccessAsync, ex.Message contient le corps d'erreur renvoyé par l'API.
    Console.WriteLine($"\nErreur de communication avec l'API : {ex.Message}");
}