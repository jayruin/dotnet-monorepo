using GithubApi;
using GithubApi.Models;
using Microsoft.Extensions.FileSystemGlobbing;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using umm.Library;
using umm.Vendors.Common;

namespace umm.Vendors.GithubEpub;

internal sealed class UpdateHandlerStrategy : IUpdateHandlerStrategy<GithubEpubUpdateMetadata>
{
    private const string DateTimeOffsetFormat = "yyyy-MM-ddTHH:mm:ssK";

    private readonly IGithubApiClient _apiClient;
    private readonly EpubHandler _epubHandler;
    private readonly TimeProvider _timeProvider;

    public UpdateHandlerStrategy(MediaVendorContext vendorContext, IGithubApiClient apiClient, EpubHandler epubHandler, TimeProvider timeProvider)
    {
        VendorContext = vendorContext;
        _apiClient = apiClient;
        _epubHandler = epubHandler;
        _timeProvider = timeProvider;
    }

    public MediaVendorContext VendorContext { get; }

    public string MetadataKey => GithubEpubVendor.MetadataKey;

    public async IAsyncEnumerable<GithubEpubUpdateMetadata> EnumerateRemoteAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (string contentId in VendorContext.MetadataStorage.EnumerateContentAsync(cancellationToken)
            .Where(t => t.VendorId == VendorContext.VendorId)
            .Select(t => t.ContentId))
        {
            MediaMainId id = new(VendorContext.VendorId, contentId);
            if (!await VendorContext.MetadataStorage.ContainsAsync(id, GithubEpubVendor.RecipeMetadataKey, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }
            GithubEpubRecipe recipe = await VendorContext.MetadataStorage.GetAsync<GithubEpubRecipe>(id, GithubEpubVendor.RecipeMetadataKey, cancellationToken).ConfigureAwait(false);
            Matcher matcher = new(StringComparison.OrdinalIgnoreCase);
            matcher.AddIncludePatterns(recipe.AssetIncludePatterns);
            matcher.AddExcludePatterns(recipe.AssetExcludePatterns);
            Release release = await _apiClient.GetLatestReleaseAsync(recipe.Owner, recipe.Repo, cancellationToken).ConfigureAwait(false);
            ReleaseAsset? releaseAsset = await _apiClient.GetReleaseAssetsAsync(recipe.Owner, recipe.Repo, release.Id, cancellationToken: cancellationToken)
                .FirstOrDefaultAsync(ra => matcher.Match(ra.Label ?? ra.Name).HasMatches, cancellationToken).ConfigureAwait(false);
            if (releaseAsset is null) continue;
            yield return new()
            {
                ContentId = contentId,
                Release = release,
                ReleaseAsset = releaseAsset,
            };
        }
    }

    public Task PerformUpdateAsync(GithubEpubUpdateMetadata remoteMetadata, CancellationToken cancellationToken)
        => CorePerformUpdateAsync(remoteMetadata, null, cancellationToken);

    public async Task<bool> AttemptPerformUpdateAsync(GithubEpubUpdateMetadata remoteMetadata, GithubEpubUpdateMetadata localMetadata, CancellationToken cancellationToken)
    {
        if (!remoteMetadata.IsNewerThan(localMetadata)) return false;
        await CorePerformUpdateAsync(remoteMetadata, localMetadata, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task CorePerformUpdateAsync(GithubEpubUpdateMetadata remoteMetadata, GithubEpubUpdateMetadata? localMetadata, CancellationToken cancellationToken)
    {
        string? lastUpdated = localMetadata?.LastUpdated;
        DateTimeOffset timestamp = !string.IsNullOrWhiteSpace(lastUpdated)
            ? DateTimeOffset.ParseExact(lastUpdated, DateTimeOffsetFormat, CultureInfo.InvariantCulture)
            : _timeProvider.GetUtcNow();
        await _epubHandler.PerformUpdateAsync(remoteMetadata.ContentId, timestamp,
            async (s, ct) =>
            {
                Stream downloadStream = await _apiClient.DownloadAsync(remoteMetadata.ReleaseAsset.Url, cancellationToken).ConfigureAwait(false);
                await using (downloadStream.ConfigureAwait(false))
                {
                    await downloadStream.CopyToAsync(s, cancellationToken).ConfigureAwait(false);
                }
            }, cancellationToken).ConfigureAwait(false);
    }
}
