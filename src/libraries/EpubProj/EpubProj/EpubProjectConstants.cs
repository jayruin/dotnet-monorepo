using System.Text;

namespace EpubProj;

public static class EpubProjectConstants
{
    public const string ContentsDirectoryName = "contents";
    public const string GlobalDirectoryName = "_global";
    public const string MetadataFileName = ".metadata.json";
    public const string NavFileName = ".nav.json";
    public const string CoverStem = ".cover";
    public static Encoding TextEncoding => new UTF8Encoding();
}
