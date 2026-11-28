using ImgProj;
using System.Collections.Immutable;
using System.Linq;
using umm.Library;
using umm.Vendors.Common;

namespace umm.Vendors.ImgProj;

internal sealed class ImgProjMetadataAdapter : ISearchableMetadata, IUniversalizableMediaMetadata
{
    private readonly IMetadataVersion _metadataVersion;

    public ImgProjMetadataAdapter(IMetadataVersion metadataVersion)
    {
        _metadataVersion = metadataVersion;
    }

    private string Title => string.Join(' ', _metadataVersion.TitleParts);

    public ImmutableArray<MetadataSearchField> GetSearchFields() => [
        new([CommonSearchFieldNames.Title], [Title], false),
        new([CommonSearchFieldNames.Creator], [.._metadataVersion.Creators.Keys], false),
        new([CommonSearchFieldNames.Description], [_metadataVersion.Description], false),
    ];

    public UniversalMediaMetadata Universalize()
    {
        string title = Title;
        ImmutableArray<string> creators = _metadataVersion.Creators
            .Select(kvp => kvp.Value.Count > 0
                ? $"{kvp.Key} ({string.Join(", ", kvp.Value)})"
                : kvp.Key)
            .ToImmutableArray(); ;
        string? description = _metadataVersion.Description;
        return new(title, creators, description, []);
    }
}
