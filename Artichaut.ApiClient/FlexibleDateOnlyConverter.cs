using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Artichaut.ApiClient.Json;

/// <summary>
/// Convertisseur <see cref="DateOnly"/> tolérant en lecture. L'API renvoie le java.sql.Date
/// 'birthday' dans un format qui n'est pas toujours "yyyy-MM-dd" (souvent un datetime ISO complet,
/// parfois un timestamp). On accepte ces variantes et on ne conserve que la partie date.
/// En écriture, on émet toujours "yyyy-MM-dd" — le format que l'API accepte en entrée.
/// </summary>
public sealed class FlexibleDateOnlyConverter : JsonConverter<DateOnly>
{
    private const string DateFormat = "yyyy-MM-dd";

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Variante timestamp (millisecondes depuis l'epoch).
        if (reader.TokenType == JsonTokenType.Number)
        {
            var ms = reader.GetInt64();
            return DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime);
        }

        var text = reader.GetString();
        if (string.IsNullOrWhiteSpace(text))
            throw new JsonException("Valeur de date vide.");

        // Cas simple "yyyy-MM-dd".
        if (DateOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;

        // Cas datetime ISO complet -> on ne garde que la partie date.
        if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var dt))
            return DateOnly.FromDateTime(dt);

        throw new JsonException($"Format de date non reconnu : '{text}'.");
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(DateFormat, CultureInfo.InvariantCulture));
}