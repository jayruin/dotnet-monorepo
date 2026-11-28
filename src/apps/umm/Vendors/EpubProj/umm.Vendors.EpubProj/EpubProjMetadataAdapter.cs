using EpubProj;
using System.Collections.Immutable;
using System.Linq;
using umm.Library;
using umm.Vendors.Common;

namespace umm.Vendors.EpubProj;

internal sealed class EpubProjMetadataAdapter : ISearchableMetadata, IUniversalizableMediaMetadata
{
    private readonly IEpubProjectMetadata _epubProjectMetadata;

    public EpubProjMetadataAdapter(IEpubProjectMetadata epubProjectMetadata)
    {
        _epubProjectMetadata = epubProjectMetadata;
    }

    public ImmutableArray<MetadataSearchField> GetSearchFields() => [
        new([CommonSearchFieldNames.Identifier], [_epubProjectMetadata.Identifier], true),
        new([CommonSearchFieldNames.Title], [_epubProjectMetadata.Title], false),
        new([CommonSearchFieldNames.Creator], [.._epubProjectMetadata.Creators.Select(c => c.Name)], false),
        new([CommonSearchFieldNames.Description], [_epubProjectMetadata.Description], false),
        new([CommonSearchFieldNames.Series], [_epubProjectMetadata.Series?.Name], false),
        new([CommonSearchFieldNames.Isbn], [GetIsbn()?.Value], true),
    ];

    public UniversalMediaMetadata Universalize()
    {
        string title = _epubProjectMetadata.Title;
        ImmutableArray<string> creators = _epubProjectMetadata.Creators
            .Select(c => c.Roles.Length > 0
                ? $"{c.Name} ({string.Join(", ", c.Roles)})"
                : c.Name)
            .ToImmutableArray();
        string? description = _epubProjectMetadata.Description;
        return new(title, creators, description, [GetIsbn()?.ToFullString()]);
    }

    private IsbnIdentifier? GetIsbn() => IsbnIdentifier.Parse(_epubProjectMetadata.Identifier);
}
