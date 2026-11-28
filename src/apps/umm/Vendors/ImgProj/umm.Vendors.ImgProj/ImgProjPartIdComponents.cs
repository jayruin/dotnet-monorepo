using System;
using System.Collections.Immutable;
using System.Linq;

namespace umm.Vendors.ImgProj;

internal sealed class ImgProjPartIdComponents
{
    private const char Separator = '_';
    private const char CoordinatesSeparator = '-';

    public string? Version { get; }
    public ImmutableArray<int> Coordinates { get; }

    public ImgProjPartIdComponents(string partId)
    {
        if (partId.Length == 0)
        {
            Version = null;
            Coordinates = [];
            return;
        }
        string[] parts = partId.Split(Separator);
        if (parts.Length != 2)
        {
            throw new ArgumentException($"Invalid number of parts: {parts.Length}.", nameof(partId));
        }
        Version = parts[0];
        if (string.IsNullOrWhiteSpace(Version))
        {
            throw new ArgumentException($"Version cannot be empty.", nameof(partId));
        }
        Coordinates = parts[^1]
            .Split(CoordinatesSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s, out int coordinate)
                ? coordinate
                : throw new ArgumentException($"{s} is not a coordinate.", nameof(partId)))
            .ToImmutableArray();
    }

    public ImgProjPartIdComponents(string? version, ImmutableArray<int> coordinates)
    {
        Version = version;
        Coordinates = coordinates;
    }

    public string ToPartIdString()
        => $"{Version}{Separator}{string.Join(CoordinatesSeparator, Coordinates)}";
}
