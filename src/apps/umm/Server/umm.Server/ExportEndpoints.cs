using MediaTypes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Threading;
using System.Threading.Tasks;
using umm.Catalog;
using umm.Library;

namespace umm.Server;

public static class ExportEndpoints
{
    public static string GetExportUrl(MediaFullId id, string exportId)
        => id.PartId.Length > 0
            ? $"/export/file/{exportId}/{id.VendorId}/{id.ContentId}/{id.PartId}"
            : $"/export/file/{exportId}/{id.VendorId}/{id.ContentId}";

    public static void MapExportEndpoints(this IEndpointRouteBuilder builder)
    {
        builder.MapMethods("/export/file/{exportId}/{vendorId}/{contentId}/{partId?}", [HttpMethods.Get, HttpMethods.Head], ExportFileAsync);
    }

    private static async Task<IResult> ExportFileAsync(IMediaCatalog catalog, IMediaTypeFileExtensionsMapping mediaTypeFileExtensionsMapping,
        string exportId, string vendorId, string contentId, string partId = "",
        CancellationToken cancellationToken = default)
    {
        MediaFullId id = new(vendorId, contentId, partId);
        MediaExportTarget? mediaExportTarget = await catalog.GetMediaExportTargetAsync(id, exportId, cancellationToken).ConfigureAwait(false);
        if (mediaExportTarget is null || !mediaExportTarget.SupportsFile)
        {
            return TypedResults.NotFound();
        }
        string mediaType = mediaExportTarget.MediaType;
        string extension = mediaTypeFileExtensionsMapping.GetFileExtension(mediaType, "");
        string name = id.ToCombinedString();
        return TypedResults.Stream(
            stream => catalog.ExportAsync(id, exportId, stream, cancellationToken),
            mediaType,
            $"{name}{extension}");
    }
}
