namespace Artichaut.ApiClient.Models;

public record Address
{
    public int StreetNum { get; init; }
 
    public string StreetName { get; init; } = "";
 
    public string Spec { get; init; } = "";
 
    public int ZipCode { get; init; }
 
    public string City { get; init; } = "";
    public string Country { get; init; } = "";
 
    /// <summary>
    /// Adresse professionnelle. Le champ Java 'isProfessional' (Lombok) est exposé par Jackson
    /// sous le nom JSON 'professional' — d'où le nom 'Professional' ici (et non 'IsProfessional').
    /// </summary>
    public bool Professional { get; init; }
}