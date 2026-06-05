using Artichaut.ApiClient;
using Artichaut.ApiClient.Models;
using Xunit;

namespace Artichaut.ApiClient.Tests;

/// <summary>
/// Tests unitaires des clients de ressource, sans appel réseau réel.
/// On câble la vraie chaîne (session -> AuthHeaderHandler -> faux handler) pour rester fidèle
/// au pipeline de production, et on vérifie au passage que le Bearer est bien attaché.
/// </summary>
public class ArtichautClientTests
{
    // Construit la session, le pipeline d'auth et les quatre clients autour d'un faux handler.
    private static (ArtichautSession session, AuthApiClient auth, RoomApiClient rooms,
                    BookingApiClient booking, UserApiClient users) Build(FakeHttpMessageHandler fake)
    {
        var session = new ArtichautSession();
        var handler = new AuthHeaderHandler(session) { InnerHandler = fake };
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://localhost") };
        return (session,
                new AuthApiClient(http, session),
                new RoomApiClient(http),
                new BookingApiClient(http, session),
                new UserApiClient(http, session));
    }

    // --- Auth ---

    [Fact]
    public async Task LoginAsync_ReponseValide_AuthentifieLaSession()
    {
        var (_, auth, _, _, _) = Build(new FakeHttpMessageHandler("""{"success":true,"token":"fake-jwt"}"""));

        bool ok = await auth.LoginAsync("toto", "toto");

        Assert.True(ok);
        Assert.True(auth.IsAuthenticated);
    }

    [Fact]
    public async Task RegisterAsync_ReponseValide_RetourneUtilisateurCree()
    {
        const string json = """
            {"id":"11111111-1111-1111-1111-111111111111","username":"nouveau","userInfo":{"firstName":"Jean","lastName":"Test","mail":"jean@test.fr","birthday":"2000-05-15","phoneNumber":"0600000000","newsletter":false},"addresses":[]}
            """;
        var (_, auth, _, _, _) = Build(new FakeHttpMessageHandler(json));

        var result = await auth.RegisterAsync(new RegisterRequest
        {
            Username = "nouveau",
            Password = "secret123",
            UserInfo = new UserInfo
            {
                FirstName = "Jean",
                LastName = "Test",
                Mail = "jean@test.fr",
                Birthday = new DateOnly(2000, 5, 15),
                PhoneNumber = "0600000000",
                Newsletter = false
            },
            Addresses = []
        });

        Assert.Equal("nouveau", result.Username);
        Assert.Equal(Guid.Parse("11111111-1111-1111-1111-111111111111"), result.Id);
        Assert.Equal("Jean", result.UserInfo!.FirstName);
        Assert.Equal(new DateOnly(2000, 5, 15), result.UserInfo!.Birthday);
    }

    // --- Room ---

    [Fact]
    public async Task GetAvailableRoomTypesAsync_DeserialiseLesChambres()
    {
        const string json = """
            [{"availables":1,"description":"Suite spacieuse","id":"eeb03bd2-f76c-11f0-8a40-cae624fe90d3","name":"suite","price":280.00,"roomSize":40.00,"total":1}]
            """;
        var (_, _, rooms, _, _) = Build(new FakeHttpMessageHandler(json));

        var result = await rooms.GetAvailableRoomTypesAsync(
            new DateOnly(2026, 7, 14), new DateOnly(2026, 7, 17));

        Assert.Single(result);
        Assert.Equal("suite", result[0].Name);
        Assert.Equal(280.00m, result[0].Price);
        Assert.Equal(1, result[0].Availables);
    }

    [Fact]
    public async Task GetRoomTypeByNameAsync_RetourneLeType()
    {
        const string json = """
            {"availables":5,"description":"Chambre luxe","id":"eeb03bd2-f76c-11f0-8a40-cae624fe90d3","name":"luxe","price":140.00,"roomSize":25.00,"total":5}
            """;
        var (_, _, rooms, _, _) = Build(new FakeHttpMessageHandler(json));

        var room = await rooms.GetRoomTypeByNameAsync("luxe");

        Assert.Equal("luxe", room.Name);
        Assert.Equal(140.00m, room.Price);
        Assert.Equal(5, room.Total);
    }

    [Fact]
    public async Task GetRoomTypeByNameAsync_NomVide_Leve()
    {
        var (_, _, rooms, _, _) = Build(new FakeHttpMessageHandler("{}"));

        await Assert.ThrowsAsync<ArgumentException>(() => rooms.GetRoomTypeByNameAsync("  "));
    }

    // --- Booking ---

    [Fact]
    public async Task CreateBookingAsync_SansAuthentification_Leve()
    {
        var (_, _, _, booking, _) = Build(new FakeHttpMessageHandler("{}"));

        var request = new BookingRequest
        {
            Arrival = new DateTime(2026, 7, 14),
            Departure = new DateTime(2026, 7, 17),
            RoomTypes = [new BookingRoomTypeRequest(Guid.NewGuid(), 2)]
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => booking.CreateBookingAsync(request));
    }

    [Fact]
    public async Task CreateBookingAsync_ApresLogin_RetourneLaReservation()
    {
        const string bookingJson = """
            {"id":"a2faa161-eb32-4217-abc1-36d017cf0805","arrival":"2026-07-14T00:00:00","departure":"2026-07-17T00:00:00","roomTypes":[],"options":[],"billPaid":false}
            """;

        var fake = new FakeHttpMessageHandler(req =>
            req.RequestUri!.AbsolutePath.Contains("/api/auth/login")
                ? FakeHttpMessageHandler.JsonOk("""{"success":true,"token":"fake-jwt"}""")
                : FakeHttpMessageHandler.JsonOk(bookingJson));

        var (_, auth, _, booking, _) = Build(fake);

        await auth.LoginAsync("toto", "toto");
        var reservation = await booking.CreateBookingAsync(new BookingRequest
        {
            Arrival = new DateTime(2026, 7, 14),
            Departure = new DateTime(2026, 7, 17),
            RoomTypes = [new BookingRoomTypeRequest(Guid.NewGuid(), 2)]
        });

        Assert.Equal(Guid.Parse("a2faa161-eb32-4217-abc1-36d017cf0805"), reservation.Id);
    }

    // --- User ---

    [Fact]
    public async Task GetCurrentUserAsync_ApresLogin_RetourneLeProfil()
    {
        const string userJson = """
            {"id":"22222222-2222-2222-2222-222222222222","username":"toto","userInfo":{"firstName":"Toto","lastName":"Test","mail":"toto@test.fr","birthday":"1990-01-01","phoneNumber":"0600000000","newsletter":true},"addresses":[]}
            """;

        var fake = new FakeHttpMessageHandler(req =>
            req.RequestUri!.AbsolutePath.Contains("/api/auth/login")
                ? FakeHttpMessageHandler.JsonOk("""{"success":true,"token":"fake-jwt"}""")
                : FakeHttpMessageHandler.JsonOk(userJson));

        var (_, auth, _, _, users) = Build(fake);

        await auth.LoginAsync("toto", "toto");
        var me = await users.GetCurrentUserAsync();

        Assert.Equal("toto", me.Username);
        Assert.Equal("Toto", me.UserInfo!.FirstName);
        Assert.True(me.UserInfo!.Newsletter);
    }

    [Fact]
    public async Task GetCurrentUserAsync_SansAuthentification_Leve()
    {
        var (_, _, _, _, users) = Build(new FakeHttpMessageHandler("{}"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => users.GetCurrentUserAsync());
    }

    // --- Pipeline d'authentification ---

    [Fact]
    public async Task AuthHeaderHandler_ApresLogin_AttacheLeBearer()
    {
        HttpRequestMessage? lastRequest = null;
        var fake = new FakeHttpMessageHandler(req =>
        {
            lastRequest = req;
            return req.RequestUri!.AbsolutePath.Contains("/api/auth/login")
                ? FakeHttpMessageHandler.JsonOk("""{"success":true,"token":"fake-jwt"}""")
                : FakeHttpMessageHandler.JsonOk("""{"id":"22222222-2222-2222-2222-222222222222","username":"toto","userInfo":null,"addresses":[]}""");
        });

        var (_, auth, _, _, users) = Build(fake);

        await auth.LoginAsync("toto", "toto");
        await users.GetCurrentUserAsync(); // requête protégée -> doit porter le Bearer

        Assert.NotNull(lastRequest);
        Assert.Equal("Bearer", lastRequest!.Headers.Authorization?.Scheme);
        Assert.Equal("fake-jwt", lastRequest.Headers.Authorization?.Parameter);
    }
}