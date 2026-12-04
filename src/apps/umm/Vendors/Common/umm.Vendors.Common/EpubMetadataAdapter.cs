using Epubs;
using System.Collections.Immutable;
using System.Linq;
using umm.Library;

namespace umm.Vendors.Common;

public sealed class EpubMetadataAdapter : ISearchableMetadata
{
    private readonly IEpubMetadata _metadata;

    public EpubMetadataAdapter(IEpubMetadata metadata, MediaMainId id)
    {
        _metadata = metadata;
        Id = id;
    }

    public MediaMainId Id { get; }

    public ImmutableArray<MetadataSearchField> GetSearchFields() => [
        CommonSearchFields.Identifier(_metadata.Identifier),
        CommonSearchFields.Title(_metadata.Title),
        CommonSearchFields.Creator([.._metadata.Creators.Select(c => c.Name)]),
        CommonSearchFields.Description(_metadata.Description),
        CommonSearchFields.Series(_metadata.Series?.Name),
        CommonSearchFields.Language(_metadata.Languages),
        CommonSearchFields.Subject(_metadata.Subjects),
        CommonSearchFields.Publisher(_metadata.Publishers),
        CommonSearchFields.Isbn(GetIsbn()?.Value),
    ];

    public UniversalMediaMetadata Universalize()
    {
        string title = _metadata.Title;
        ImmutableArray<string> creators = _metadata.Creators
            .Select(c => c.ToString())
            .ToImmutableArray();
        string? description = _metadata.Description;
        return new(title, creators, description, [GetIsbn()?.ToFullString()]);
    }

    private IsbnIdentifier? GetIsbn() => IsbnIdentifier.Parse(_metadata.Identifier);
}
