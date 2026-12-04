using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NovaStore.DataAccess.Serialization;

public sealed class FlexibleStringJsonConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
            return reader.GetString();

        if (reader.TokenType == JsonTokenType.Number)
            return reader.GetInt64().ToString(CultureInfo.InvariantCulture);

        if (reader.TokenType == JsonTokenType.Null)
            return null;

        throw new JsonException("Expected a string or number.");
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
