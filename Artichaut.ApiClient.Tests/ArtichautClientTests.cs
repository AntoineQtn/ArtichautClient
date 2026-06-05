using Artichaut.ApiClient.Models;
using Xunit;

namespace Artichaut.ApiClient.Tests;

/// <summary>
/// Tests unitaires de <see cref="ArtichautClient"/>.
/// On valide auth, inscription, profil, lecture des chambres et création de réservation,
/// le tout sans appel réseau réel (faux HttpMessageHandler).
/// </summary>
public class ArtichautClientTests
{
    // BaseAddress quelconque : le faux handler intercepte avant tout réseau.
    private static HttpClient HttpWith(FakeHttpMessageHandler handler)
        => new(handler) { BaseAddress = new Uri("http://localhost") };

    [Fact]
    public async Task LoginAsync_ReponseValide_AuthentifieLeClient()
    {
        var handler = new FakeHttpMessageHandler("""{"success":true,"token":"fake-jwt"}""");
        var client = new ArtichautClient(HttpWith(handler));

        bool ok = await client.LoginAsync("toto", "toto");

        Assert.True(ok);
        Assert.True(client.IsAuthenticated);
    }

    [Fact]
    public async Task RegisterAsync_ReponseValide_RetourneUtilisateurCree()
    {
        const string json = """
            {"id":"11111111-1111-1111-1111-111111111111","username":"nouveau","userInfo":{"firstName":"Jean","lastName":"Test","mail":"jean@test.fr","birthday":"2000-05-15","phoneNumber":"0600000000","newsletter":false},"addresses":[]}
            """;
        var client = new ArtichautClient(HttpWith(new FakeHttpMessageHandler(json)));

        var result = await client.RegisterAsync(new RegisterRequest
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
        Assert.Equal(new DateOnly(2000, 5, 15), result.UserInfo!.Birthday); // birthday round-trip OK
    }

    [Fact]
    public async Task GetCurrentUserAsync_ApresLogin_RetourneLeProfil()
    {
        const string userJson = """
            {"id":"22222222-2222-2222-2222-222222222222","username":"toto","userInfo":{"firstName":"Toto","lastName":"Test","mail":"toto@test.fr","birthday":"1990-01-01","phoneNumber":"0600000000","newsletter":true},"addresses":[]}
            """;

        // login -> token, sinon -> profil.
        var handler = new FakeHttpMessageHandler(req =>
            req.RequestUri!.AbsolutePath.Contains("/api/auth/login")
                ? FakeHttpMessageHandler.JsonOk("""{"success":true,"token":"fake-jwt"}""")
                : FakeHttpMessageHandler.JsonOk(userJson));

        var client = new ArtichautClient(HttpWith(handler));

        await client.LoginAsync("toto", "toto");
        var me = await client.GetCurrentUserAsync();

        Assert.Equal("toto", me.Username);
        Assert.Equal("Toto", me.UserInfo!.FirstName);
        Assert.True(me.UserInfo!.Newsletter);
    }

    [Fact]
    public async Task GetCurrentUserAsync_SansAuthentification_Leve()
    {
        var client = new ArtichautClient(HttpWith(new FakeHttpMessageHandler("{}")));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.GetCurrentUserAsync());
    }

    [Fact]
    public async Task GetAvailableRoomTypesAsync_DeserialiseLesChambres()
    {
        const string json = """
            [{"availables":1,"description":"Suite spacieuse","id":"eeb03bd2-f76c-11f0-8a40-cae624fe90d3","name":"suite","price":280.00,"roomSize":40.00,"total":1}]
            """;
        var client = new ArtichautClient(HttpWith(new FakeHttpMessageHandler(json)));

        var rooms = await client.GetAvailableRoomTypesAsync(
            new DateOnly(2026, 7, 14), new DateOnly(2026, 7, 17));

        Assert.Single(rooms);
        Assert.Equal("suite", rooms[0].Name);
        Assert.Equal(280.00m, rooms[0].Price);
        Assert.Equal(1, rooms[0].Availables); // aurait directement attrapé le bug Available/Availables
    }

    [Fact]
    public async Task GetRoomTypeByNameAsync_RetourneLeType()
    {
        const string json = """
            {"availables":5,"description":"Chambre luxe","id":"eeb03bd2-f76c-11f0-8a40-cae624fe90d3","name":"luxe","price":140.00,"roomSize":25.00,"total":5}
            """;
        var client = new ArtichautClient(HttpWith(new FakeHttpMessageHandler(json)));

        var room = await client.GetRoomTypeByNameAsync("luxe");

        Assert.Equal("luxe", room.Name);
        Assert.Equal(140.00m, room.Price);
        Assert.Equal(5, room.Total);
    }

    [Fact]
    public async Task GetRoomTypeByNameAsync_NomVide_Leve()
    {
        var client = new ArtichautClient(HttpWith(new FakeHttpMessageHandler("{}")));

        await Assert.ThrowsAsync<ArgumentException>(
            () => client.GetRoomTypeByNameAsync("  "));
    }

    [Fact]
    public async Task CreateBookingAsync_SansAuthentification_Leve()
    {
        var client = new ArtichautClient(HttpWith(new FakeHttpMessageHandler("{}")));

        var request = new BookingRequest
        {
            Arrival = new DateTime(2026, 7, 14),
            Departure = new DateTime(2026, 7, 17),
            RoomTypes = [new BookingRoomTypeRequest(Guid.NewGuid(), 2)]
        };

        // La garde défensive doit refuser une réservation non authentifiée.
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.CreateBookingAsync(request));
    }

    [Fact]
    public async Task CreateBookingAsync_ApresLogin_RetourneLaReservation()
    {
        const string bookingJson = """
            {"id":"a2faa161-eb32-4217-abc1-36d017cf0805","arrival":"2026-07-14T00:00:00","departure":"2026-07-17T00:00:00","roomTypes":[],"options":[],"billPaid":false}
            """;

        // Le handler route selon l'URL : /api/auth/login -> token, sinon -> réservation.
        var handler = new FakeHttpMessageHandler(req =>
            req.RequestUri!.AbsolutePath.Contains("/api/auth/login")
                ? FakeHttpMessageHandler.JsonOk("""{"success":true,"token":"fake-jwt"}""")
                : FakeHttpMessageHandler.JsonOk(bookingJson));

        var client = new ArtichautClient(HttpWith(handler));

        await client.LoginAsync("toto", "toto");
        var booking = await client.CreateBookingAsync(new BookingRequest
        {
            Arrival = new DateTime(2026, 7, 14),
            Departure = new DateTime(2026, 7, 17),
            RoomTypes = [new BookingRoomTypeRequest(Guid.NewGuid(), 2)]
        });

        Assert.Equal(Guid.Parse("a2faa161-eb32-4217-abc1-36d017cf0805"), booking.Id);
    }
}