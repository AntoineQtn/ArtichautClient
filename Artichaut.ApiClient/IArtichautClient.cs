using Artichaut.ApiClient.Models;

namespace Artichaut.ApiClient;

/// <summary>
/// Contrat de communication avec l'api,
/// permet de mocker le client dans les tests
/// </summary>
public interface IArtichautClient
{
   /// <summary>
   /// Indique si un JWT a été obtenu
   /// </summary>
   bool IsAuthenticated { get; }

   /// <summary>
   /// Authentifie l'utilisateur auprès de l'api et mémorise le JWT dans le client'
   /// </summary>
   /// <param name="username"></param>
   /// <param name="password"></param>
   /// <returns></returns>
   Task<bool> LoginAsync(string username, string password);
   
   /// <summary>
   /// Récupère les rooms dispo pour une période donnée
   /// </summary>
   /// <param name="from"></param>
   /// <param name="to"></param>
   /// <returns>liste de rooms, vide si aucune</returns>
   Task<IReadOnlyList<RoomTypeDto>> GetAvailableRoomTypesAsync(DateOnly from, DateOnly to);
   
   Task<BookingResponse> CreateBookingAsync(BookingRequest bookingRequest);
}