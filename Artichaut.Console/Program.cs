using Artichaut.ApiClient;
using Artichaut.ApiClient.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// --- Composition root : on câble la session, le handler d'auth, le HttpClient et les clients. ---
var session = new ArtichautSession();
var authHandler = new AuthHeaderHandler(session) { InnerHandler = new HttpClientHandler() };
using var http = new HttpClient(authHandler) { BaseAddress = new Uri("http://localhost:8080") };

var auth = new AuthApiClient(http, session);
var rooms = new RoomApiClient(http);
var booking = new BookingApiClient(http, session);
var users = new UserApiClient(http, session);

var arrivee = new DateOnly(2026, 7, 14);
var depart = new DateOnly(2026, 7, 17);

try
{
    // 1. Connexion
    bool connected = await auth.LoginAsync("toto", "toto");
    Console.WriteLine(connected ? "Connecté ✓ (token en session)" : "Échec de connexion ✗");

    // 2. Chambres disponibles sur la période
    var available = await rooms.GetAvailableRoomTypesAsync(arrivee, depart);
    Console.WriteLine($"\n{available.Count} type(s) de chambre disponible(s) :");
    foreach (var room in available)
        Console.WriteLine($"  - {room.Name} : {room.Price:C}/nuit, "
                          + $"{room.Availables}/{room.Total} dispo, {room.RoomSize} m²");

    // 3. Un type de chambre par son nom
    var luxe = await rooms.GetRoomTypeByNameAsync("luxe");
    Console.WriteLine($"\nType '{luxe.Name}' : {luxe.Price:C}/nuit, {luxe.RoomSize} m², {luxe.Total} chambres");

    // 4. Inscription d'un nouvel utilisateur (valeurs uniques à chaque exécution)
    var nouveau = await auth.RegisterAsync(new RegisterRequest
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
    });
    Console.WriteLine($"\nUtilisateur créé ✓ : {nouveau.Username} ({nouveau.Id})");

    // 5. Profil de l'utilisateur connecté (le Bearer est attaché automatiquement par le handler)
    var me = await users.GetCurrentUserAsync();
    Console.WriteLine($"\nProfil : {me.Username} — {me.UserInfo?.FirstName} {me.UserInfo?.LastName}");
    if (me.Addresses.Count > 0)
    {
        var adr = me.Addresses[0];
        Console.WriteLine($"  Adresse : {adr.StreetNum} {adr.StreetName}, {adr.ZipCode} {adr.City}");
    }

    // 6. Réservation du premier type réellement disponible
    var disponible = available.FirstOrDefault(r => r.Availables > 0);
    if (disponible is null)
    {
        Console.WriteLine("\nAucune chambre disponible : pas de réservation testée.");
    }
    else
    {
        var reservation = await booking.CreateBookingAsync(new BookingRequest
        {
            Arrival = arrivee.ToDateTime(TimeOnly.MinValue),
            Departure = depart.ToDateTime(TimeOnly.MinValue),
            RoomTypes = [new BookingRoomTypeRequest(disponible.Id, 2)]
        });

        Console.WriteLine($"\nRéservation créée ✓ : {reservation.Id}");
        Console.WriteLine($"  {reservation.Arrival:yyyy-MM-dd} → {reservation.Departure:yyyy-MM-dd}, "
                          + $"chambre {disponible.Name} pour 2 personnes");
    }
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"\nErreur de communication avec l'API : {ex.Message}");
}