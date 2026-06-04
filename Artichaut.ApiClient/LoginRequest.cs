namespace Artichaut.ApiClient.Models;

/// <summary>
/// Body sérialisé en json de la requête envoyé à POST /api/auth/login 
/// </summary>
/// <param name="Username"></param>
/// <param name="Password"></param>
public record LoginRequest(string Username, string Password);