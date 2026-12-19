using System.Collections.Frozen;

namespace umm.ExportCache;

public sealed class ExportCacheVendorOverrideOptions
{
    public required FrozenSet<string> MediaTypes { get; init; }
}
