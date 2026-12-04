using EpubProj;
using System.Collections.Immutable;
using System.Linq;
using umm.Library;
using umm.Vendors.Common;

namespace umm.Vendors.EpubProj;

internal sealed class EpubProjMetadataAdapter : ISearchableMetadata
{
    private readonly IEpubProjectMetadata _epubProjectMetadata;

    public EpubProjMetadataAdapter(IEpubProjectMetadata epubProjectMetadata)
    {
        _epubProjectMetadata = epubProjectMetadata;
    }

    public ImmutableArray<MetadataSearchField> GetSearchFields() => [
        CommonSearchFields.Identifier(_epubProjectMetadata.Identifier),
        CommonSearchFields.Title(_epubProjectMetadata.Title),
        CommonSearchFields.Creator([.._epubProjectMetadata.Creators.Select(c => c.Name)]),
        CommonSearchFields.Description(_epubProjectMetadata.Description),
        CommonSearchFields.Series(_epubProjectMetadata.Series?.Name),
        CommonSearchFields.Language(_epubProjectMetadata.Languages),
        CommonSearchFields.Isbn(GetIsbn()?.Value),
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
