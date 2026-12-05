using System.Text.Json.Serialization;
using ApplicationMesApi.Serialization;

namespace ApplicationMesApi.Models.Enums;

[JsonConverter(typeof(WipStatusJsonConverter))]
public enum WipStatus
{
    InProcess,
    OnHold,
    Completed
}
