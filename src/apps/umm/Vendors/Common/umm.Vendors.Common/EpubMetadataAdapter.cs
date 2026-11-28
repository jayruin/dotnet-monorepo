using Epubs;
using System.Collections.Immutable;
using System.Linq;
using umm.Library;

namespace umm.Vendors.Common;

public sealed class EpubMetadataAdapter : ISearchableMetadata, IUniversalizableMediaMetadata
{
    private readonly IEpubMetadata _metadata;

    public EpubMetadataAdapter(IEpubMetadata metadata, MediaMainId id)
    {
        _metadata = metadata;
        Id = id;
    }

    public MediaMainId Id { get; }

    public ImmutableArray<MetadataSearchField> GetSearchFields() => [
        new([CommonSearchFieldNames.Identifier], [_metadata.Identifier], true),
        new([CommonSearchFieldNames.Title], [_metadata.Title], false),
        new([CommonSearchFieldNames.Creator], [.._metadata.Creators.Select(c => c.Name)], false),
        new([CommonSearchFieldNames.Description], [_metadata.Description], false),
        new([CommonSearchFieldNames.Series], [_metadata.Series?.Name], false),
        new([CommonSearchFieldNames.Isbn], [IsbnIdentifier.Parse(_metadata.Identifier)?.Value], true),
    ];

    public UniversalMediaMetadata Universalize()
    {
        string title = _metadata.Title;
        ImmutableArray<string> creators = _metadata.Creators
            .Select(c => c.ToString())
            .ToImmutableArray();
        string? description = _metadata.Description;
        string? identifier = _metadata.Identifier;
        string? normalizedIdentifier = IsbnIdentifier.Parse(identifier)?.ToFullString();
        return new(title, creators, description, [normalizedIdentifier]);
    }
}
