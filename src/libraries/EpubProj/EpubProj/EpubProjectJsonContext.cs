using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EpubProj;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    UseStringEnumConverter = true,
    WriteIndented = true)]
[JsonSerializable(typeof(MutableMetadata))]
[JsonSerializable(typeof(List<MutableNavItem>))]
public sealed partial class EpubProjectJsonContext : JsonSerializerContext
{
}
