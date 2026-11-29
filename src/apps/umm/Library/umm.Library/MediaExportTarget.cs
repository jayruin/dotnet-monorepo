using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;

namespace umm.Library;

public sealed class MediaExportTarget
{
    public required string ExportId { get; init; }
    public required string? MediaType { get; init; }
    public required bool SupportsDirectory { get; init; }
    public required ImmutableSortedSet<MediaFormat> MediaFormats { get; init; }

    [MemberNotNullWhen(true, nameof(MediaType))]
    public bool SupportsFile => !string.IsNullOrWhiteSpace(MediaType);
}
