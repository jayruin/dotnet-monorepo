using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json.Serialization;

namespace umm.Library;

public sealed class UniversalMediaMetadata
{
    public UniversalMediaMetadata(string title, IEnumerable<string?>? creators, string? description, IEnumerable<string?>? identifiers)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title;
        Creators = [.. (creators ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).OfType<string>().Distinct()];
        Description = description ?? string.Empty;
        Identifiers = [.. (identifiers ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).OfType<string>().Distinct()];
    }

    [JsonConstructor]
    private UniversalMediaMetadata(string title, ImmutableArray<string> creators, string description, ImmutableArray<string> identifiers)
    {
        Title = title;
        Creators = creators;
        Description = description;
        Identifiers = identifiers;
    }

    public string Title { get; }
    public ImmutableArray<string> Creators { get; }
    public string Description { get; }
    public ImmutableArray<string> Identifiers { get; }

    public UniversalMediaMetadata With(string? title = null, IEnumerable<string?>? creators = null, string? description = null, IEnumerable<string?>? identifiers = null)
        => new(title ?? Title, creators ?? Creators, description ?? Description, identifiers ?? Identifiers);
}
