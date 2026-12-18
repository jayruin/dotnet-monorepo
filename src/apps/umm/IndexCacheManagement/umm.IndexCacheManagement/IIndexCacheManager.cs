using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace umm.IndexCacheManagement;

public interface IIndexCacheManager
{
    Task RebuildAsync(IEnumerable<string> vendorIds, IndexCacheFlags flags, CancellationToken cancellationToken = default);
    Task UpdateAsync(string vendorId, IEnumerable<string> contentIds, IndexCacheFlags flags, CancellationToken cancellationToken = default);
    Task DeleteAsync(string vendorId, IEnumerable<string> contentIds, IndexCacheFlags flags, CancellationToken cancellationToken = default);
    Task ClearAsync(string vendorId, IndexCacheFlags flags, CancellationToken cancellationToken = default);
}
