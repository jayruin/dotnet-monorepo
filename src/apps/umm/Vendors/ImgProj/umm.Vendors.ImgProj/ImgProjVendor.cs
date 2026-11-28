using FileStorage;
using ImgProj;
using ImgProj.Covers;
using ImgProj.Exporting;
using ImgProj.Loading;
using MediaTypes;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using umm.Library;
using umm.Storages.Blob;
using umm.Storages.Metadata;
using umm.Storages.Tags;
using umm.Storages.Urls;
using umm.Vendors.Abstractions;
using umm.Vendors.Common;

namespace umm.Vendors.ImgProj;

public sealed class ImgProjVendor : IMediaVendor
{
    private readonly IMetadataStorage _metadataStorage;
    private readonly IBlobStorage _blobStorage;
    private readonly ITagsStorage _tagsStorage;
    private readonly IUrlsStorage _urlsStorage;
    private readonly ILogger<ImgProjVendor> _logger;
    private readonly IImgProjectLoader _projectLoader;
    private readonly ICoverResolver _coverResolver;
    private readonly ImmutableArray<IExporter> _exporters;
    private readonly ImmutableArray<IDirectoryExporter> _directoryExporters;

    public ImgProjVendor(IMetadataStorage metadataStorage, IBlobStorage blobStorage, ITagsStorage tagsStorage, IUrlsStorage urlsStorage,
        IImgProjectLoader projectLoader, ICoverResolver coverResolver,
        IEnumerable<IExporter> exporters, IEnumerable<IDirectoryExporter> directoryExporters,
        ILogger<ImgProjVendor> logger)
    {
        _metadataStorage = metadataStorage;
        _blobStorage = blobStorage;
        _tagsStorage = tagsStorage;
        _urlsStorage = urlsStorage;
        _logger = logger;
        _projectLoader = projectLoader;
        _coverResolver = coverResolver;
        _exporters = [.. exporters];
        _directoryExporters = [.. directoryExporters];
    }

    public const string Id = "imgproj";

    private const string Epub3ExportId = "epub3";
    private const string CbzExportId = "cbz";
    private const string JpgExportId = "jpg";
    private const string PngExportId = "png";
    private const string WebpExportId = "webp";

    public string VendorId => Id;

    public async IAsyncEnumerable<SearchableMediaEntry> EnumerateAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await foreach ((string vendorId, string contentId) in _metadataStorage.EnumerateContentAsync(cancellationToken).ConfigureAwait(false))
        {
            if (vendorId != VendorId) continue;

            await foreach (SearchableMediaEntry entry in EnumerateEntriesAsync(contentId, cancellationToken).ConfigureAwait(false))
            {
                yield return entry;
            }
        }
    }

    public IAsyncEnumerable<SearchableMediaEntry> EnumerateAsync(string contentId, CancellationToken cancellationToken = default)
        => EnumerateEntriesAsync(contentId, cancellationToken);

    public Task<SearchableMediaEntry?> GetEntryAsync(string contentId, string partId, CancellationToken cancellationToken = default)
        => EnumerateEntriesAsync(contentId, cancellationToken)
            .FirstOrDefaultAsync(e => e.MediaEntry.Id.PartId == partId, cancellationToken)
            .AsTask();

    public async Task ExportAsync(string contentId, string partId, string exportId, Stream stream, CancellationToken cancellationToken = default)
    {
        MediaFullId id = new(VendorId, contentId, partId);
        IDirectory projectDirectory = await _blobStorage.GetStorageContainerAsync(id.ToMainId(), cancellationToken).ConfigureAwait(false);
        IImgProject project = await _projectLoader.LoadFromDirectoryAsync(projectDirectory, cancellationToken).ConfigureAwait(false);
        ImgProjPartIdComponents partIdComponents = new(partId);
        IExporter? exporter = GetExporter(exportId);
        if (exporter is not null)
        {
            _logger.LogExportingFile(VendorId, contentId, partId, exportId);
            await exporter.ExportAsync(project, stream, partIdComponents.Coordinates, partIdComponents.Version, cancellationToken).ConfigureAwait(false);
            return;
        }
        throw new InvalidOperationException($"{VendorId} - Unsupported ExportId {exportId} for file export.");
    }
    public async Task ExportAsync(string contentId, string partId, string exportId, IDirectory directory, CancellationToken cancellationToken = default)
    {
        MediaFullId id = new(VendorId, contentId, partId);
        IDirectory projectDirectory = await _blobStorage.GetStorageContainerAsync(id.ToMainId(), cancellationToken).ConfigureAwait(false);
        IImgProject project = await _projectLoader.LoadFromDirectoryAsync(projectDirectory, cancellationToken).ConfigureAwait(false);
        ImgProjPartIdComponents partIdComponents = new(partId);
        IDirectoryExporter? exporter = GetDirectoryExporter(exportId);
        if (exporter is not null)
        {
            _logger.LogExportingDirectory(VendorId, contentId, partId, exportId);
            await exporter.ExportAsync(project, directory, partIdComponents.Coordinates, partIdComponents.Version, cancellationToken).ConfigureAwait(false);
            return;
        }
        throw new InvalidOperationException($"{VendorId} - Unsupported ExportId {exportId} for directory export.");
    }

    public IAsyncEnumerable<string> UpdateContentAsync(SearchTerm searchTerm, bool force, CancellationToken cancellationToken = default)
        => AsyncEnumerable.Empty<string>();

    private async IAsyncEnumerable<SearchableMediaEntry> EnumerateEntriesAsync(string contentId, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        MediaMainId mediaPartId = new(VendorId, contentId);
        if (!await ContainsAsync(contentId, cancellationToken).ConfigureAwait(false)) yield break;
        IDirectory projectDirectory = await _blobStorage.GetStorageContainerAsync(mediaPartId, cancellationToken).ConfigureAwait(false);
        IImgProject project = await _projectLoader.LoadFromDirectoryAsync(projectDirectory, cancellationToken).ConfigureAwait(false);
        ImmutableArray<MediaExportTarget> exportTargets = GetExportTargets();
        ImmutableSortedSet<string> tags = await GetTagsAsync(contentId, cancellationToken).ConfigureAwait(false);
        ImmutableArray<string> urls = await GetUrlsAsync(contentId, cancellationToken).ConfigureAwait(false);
        yield return GetSearchableMediaEntry(
            project.MetadataVersions[project.MainVersion], mediaPartId.ToFullId(), [],
            exportTargets, tags, urls);
        Stack<(IImgProject, ImmutableArray<int>)> stack = [];
        stack.Push((project, []));
        while (stack.Count > 0)
        {
            (IImgProject currentProject, ImmutableArray<int> currentCoordinates) = stack.Pop();
            foreach (string version in currentProject.MetadataVersions.Keys)
            {
                string partId = new ImgProjPartIdComponents(version, currentCoordinates).ToPartIdString();
                MediaFullId mediaFullId = mediaPartId.ToFullId(partId);
                IMetadataVersion metadataVersion = currentProject.MetadataVersions[version];
                yield return GetSearchableMediaEntry(metadataVersion, mediaFullId, currentCoordinates, exportTargets, tags, urls);
            }
            for (int i = 0; i < currentProject.ChildProjects.Count; i++)
            {
                IImgProject childProject = currentProject.ChildProjects[i];
                stack.Push((childProject, currentCoordinates.Add(i + 1)));
            }
        }
    }

    private IExporter? GetExporter(string exportId)
    {
        ExportFormat? exportFormat = exportId switch
        {
            Epub3ExportId => ExportFormat.Epub3,
            CbzExportId => ExportFormat.Cbz,
            JpgExportId => ExportFormat.CoverJpeg,
            PngExportId => ExportFormat.CoverPng,
            WebpExportId => ExportFormat.CoverWebp,
            _ => null,
        };
        return _exporters.FirstOrDefault(e => e.ExportFormat == exportFormat);
    }

    private IDirectoryExporter? GetDirectoryExporter(string exportId)
    {
        ExportFormat? exportFormat = exportId switch
        {
            Epub3ExportId => ExportFormat.Epub3,
            CbzExportId => ExportFormat.Cbz,
            _ => null,
        };
        return _directoryExporters.FirstOrDefault(e => e.ExportFormat == exportFormat);
    }

    private Task<ImmutableSortedSet<string>> GetTagsAsync(string contentId, CancellationToken cancellationToken)
        => _tagsStorage.GetAsync(new(VendorId, contentId), cancellationToken);

    private Task<ImmutableArray<string>> GetUrlsAsync(string contentId, CancellationToken cancellationToken)
        => _urlsStorage.GetAsync(new(VendorId, contentId, string.Empty), cancellationToken);

    private Task<bool> ContainsAsync(string contentId, CancellationToken cancellationToken)
        => _blobStorage.ContainsAsync(new(VendorId, contentId), cancellationToken);

    private static ImmutableArray<MediaExportTarget> GetExportTargets() => [
        new()
        {
            ExportId = Epub3ExportId,
            MediaType = MediaType.Application.Epub_Zip,
            SupportsFile = true,
            SupportsDirectory = true,
            MediaFormats = [MediaFormat.Ebook, MediaFormat.Comic],
        },
        new()
        {
            ExportId = CbzExportId,
            MediaType = MediaType.Application.Vnd.Comicbook_Zip,
            SupportsFile = true,
            SupportsDirectory = true,
            MediaFormats = [MediaFormat.Ebook, MediaFormat.Comic],
        },
        new()
        {
            ExportId = JpgExportId,
            MediaType = MediaType.Image.Jpeg,
            SupportsFile = true,
            SupportsDirectory = false,
            MediaFormats = [MediaFormat.Artwork],
        },
        new()
        {
            ExportId = PngExportId,
            MediaType = MediaType.Image.Png,
            SupportsFile = true,
            SupportsDirectory = false,
            MediaFormats = [MediaFormat.Artwork],
        },
        new()
        {
            ExportId = WebpExportId,
            MediaType = MediaType.Image.Webp,
            SupportsFile = true,
            SupportsDirectory = false,
            MediaFormats = [MediaFormat.Artwork],
        },
    ];

    private static SearchableMediaEntry GetSearchableMediaEntry(
        IMetadataVersion metadataVersion, MediaFullId mediaFullId, ImmutableArray<int> coordinates,
        ImmutableArray<MediaExportTarget> exportTargets, ImmutableSortedSet<string> tags, ImmutableArray<string> urls)
    {
        ImgProjMetadataAdapter metadata = new(metadataVersion);
        return new()
        {
            MediaEntry = new()
            {
                Id = mediaFullId,
                Metadata = metadata.Universalize(),
                ExportTargets = exportTargets,
                Tags = tags,
                Urls = urls,
            },
            MetadataSearchFields = [
                ..metadata.GetSearchFields(),
                ..SharedMetadataSearchFields.GetAllSharedFields(mediaFullId, tags, exportTargets),
                new([nameof(metadataVersion.Version)], [metadataVersion.Version], true),
                new([CommonSearchFieldNames.Depth], [coordinates.Length.ToString()], true),
            ],
        };
    }
}
