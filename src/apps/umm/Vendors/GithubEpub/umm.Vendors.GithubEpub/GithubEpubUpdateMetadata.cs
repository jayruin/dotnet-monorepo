using GithubApi.Models;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using umm.Library;
using umm.Storages.Metadata;
using umm.Vendors.Common;
using Utils;

namespace umm.Vendors.GithubEpub;

internal sealed class GithubEpubUpdateMetadata : ISerializableMetadata<GithubEpubUpdateMetadata>,
    ISearchableMetadata,
    IUpdatableMetadata<GithubEpubUpdateMetadata>
{
    private static GithubEpubJsonContext JsonContext => GithubEpubJsonContext.Default;

    public required string ContentId { get; init; }
    public required Release Release { get; init; }
    public required ReleaseAsset ReleaseAsset { get; init; }

    [JsonIgnore]
    public string? LastUpdated => ReleaseAsset.UpdatedAt;

    public static async Task<GithubEpubUpdateMetadata> FromJsonAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        return await JsonSerializer.DeserializeAsync(stream, JsonContext.GithubEpubUpdateMetadata, cancellationToken).ConfigureAwait(false)
            ?? throw new JsonException();
    }

    public Task ToJsonAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        return JsonSerializer.SerializeAsync(stream, this, JsonContext.GithubEpubUpdateMetadata, cancellationToken);
    }

    public IReadOnlyCollection<MetadataPropertyChange> GetChanges(GithubEpubUpdateMetadata other)
        => MetadataPropertyDiff.DiffJsonNodes(other, this, JsonContext.GithubEpubUpdateMetadata);

    public ImmutableArray<MetadataSearchField> GetSearchFields()
        => [];

    public UniversalMediaMetadata Universalize()
    {
        string title = ReleaseAsset.Name;
        ImmutableArray<string> creators = [Release.Author.Login, ReleaseAsset.Uploader.Login];
        string? description = Release.Body;
        return new(title, creators, description, []);
    }

    public bool IsNewerThan(GithubEpubUpdateMetadata other)
    {
        if (string.IsNullOrWhiteSpace(LastUpdated)) return false;
        if (string.IsNullOrWhiteSpace(other.LastUpdated)) return true;
        return LastUpdated.ToDateTimeOffset() > other.LastUpdated.ToDateTimeOffset();
    }
}
