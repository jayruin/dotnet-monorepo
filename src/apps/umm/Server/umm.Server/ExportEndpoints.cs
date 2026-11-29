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
    public static string GetFileExportUrl(MediaFullId id, string exportId)
        => GetExportUrl(id, exportId, "file");

    public static string GetDirectoryZipExportUrl(MediaFullId id, string exportId)
        => GetExportUrl(id, exportId, "directory/zip");

    private static string GetExportUrl(MediaFullId id, string exportId, string subPath)
        => id.PartId.Length > 0
            ? $"/export/{subPath}/{exportId}/{id.VendorId}/{id.ContentId}/{id.PartId}"
            : $"/export/{subPath}/{exportId}/{id.VendorId}/{id.ContentId}";

    public static void MapExportEndpoints(this IEndpointRouteBuilder builder)
    {
        builder.MapMethods("/export/file/{exportId}/{vendorId}/{contentId}/{partId?}", [HttpMethods.Get, HttpMethods.Head], ExportFileAsync);
        builder.MapMethods("/export/directory/zip/{exportId}/{vendorId}/{contentId}/{partId?}", [HttpMethods.Get, HttpMethods.Head], ExportDirectoryAsZipAsync);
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

    private static async Task<IResult> ExportDirectoryAsZipAsync(IMediaCatalog catalog, IMediaTypeFileExtensionsMapping mediaTypeFileExtensionsMapping,
        string exportId, string vendorId, string contentId, string partId = "",
        CancellationToken cancellationToken = default)
    {
        MediaFullId id = new(vendorId, contentId, partId);
        MediaExportTarget? mediaExportTarget = await catalog.GetMediaExportTargetAsync(id, exportId, cancellationToken).ConfigureAwait(false);
        if (mediaExportTarget is null || !mediaExportTarget.SupportsDirectory)
        {
            return TypedResults.NotFound();
        }
        string mediaType = MediaType.Application.Zip;
        string extension = mediaTypeFileExtensionsMapping.GetFileExtension(mediaType, "");
        string name = id.ToCombinedString();
        return TypedResults.Stream(
            stream => catalog.ExportDirectoryAsZipFileAsync(id, exportId, stream, cancellationToken),
            mediaType,
            $"{name}{extension}");
    }
}
