using System.Collections.Frozen;

namespace umm.HashCache;

public sealed class HashCacheVendorOverrideOptions
{
    public required FrozenSet<string> MediaTypes { get; init; }
}
