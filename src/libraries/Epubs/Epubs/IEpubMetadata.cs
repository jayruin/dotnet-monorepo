using System;
using System.Collections.Generic;

namespace Epubs;

public interface IEpubMetadata
{
    DateTimeOffset? LastModified { get; }
    string Identifier { get; set; }
    string Title { get; set; }
    IEnumerable<EpubCreator> Creators { get; set; }
    DateTimeOffset? Date { get; set; }
    string? Description { get; set; }
    EpubSeries? Series { get; set; }
    IEnumerable<string> Languages { get; set; }
    IEnumerable<string> Subjects { get; set; }
    IEnumerable<string> Publishers { get; set; }
    EpubDirection? Direction { get; set; }
}
