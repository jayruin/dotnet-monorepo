using Hashing;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using umm.Library;
using umm.Vendors.Abstractions;
using Utils;

namespace umm.HashCache;

public static class HashCacheExtensions
{
    extension(IHashCache hashCache)
    {
        public async Task AddOrUpdateCacheAsync(IMediaVendor mediaVendor, IAsyncEnumerable<MediaEntry> entries, IMultiHashProvider multiHashProvider, CancellationToken cancellationToken = default)
        {
            if (multiHashProvider.SupportedHashFunctionNames.Count == 0) return;
            await foreach (MediaEntry entry in entries.ConfigureAwait(false))
            {
                await hashCache.AddOrUpdateCacheAsync(mediaVendor, entry, multiHashProvider, cancellationToken).ConfigureAwait(false);
            }
        }

        public async Task AddOrUpdateCacheAsync(IMediaVendor mediaVendor, IEnumerable<MediaEntry> entries, IMultiHashProvider multiHashProvider, CancellationToken cancellationToken = default)
        {
            if (multiHashProvider.SupportedHashFunctionNames.Count == 0) return;
            foreach (MediaEntry entry in entries)
            {
                await hashCache.AddOrUpdateCacheAsync(mediaVendor, entry, multiHashProvider, cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task AddOrUpdateCacheAsync(IMediaVendor mediaVendor, MediaEntry entry, IMultiHashProvider multiHashProvider, CancellationToken cancellationToken = default)
        {
            foreach (MediaExportTarget exportTarget in entry.ExportTargets)
            {
                if (!exportTarget.SupportsFile
                    || !await hashCache.CanHandleAsync(mediaVendor.VendorId, exportTarget.MediaType, cancellationToken).ConfigureAwait(false))
                {
                    continue;
                }
                Stream readStream = Stream.FromWriteFunction(
                    (s, ct) => mediaVendor.ExportAsync(entry.Id.ContentId, entry.Id.PartId, exportTarget.ExportId, s, ct),
                    cancellationToken);
                ImmutableSortedDictionary<string, string> hashes;
                await using (readStream.ConfigureAwait(false))
                {
                    hashes = await multiHashProvider.ComputeHashesAsync(readStream, cancellationToken).ConfigureAwait(false);
                }
                await hashCache.SetHashesAsync(entry.Id, exportTarget.ExportId, hashes, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
