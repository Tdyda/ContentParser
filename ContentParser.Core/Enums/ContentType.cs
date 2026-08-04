using System.Text.Json.Serialization;

namespace ContentParser.Core.Enums;

public enum ContentType
{
    [JsonStringEnumMemberName("CSV")] Csv,

    [JsonStringEnumMemberName("INTERNAL_JSON")]
    InternalJson
}