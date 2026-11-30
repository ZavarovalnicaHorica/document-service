// DocumentService.Logic/Messaging/JsonDefaults.cs
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DocumentService.Logic.Messaging;

public static class JsonDefaults
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}