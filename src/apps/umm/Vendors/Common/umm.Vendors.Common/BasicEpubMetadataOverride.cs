using Epubs;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using umm.Library;
using umm.Storages.Metadata;
using Utils;

namespace umm.Vendors.Common;

public sealed partial class BasicEpubMetadataOverride : ISerializableMetadata<BasicEpubMetadataOverride>,
    ISearchableMetadata
{
    private static BasicEpubMetadataOverrideJsonContext JsonContext => BasicEpubMetadataOverrideJsonContext.Default;

    // System.Text.Json does not support init-only properties with default values
    public string? Identifier { get; set; }
    public string? Title { get; set; }
    public List<EpubCreator>? Creators { get; set; }
    public string? Date { get; set; }
    public string? Description { get; set; }
    public EpubSeries? Series { get; set; }
    public List<string>? Languages { get; set; }
    public List<string>? Subjects { get; set; }
    public List<string>? Publishers { get; set; }
    public EpubDirection? Direction { get; set; }

    public static async Task<BasicEpubMetadataOverride> FromJsonAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        return await JsonSerializer.DeserializeAsync(stream, JsonContext.BasicEpubMetadataOverride, cancellationToken).ConfigureAwait(false)
            ?? throw new JsonException();
    }

    public Task ToJsonAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        return JsonSerializer.SerializeAsync(stream, this, JsonContext.BasicEpubMetadataOverride, cancellationToken);
    }

    public ImmutableArray<MetadataSearchField> GetSearchFields() => [
        CommonSearchFields.Identifier(Identifier),
        CommonSearchFields.Title(Title),
        CommonSearchFields.Creator([..(Creators ?? []).Select(c => c.Name)]),
        CommonSearchFields.Description(Description),
        CommonSearchFields.Series(Series?.Name),
        CommonSearchFields.Language(Languages ?? []),
        CommonSearchFields.Subject(Subjects ?? []),
        CommonSearchFields.Publisher(Publishers ?? []),
        CommonSearchFields.Isbn(GetIsbn()?.Value),
    ];

    public IReadOnlyList<MetadataPropertyChange> WriteTo(IEpubMetadata epubMetadata)
    {
        ImmutableArray<MetadataPropertyChange>.Builder builder = ImmutableArray.CreateBuilder<MetadataPropertyChange>();
        if (!string.IsNullOrWhiteSpace(Identifier))
        {
            builder.Add(new(nameof(Identifier), epubMetadata.Identifier, Identifier));
            epubMetadata.Identifier = Identifier;
        }
        if (!string.IsNullOrWhiteSpace(Title))
        {
            builder.Add(new(nameof(Title), epubMetadata.Title, Title));
            epubMetadata.Title = Title;
        }
        if (Creators is not null && Creators.Count > 0)
        {
            List<EpubCreator> epubMetadataCreators = [.. epubMetadata.Creators];
            for (int i = 0; i < Math.Max(Creators.Count, epubMetadataCreators.Count); i++)
            {
                EpubCreator? creator = i < Creators.Count ? Creators[i] : null;
                EpubCreator? epubMetadataCreator = i < epubMetadataCreators.Count ? epubMetadataCreators[i] : null;
                if (creator?.Name != epubMetadataCreator?.Name)
                {
                    builder.Add(new($"{nameof(Creators)}[{i}].{nameof(EpubCreator.Name)}", epubMetadataCreator?.Name, creator?.Name));
                }
                List<string> creatorRoles = [.. creator?.Roles ?? []];
                List<string> epubMetadataCreatorRoles = [.. epubMetadataCreator?.Roles ?? []];
                for (int j = 0; j < Math.Max(creatorRoles.Count, epubMetadataCreatorRoles.Count); j++)
                {
                    string? creatorRole = j < creatorRoles.Count ? creatorRoles[j] : null;
                    string? epubMetadataCreatorRole = j < epubMetadataCreatorRoles.Count ? epubMetadataCreatorRoles[j] : null;
                    if (creatorRole != epubMetadataCreatorRole)
                    {
                        builder.Add(new($"{nameof(Creators)}[{i}].{nameof(EpubCreator.Roles)}[{j}]", epubMetadataCreatorRole, creatorRole));
                    }
                }
            }
            epubMetadata.Creators = Creators;
        }
        if (Date is not null)
        {
            DateTimeOffset? parsedDate = Date.ToDateTimeOffsetNullable();
            if (parsedDate is DateTimeOffset validParsedDate)
            {
                builder.Add(new(nameof(Date), epubMetadata.Date?.ToString(DateTimeFormatting.Iso8601), validParsedDate.ToString(DateTimeFormatting.Iso8601)));
                epubMetadata.Date = validParsedDate;
            }
        }
        if (!string.IsNullOrWhiteSpace(Description))
        {
            builder.Add(new(nameof(Description), epubMetadata.Description, Description));
            epubMetadata.Description = Description;
        }
        if (Series is not null)
        {
            builder.Add(new(nameof(Series), epubMetadata.Series?.ToString(), Series.ToString()));
            epubMetadata.Series = Series;
        }
        if (Languages is not null)
        {
            List<string> epubMetadataLanguages = [.. epubMetadata.Languages];
            for (int i = 0; i < Math.Max(Languages.Count, epubMetadataLanguages.Count); i++)
            {
                string? language = i < Languages.Count ? Languages[i] : null;
                string? epubMetadataLanguage = i < epubMetadataLanguages.Count ? epubMetadataLanguages[i] : null;
                if (language != epubMetadataLanguage)
                {
                    builder.Add(new($"{nameof(Languages)}[{i}]", epubMetadataLanguage, language));
                }
            }
            epubMetadata.Languages = Languages;
        }
        if (Subjects is not null)
        {
            List<string> epubMetadataSubjects = [.. epubMetadata.Subjects];
            for (int i = 0; i < Math.Max(Subjects.Count, epubMetadataSubjects.Count); i++)
            {
                string? subject = i < Subjects.Count ? Subjects[i] : null;
                string? epubMetadataSubject = i < epubMetadataSubjects.Count ? epubMetadataSubjects[i] : null;
                if (subject != epubMetadataSubject)
                {
                    builder.Add(new($"{nameof(Subjects)}[{i}]", epubMetadataSubject, subject));
                }
            }
            epubMetadata.Subjects = Subjects;
        }
        if (Publishers is not null)
        {
            List<string> epubMetadataPublishers = [.. epubMetadata.Publishers];
            for (int i = 0; i < Math.Max(Publishers.Count, epubMetadataPublishers.Count); i++)
            {
                string? publisher = i < Publishers.Count ? Publishers[i] : null;
                string? epubMetadataPublisher = i < epubMetadataPublishers.Count ? epubMetadataPublishers[i] : null;
                if (publisher != epubMetadataPublisher)
                {
                    builder.Add(new($"{nameof(Publishers)}[{i}]", epubMetadataPublisher, publisher));
                }
            }
            epubMetadata.Publishers = Publishers;
        }
        if (Direction is EpubDirection direction)
        {
            builder.Add(new(nameof(Direction), epubMetadata.Direction?.ToString(), direction.ToString()));
            epubMetadata.Direction = direction;
        }
        return builder.ToImmutable();
    }

    public UniversalMediaMetadata Universalize()
    {
        string title = Title ?? string.Empty;
        ImmutableArray<string> creators = (Creators ?? [])
            .Select(c => c.Name)
            .ToImmutableArray();
        string? description = Description;
        return new(title, creators, description, [GetIsbn()?.ToFullString()]);
    }

    private IsbnIdentifier? GetIsbn() => IsbnIdentifier.Parse(Identifier);

    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true,
        Converters = [typeof(SnakeCaseLowerJsonStringEnumConverter<EpubDirection>)])]
    [JsonSerializable(typeof(BasicEpubMetadataOverride))]
    private sealed partial class BasicEpubMetadataOverrideJsonContext : JsonSerializerContext
    {
    }
}
