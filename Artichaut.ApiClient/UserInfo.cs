using System.Text.Json.Serialization;
using Artichaut.ApiClient.Json;

namespace Artichaut.ApiClient.Models;

public record UserInfo
{
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";
    
    public string Mail { get; init; } = "";
    
    
    [JsonConverter(typeof(FlexibleDateOnlyConverter))]

    public DateOnly Birthday { get; init; }
    
    public string PhoneNumber { get; init; } = "";
    
    public bool Newsletter { get; init; }
}