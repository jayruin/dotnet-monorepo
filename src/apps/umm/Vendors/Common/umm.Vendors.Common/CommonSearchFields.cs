using System.Collections.Generic;
using umm.Library;

namespace umm.Vendors.Common;

public static class CommonSearchFields
{
    public static MetadataSearchField Id(params IEnumerable<string?> values)
        => new(["id"], values, true);

    public static MetadataSearchField Identifier(params IEnumerable<string?> values)
        => new(["identifier"], values, true);

    public static MetadataSearchField Title(params IEnumerable<string?> values)
        => new(["title"], values, false);

    public static MetadataSearchField Creator(params IEnumerable<string?> values)
        => new(["creator"], values, false);

    public static MetadataSearchField Description(params IEnumerable<string?> values)
        => new(["description"], values, false);

    public static MetadataSearchField Series(params IEnumerable<string?> values)
        => new(["series"], values, false);

    public static MetadataSearchField Isbn(params IEnumerable<string?> values)
        => new(["isbn"], values, true);

    public static MetadataSearchField Language(params IEnumerable<string?> values)
        => new(["language"], values, true);

    public static MetadataSearchField Subject(params IEnumerable<string?> values)
        => new(["subject"], values, false);

    public static MetadataSearchField Publisher(params IEnumerable<string?> values)
        => new(["publisher"], values, false);

    public static MetadataSearchField Depth(params IEnumerable<string?> values)
        => new(["depth"], values, true);
}
