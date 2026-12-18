using Hashing;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using umm.ExportCache;
using umm.HashCache;
using umm.Library;
using umm.SearchIndex;
using umm.Vendors.Abstractions;

namespace umm.IndexCacheManagement;

public sealed class IndexCacheManager : IIndexCacheManager
{
    private readonly FrozenDictionary<string, IMediaVendor> _mediaVendors;
    private readonly IExportCache? _exportCache;
    private readonly IHashCache? _hashCache;
    private readonly ISearchIndex? _searchIndex;
    private readonly IMultiHashProvider? _multiHashProvider;

    public IndexCacheManager(IEnumerable<IMediaVendor> mediaVendors,
        IExportCache? exportCache = null, IHashCache? hashCache = null, ISearchIndex? searchIndex = null,
        IMultiHashProvider? multiHashProvider = null)
    {
        _mediaVendors = mediaVendors.ToFrozenDictionary(v => v.VendorId, v => v);
        _exportCache = exportCache;
        _hashCache = hashCache;
        _searchIndex = searchIndex;
        _multiHashProvider = multiHashProvider;
    }

    public async Task RebuildAsync(IEnumerable<string> vendorIds, IndexCacheFlags flags, CancellationToken cancellationToken = default)
    {
        if (flags == IndexCacheFlags.None) return;
        HashSet<string> vendorIdsSet = [.. vendorIds];
        if (vendorIdsSet.Count == 0)
        {
            if (flags.HasFlag(IndexCacheFlags.ExportCache) && _exportCache is not null)
            {
                await _exportCache.ResetAsync(cancellationToken).ConfigureAwait(false);
            }
            if (flags.HasFlag(IndexCacheFlags.HashCache) && _hashCache is not null && _multiHashProvider is not null)
            {
                await _hashCache.ResetAsync(cancellationToken).ConfigureAwait(false);
            }
            if (flags.HasFlag(IndexCacheFlags.SearchIndex) && _searchIndex is not null)
            {
                await _searchIndex.ResetAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        foreach (IMediaVendor mediaVendor in _mediaVendors.Values)
        {
            if (vendorIdsSet.Count > 0 && !vendorIdsSet.Contains(mediaVendor.VendorId)) continue;
            List<SearchableMediaEntry> searchableMediaEntries = await mediaVendor.EnumerateAsync(cancellationToken)
                .ToListAsync(cancellationToken).ConfigureAwait(false);
            if (flags.HasFlag(IndexCacheFlags.ExportCache) && _exportCache is not null)
            {
                if (vendorIdsSet.Count > 0)
                {
                    await _exportCache.ClearAsync(mediaVendor.VendorId, cancellationToken).ConfigureAwait(false);
                }
                await _exportCache.AddOrUpdateCacheAsync(
                    mediaVendor,
                    searchableMediaEntries.Select(e => e.MediaEntry),
                    cancellationToken
                ).ConfigureAwait(false);
            }
            if (flags.HasFlag(IndexCacheFlags.HashCache) && _hashCache is not null && _multiHashProvider is not null)
            {
                if (vendorIdsSet.Count > 0)
                {
                    await _hashCache.ClearAsync(mediaVendor.VendorId, cancellationToken).ConfigureAwait(false);
                }
                await _hashCache.AddOrUpdateCacheAsync(
                    mediaVendor,
                    searchableMediaEntries.Select(e => e.MediaEntry),
                    _multiHashProvider,
                    cancellationToken
                ).ConfigureAwait(false);
            }
            if (flags.HasFlag(IndexCacheFlags.SearchIndex) && _searchIndex is not null)
            {
                if (vendorIdsSet.Count > 0)
                {
                    await _searchIndex.ClearAsync(mediaVendor.VendorId, cancellationToken).ConfigureAwait(false);
                }
                await _searchIndex.AddOrUpdateAsync(
                    searchableMediaEntries,
                    cancellationToken
                ).ConfigureAwait(false);
            }
        }
    }

    public async Task UpdateAsync(string vendorId, IEnumerable<string> contentIds, IndexCacheFlags flags, CancellationToken cancellationToken = default)
    {
        if (flags == IndexCacheFlags.None) return;
        if (!_mediaVendors.TryGetValue(vendorId, out IMediaVendor? mediaVendor)) return;
        List<SearchableMediaEntry> searchableMediaEntries = await contentIds.ToAsyncEnumerable()
            .SelectMany(contentId => mediaVendor.EnumerateAsync(contentId, cancellationToken))
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        if (searchableMediaEntries.Count == 0) return;
        if (flags.HasFlag(IndexCacheFlags.ExportCache) && _exportCache is not null)
        {
            await _exportCache.AddOrUpdateCacheAsync(
                mediaVendor,
                searchableMediaEntries.Select(e => e.MediaEntry),
                cancellationToken
            ).ConfigureAwait(false);
        }
        if (flags.HasFlag(IndexCacheFlags.HashCache) && _hashCache is not null && _multiHashProvider is not null)
        {
            await _hashCache.AddOrUpdateCacheAsync(
                mediaVendor,
                searchableMediaEntries.Select(e => e.MediaEntry),
                _multiHashProvider,
                cancellationToken
            ).ConfigureAwait(false);
        }
        if (flags.HasFlag(IndexCacheFlags.SearchIndex) && _searchIndex is not null)
        {
            await _searchIndex.AddOrUpdateAsync(
                searchableMediaEntries,
                cancellationToken
            ).ConfigureAwait(false);
        }
    }

    public async Task DeleteAsync(string vendorId, IEnumerable<string> contentIds, IndexCacheFlags flags, CancellationToken cancellationToken = default)
    {
        if (flags == IndexCacheFlags.None) return;
        foreach (string contentId in contentIds)
        {
            MediaMainId id = new(vendorId, contentId);
            if (flags.HasFlag(IndexCacheFlags.ExportCache) && _exportCache is not null)
            {
                await _exportCache.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
            }
            if (flags.HasFlag(IndexCacheFlags.HashCache) && _hashCache is not null && _multiHashProvider is not null)
            {
                await _hashCache.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
            }
            if (flags.HasFlag(IndexCacheFlags.SearchIndex) && _searchIndex is not null)
            {
                await _searchIndex.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    public async Task ClearAsync(string vendorId, IndexCacheFlags flags, CancellationToken cancellationToken = default)
    {
        if (flags == IndexCacheFlags.None) return;
        if (flags.HasFlag(IndexCacheFlags.ExportCache) && _exportCache is not null)
        {
            await _exportCache.ClearAsync(vendorId, cancellationToken).ConfigureAwait(false);
        }
        if (flags.HasFlag(IndexCacheFlags.HashCache) && _hashCache is not null && _multiHashProvider is not null)
        {
            await _hashCache.ClearAsync(vendorId, cancellationToken).ConfigureAwait(false);
        }
        if (flags.HasFlag(IndexCacheFlags.SearchIndex) && _searchIndex is not null)
        {
            await _searchIndex.ClearAsync(vendorId, cancellationToken).ConfigureAwait(false);
        }
    }
}
