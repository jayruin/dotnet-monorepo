using Microsoft.Extensions.Primitives;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using umm.Storages.Metadata;

namespace umm.Vendors.GithubEpub;

internal sealed class GithubEpubRecipe : ISerializableMetadata<GithubEpubRecipe>
{
    private static GithubEpubJsonContext JsonContext => GithubEpubJsonContext.Default;

    public required string Owner { get; init; }
    public required string Repo { get; init; }
    public required StringValues AssetIncludePatterns { get; init; }
    public required StringValues AssetExcludePatterns { get; init; }

    public static async Task<GithubEpubRecipe> FromJsonAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        return await JsonSerializer.DeserializeAsync(stream, JsonContext.GithubEpubRecipe, cancellationToken).ConfigureAwait(false)
            ?? throw new JsonException();
    }

    public Task ToJsonAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        return JsonSerializer.SerializeAsync(stream, this, JsonContext.GithubEpubRecipe, cancellationToken);
    }
}
