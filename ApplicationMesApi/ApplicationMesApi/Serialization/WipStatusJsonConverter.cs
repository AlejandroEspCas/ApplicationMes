using System.Text.Json;
using System.Text.Json.Serialization;
using ApplicationMesApi.Models.Enums;

namespace ApplicationMesApi.Serialization;

public sealed class WipStatusJsonConverter : JsonConverter<WipStatus>
{
    public override WipStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected a string status value but found {reader.TokenType}.");
        }

        var value = reader.GetString();
        return value switch
        {
            "In Process" => WipStatus.InProcess,
            "On Hold" => WipStatus.OnHold,
            "Completed" => WipStatus.Completed,
            _ => throw new JsonException($"Invalid status '{value}'. Allowed values: 'In Process', 'On Hold', 'Completed'.")
        };
    }

    public override void Write(Utf8JsonWriter writer, WipStatus value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value switch
        {
            WipStatus.InProcess => "In Process",
            WipStatus.OnHold => "On Hold",
            WipStatus.Completed => "Completed",
            _ => throw new JsonException($"Unsupported status '{value}'.")
        });
    }
}
