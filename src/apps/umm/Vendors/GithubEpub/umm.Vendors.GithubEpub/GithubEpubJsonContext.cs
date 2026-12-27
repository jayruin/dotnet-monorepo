using System.Text.Json.Serialization;
using Utils;

namespace umm.Vendors.GithubEpub;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    WriteIndented = true,
    UseStringEnumConverter = true,
    Converters = [typeof(StringValuesJsonConverter)])]
[JsonSerializable(typeof(GithubEpubRecipe))]
[JsonSerializable(typeof(GithubEpubUpdateMetadata))]
internal sealed partial class GithubEpubJsonContext : JsonSerializerContext
{
}
