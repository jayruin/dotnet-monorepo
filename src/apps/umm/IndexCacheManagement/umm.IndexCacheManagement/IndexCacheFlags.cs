using System;

namespace umm.IndexCacheManagement;

[Flags]
public enum IndexCacheFlags
{
    None = 0,
    ExportCache = 1 << 0,
    HashCache = 1 << 1,
    SearchIndex = 1 << 2,
}
