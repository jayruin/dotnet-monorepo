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
            .Where((id, ct) => new ValueTask<bool>(ContainsMetadataAsync(id.ContentId, ct)))
            .Select(id => id.ContentId);

    public Task<bool> ContainsMetadataAsync(string contentId, CancellationToken cancellationToken)
        => VendorContext.MetadataStorage.ContainsAsync(new(VendorContext.VendorId, contentId), _metadataKey, cancellationToken);

    public async Task<SearchableMetadataWithFallbacks> GetMetadataAsync(string contentId, CancellationToken cancellationToken)
    {
        TMetadata metadata = await VendorContext.MetadataStorage.GetAsync<TMetadata>(new(VendorContext.VendorId, contentId), _metadataKey, cancellationToken).ConfigureAwait(false);
        EpubMetadataAdapter epubMetadata = new(await _epubHandler.GetEpubMetadataAsync(contentId, cancellationToken).ConfigureAwait(false), new(VendorContext.VendorId, contentId));
        return _isMetadataFallback
            ? new(epubMetadata, metadata)
            : new(metadata, epubMetadata);
    }

    public IAsyncEnumerable<MediaExportTarget> EnumerateExportTargetsAsync(string contentId, string partId, CancellationToken cancellationToken)
        => _epubHandler.EnumerateExportTargetsAsync(contentId, partId, cancellationToken);

    public Task<ImmutableSortedSet<string>> GetTagsAsync(string contentId, CancellationToken cancellationToken)
        => VendorContext.TagsStorage.GetAsync(new(VendorContext.VendorId, contentId), cancellationToken);

    public Task<ImmutableArray<string>> GetUrlsAsync(SearchableMetadataWithFallbacks metadata, CancellationToken cancellationToken)
        => _urlsStrategy.GetUrlsAsync(metadata.Metadatas.OfType<TMetadata>().Single(), cancellationToken);
}
