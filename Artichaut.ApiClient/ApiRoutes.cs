namespace Artichaut.ApiClient;

/// <summary>
/// Chemins des endpoints de l'API, centralisés pour éviter les chaînes magiques dispersées.
/// </summary>
internal static class ApiRoutes
{
    public const string Login = "/api/auth/login";
    public const string Register = "/api/auth/register";
    public const string CurrentUser = "/api/user/me";
    public const string RoomTypes = "/api/room-type";
    public const string Booking = "/api/booking";

    /// <summary>Chemin d'un type de chambre par nom, le nom étant encodé pour l'URL.</summary>
    public static string RoomTypeByName(string name) => $"/api/room-type/{Uri.EscapeDataString(name)}";
}