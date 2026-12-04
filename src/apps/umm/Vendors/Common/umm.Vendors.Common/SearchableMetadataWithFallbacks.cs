using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using umm.Library;

namespace umm.Vendors.Common;

public sealed class SearchableMetadataWithFallbacks : ISearchableMetadata
{
    public SearchableMetadataWithFallbacks(params IEnumerable<ISearchableMetadata> metadatas)
    {
        Metadatas = [.. metadatas];
        if (Metadatas.Length < 2)
        {
            throw new ArgumentException("Must have at least 2 metadatas.", nameof(metadatas));
        }
    }

    public ImmutableArray<ISearchableMetadata> Metadatas { get; }

    public ImmutableArray<MetadataSearchField> GetSearchFields()
    {
        ImmutableArray<MetadataSearchField>.Builder builder = ImmutableArray.CreateBuilder<MetadataSearchField>();
        foreach (ISearchableMetadata metadata in Metadatas)
        {
            ImmutableArray<MetadataSearchField> searchFields = metadata.GetSearchFields();
            foreach (MetadataSearchField searchField in searchFields)
            {
                MetadataSearchField? existingSearchField = builder
                    .FirstOrDefault(sf => sf.Aliases.Intersect(searchField.Aliases, StringComparer.OrdinalIgnoreCase).Any());
                if (existingSearchField is null)
                {
                    builder.Add(searchField);
                }
                else if (existingSearchField.Values.Length == 0 && searchField.Values.Length > 0)
                {
                    builder.Remove(existingSearchField);
                    builder.Add(new(existingSearchField.Aliases, searchField.Values, existingSearchField.ExactMatch));
                }
            }
        }
        return builder.ToImmutable();
    }

    public UniversalMediaMetadata Universalize()
    {
        ImmutableArray<UniversalMediaMetadata> universalMetadatas = [.. Metadatas.Select(m => m.Universalize())];
        string title = universalMetadatas
            .Select(m => m.Title)
            .FirstOrDefault(t => !string.IsNullOrWhiteSpace(t))
            ?? string.Empty;
        ImmutableArray<string> creators = universalMetadatas
            .Select(m => m.Creators)
            .FirstOrDefault(c => !c.IsEmpty);
        if (creators.IsDefault)
        {
            creators = [];
        }
        string description = universalMetadatas
            .Select(m => m.Description)
            .FirstOrDefault(d => !string.IsNullOrWhiteSpace(d))
            ?? string.Empty;
        ImmutableArray<string> identifiers = universalMetadatas
            .Select(m => m.Identifiers)
            .FirstOrDefault(c => !c.IsEmpty);
        if (identifiers.IsDefault)
        {
            identifiers = [];
        }
        return new(title, creators, description, identifiers);
    }
}
