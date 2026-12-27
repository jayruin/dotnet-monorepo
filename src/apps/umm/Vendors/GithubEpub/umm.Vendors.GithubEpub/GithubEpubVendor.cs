using FileStorage;
using GithubApi;
using Images;
using MediaTypes;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using umm.Library;
using umm.Storages.Blob;
using umm.Storages.Metadata;
using umm.Storages.Tags;
using umm.Storages.Urls;
using umm.Vendors.Abstractions;
using umm.Vendors.Common;

namespace umm.Vendors.GithubEpub;

public sealed class GithubEpubVendor : IMediaVendor
{
    private readonly SinglePartSearchEntryEnumerationHandler<EpubMetadataAdapter> _enumerationHandler;
    private readonly UpdateHandler<GithubEpubUpdateMetadata> _updateHandler;
    private readonly EpubHandler _epubHandler;

    public GithubEpubVendor(IMetadataStorage metadataStorage, IBlobStorage blobStorage, ITagsStorage tagsStorage, IUrlsStorage urlsStorage,
        IGithubApiClient apiClient, IImageLoader imageLoader, IMediaTypeFileExtensionsMapping mediaTypeFileExtensionsMapping,
        TimeProvider timeProvider,
        ILogger<GithubEpubVendor> logger)
    {
        MediaVendorContext vendorContext = new()
        {
            VendorId = Id,
            MetadataStorage = metadataStorage,
            BlobStorage = blobStorage,
            TagsStorage = tagsStorage,
            Logger = logger,
        };
        EpubHandler epubHandler = new(new EpubHandlerStrategy(vendorContext, imageLoader, mediaTypeFileExtensionsMapping));
        _enumerationHandler = new(epubHandler.GetEnumerationStrategy(new UrlsStrategy(urlsStorage)));
        _updateHandler = new(new UpdateHandlerStrategy(vendorContext, apiClient, epubHandler, timeProvider));
        _epubHandler = epubHandler;
    }

    public const string Id = "github-epub";

    internal const string MetadataKey = "";
    internal const string RecipeMetadataKey = "recipe";

    public string VendorId => Id;

    public IAsyncEnumerable<SearchableMediaEntry> EnumerateAsync(CancellationToken cancellationToken = default)
        => _enumerationHandler.EnumerateAsync(cancellationToken);

    public IAsyncEnumerable<SearchableMediaEntry> EnumerateAsync(string contentId, CancellationToken cancellationToken = default)
        => _enumerationHandler.EnumerateAsync(contentId, cancellationToken);

    public Task<SearchableMediaEntry?> GetEntryAsync(string contentId, string partId, CancellationToken cancellationToken = default)
        => _enumerationHandler.GetEntryAsync(contentId, partId, cancellationToken);

    public Task ExportAsync(string contentId, string partId, string exportId, Stream stream, CancellationToken cancellationToken = default)
        => _epubHandler.ExportAsync(contentId, partId, exportId, stream, cancellationToken);

    public Task ExportAsync(string contentId, string partId, string exportId, IDirectory directory, CancellationToken cancellationToken = default)
        => _epubHandler.ExportAsync(contentId, partId, exportId, directory, cancellationToken);

    public IAsyncEnumerable<string> UpdateContentAsync(SearchTerm searchTerm, bool force, CancellationToken cancellationToken = default)
        => _updateHandler.UpdateContentAsync(searchTerm, force, cancellationToken);
}
