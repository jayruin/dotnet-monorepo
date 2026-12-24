using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using umm.Library;
using umm.Storages.Metadata;

namespace umm.Vendors.Common;

internal sealed class EpubHandlerEnumerationStrategy<TMetadata> : ISinglePartSearchEntryEnumerationStrategy<SearchableMetadataWithFallbacks>
    where TMetadata : ISearchableMetadata, ISerializableMetadata<TMetadata>
{
    private readonly EpubHandler _epubHandler;
    private readonly string _metadataKey;
    private readonly IUrlsStrategy<TMetadata> _urlsStrategy;
    private readonly bool _isMetadataFallback;

    public EpubHandlerEnumerationStrategy(MediaVendorContext vendorContext, EpubHandler epubHandler, string metadataKey,
        IUrlsStrategy<TMetadata> urlsStrategy,
        bool isMetadataFallback)
    {
        VendorContext = vendorContext;
        _epubHandler = epubHandler;
        _metadataKey = metadataKey;
        _urlsStrategy = urlsStrategy;
        _isMetadataFallback = isMetadataFallback;
    }

    public MediaVendorContext VendorContext { get; }

    public IAsyncEnumerable<string> EnumerateContentIdsAsync(CancellationToken cancellationToken)
        => VendorContext.MetadataStorage.EnumerateContentAsync(cancellationToken)
            .Where(id => id.VendorId == VendorContext.VendorId)
            .Select(id => id.ContentId);

    public Task<bool> ContainsMetadataAsync(string contentId, CancellationToken cancellationToken)
        => VendorContext.MetadataStorage.ContainsAsync(new(VendorContext.VendorId, contentId), _metadataKey, cancellationToken);

    public async Task<SearchableMetadataWithFallbacks> GetMetadataAsync(string contentId, CancellationToken cancellationToken)
    {
        MediaMainId id = new(VendorContext.VendorId, contentId);
        TMetadata? metadata = await VendorContext.MetadataStorage.ContainsAsync(id, _metadataKey, cancellationToken).ConfigureAwait(false)
            ? await VendorContext.MetadataStorage.GetAsync<TMetadata>(id, _metadataKey, cancellationToken).ConfigureAwait(false)
            : default;
        EpubMetadataAdapter epubMetadata = new(await _epubHandler.GetEpubMetadataAsync(contentId, cancellationToken).ConfigureAwait(false), new(VendorContext.VendorId, contentId));
        if (metadata is null)
        {
            return new(epubMetadata);
        }
        return _isMetadataFallback
            ? new(epubMetadata, metadata)
            : new(metadata, epubMetadata);
    }

    public IAsyncEnumerable<MediaExportTarget> EnumerateExportTargetsAsync(string contentId, string partId, CancellationToken cancellationToken)
        => _epubHandler.EnumerateExportTargetsAsync(contentId, partId, cancellationToken);

    public Task<ImmutableSortedSet<string>> GetTagsAsync(string contentId, CancellationToken cancellationToken)
        => VendorContext.TagsStorage.GetAsync(new(VendorContext.VendorId, contentId), cancellationToken);

    public Task<ImmutableArray<string>> GetUrlsAsync(SearchableMetadataWithFallbacks metadata, CancellationToken cancellationToken)
    {
        TMetadata? mainMetadata = metadata.Metadatas.OfType<TMetadata>().SingleOrDefault();
        return mainMetadata is null
            ? Task.FromResult<ImmutableArray<string>>([])
            : _urlsStrategy.GetUrlsAsync(mainMetadata, cancellationToken);
    }
}
