using System.Text.Json;
using System.Text.Json.Serialization;

namespace jcdcdev.Umbraco.ReadingTime.Core.PropertyEditors;

public class StringArrayOrSingleJsonConverter : JsonConverter<string[]>
{
    public override string[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                return Array.Empty<string>();
            case JsonTokenType.String:
                var value = reader.GetString();
                return string.IsNullOrEmpty(value) ? Array.Empty<string>() : [value];
            case JsonTokenType.StartArray:
                var values = new List<string>();
                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndArray)
                    {
                        return values.ToArray();
                    }

                    if (reader.TokenType != JsonTokenType.String)
                    {
                        throw new JsonException($"Unexpected token {reader.TokenType} when reading string array.");
                    }

                    var item = reader.GetString();
                    if (!string.IsNullOrEmpty(item))
                    {
                        values.Add(item);
                    }
                }

                throw new JsonException("Unexpected end when reading string array.");
            default:
                throw new JsonException($"Unexpected token {reader.TokenType} when reading string array.");
        }
    }

    public override void Write(Utf8JsonWriter writer, string[] value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var item in value)
        {
            writer.WriteStringValue(item);
        }

        writer.WriteEndArray();
    }
}
