using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text.Json.Serialization;

namespace umm.Library;

public sealed class MetadataSearchField
{
    public MetadataSearchField(IEnumerable<string?> aliases, IEnumerable<string?> values, bool exactMatch)
    {
        ImmutableArray<string> validAliases = [.. aliases.Where(s => !string.IsNullOrWhiteSpace(s)).OfType<string>().Distinct()];
        if (validAliases.Length == 0)
        {
            throw new ArgumentException("Must have at least 1 alias.", nameof(aliases));
        }
        ImmutableArray<string> validValues = [.. values.Where(s => !string.IsNullOrWhiteSpace(s)).OfType<string>().Distinct()];
        Aliases = validAliases;
        Values = validValues;
        ExactMatch = exactMatch;
    }

    [JsonConstructor]
    private MetadataSearchField(ImmutableArray<string> aliases, ImmutableArray<string> values, bool exactMatch)
    {
        Aliases = aliases;
        Values = values;
        ExactMatch = exactMatch;
    }

    public ImmutableArray<string> Aliases { get; }
    public ImmutableArray<string> Values { get; }
    public bool ExactMatch { get; }
}
