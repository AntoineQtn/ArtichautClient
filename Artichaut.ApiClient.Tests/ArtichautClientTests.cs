using Artichaut.ApiClient.Models;
using Xunit;

namespace Artichaut.ApiClient.Tests;

public class ArtichautClientTests
{
  private static HttpClient HttpWith(FakeHttpMessageHandler handler) 
    => new(handler) { BaseAddress = new Uri("http://localhost") };

  [Fact]
  public async Task LoginAsync_ValidResponse_AuthentificateClient()
  {
    var handler = new FakeHttpMessageHandler("""{"success":true, "token":"fake-jwt"}""");
    var client = new ArtichautClient(HttpWith(handler));
    
    bool ok = await client.LoginAsync("toto", "toto");
    
    Assert.True(ok);
    Assert.True(client.IsAuthenticated);
  }

  [Fact]
  public async Task GetAvailableRoomTypesAsync_DeserializeRooms()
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
  public async Task CreateBookingAsync_UnauthenticatedRaiseError()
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
  public async Task CreateBookingAsync_ReturnBookingAfterLogin()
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