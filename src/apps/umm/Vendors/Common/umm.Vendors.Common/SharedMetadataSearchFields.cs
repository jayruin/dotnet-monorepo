using MediaTypes;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using umm.Library;

namespace umm.Vendors.Common;

public static class SharedMetadataSearchFields
{
    public static ImmutableArray<MetadataSearchField> GetAllSharedFields(MediaFullId mediaFullId,
        IReadOnlySet<string> tags, IReadOnlyCollection<MediaExportTarget> exportTargets) =>
    [
        GetTagField(tags),
        ..GetMediaIdFields(mediaFullId),
        ..GetExportTargetFields(exportTargets),
    ];

    public static MetadataSearchField GetTagField(IReadOnlySet<string> tags)
        => new(["tag"], [.. tags], true);

    public static ImmutableArray<MetadataSearchField> GetMediaIdFields(MediaFullId mediaFullId) =>
    [
        GetVendorIdField(mediaFullId.VendorId),
        GetContentIdField(mediaFullId.ContentId),
        GetPartIdField(mediaFullId.PartId),
    ];

    public static MetadataSearchField GetVendorIdField(string vendorId)
        => new([nameof(MediaFullId.VendorId)], [vendorId], true);

    public static MetadataSearchField GetContentIdField(string contentId)
        => new([nameof(MediaFullId.ContentId)], [contentId], true);

    public static MetadataSearchField GetPartIdField(string partId)
        => new([nameof(MediaFullId.PartId)], [partId], true);

    public static ImmutableArray<MetadataSearchField> GetExportTargetFields(IReadOnlyCollection<MediaExportTarget> exportTargets) =>
    [
        new([nameof(MediaFormat)], [.. exportTargets.SelectMany(et => et.MediaFormats).Select(mf => mf.ToString())], true),
        new([nameof(MediaType)], [.. exportTargets.Select(et => et.MediaType)], true),
    ];
}
