using Apps;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.CommandLine;
using System.Threading;
using System.Threading.Tasks;
using umm.IndexCacheManagement;

namespace umm.App;

internal static class IndexCacheCli
{
    public static Command CreateCommand()
    {
        return new("ic", "Manage indexes and caches.")
        {
            CreateRebuildCommand(),
            CreateUpdateCommand(),
            CreateDeleteCommand(),
            CreateClearCommand(),
        };
    }

    private static Command CreateRebuildCommand()
    {
        Argument<IEnumerable<string>> vendorIdsArgument = new("vendorIds")
        {
            DefaultValueFactory = _ => [],
        };
        Option<bool> searchIndexOption = CreateSearchIndexOption();
        Option<bool> exportCacheOption = CreateExportCacheOption();
        Option<bool> hashCacheOption = CreateHashCacheOption();
        Command command = new("rebuild")
        {
            vendorIdsArgument,
            searchIndexOption,
            exportCacheOption,
            hashCacheOption,
        };
        command.SetAction((parseResult, cancellationToken) => CliEndpoint.ExecuteAsync(
            sp => HandleRebuildCommandAsync(sp,
                parseResult.GetRequiredValue(vendorIdsArgument),
                parseResult.GetRequiredValue(searchIndexOption),
                parseResult.GetRequiredValue(exportCacheOption),
                parseResult.GetRequiredValue(hashCacheOption),
                cancellationToken),
            initializeServices: Initializations.InitializeServices));
        return command;
    }

    private static Task HandleRebuildCommandAsync(IServiceProvider serviceProvider,
        IEnumerable<string> vendorIds, bool handleSearchIndex, bool handleExportCache, bool handleHashCache,
        CancellationToken cancellationToken)
    {
        IndexCacheFlags flags = IndexCacheFlags.None;
        if (handleSearchIndex) flags |= IndexCacheFlags.SearchIndex;
        if (handleExportCache) flags |= IndexCacheFlags.ExportCache;
        if (handleHashCache) flags |= IndexCacheFlags.HashCache;
        IIndexCacheManager indexCacheManager = serviceProvider.GetRequiredService<IIndexCacheManager>();
        return indexCacheManager.RebuildAsync(vendorIds, flags, cancellationToken);
    }

    private static Command CreateUpdateCommand()
    {
        Argument<string> vendorIdArgument = new("vendorId");
        Argument<IEnumerable<string>> contentIdsArgument = new("contentIds");
        Option<bool> searchIndexOption = CreateSearchIndexOption();
        Option<bool> exportCacheOption = CreateExportCacheOption();
        Option<bool> hashCacheOption = CreateHashCacheOption();
        Command command = new("update")
        {
            vendorIdArgument,
            contentIdsArgument,
            searchIndexOption,
            exportCacheOption,
            hashCacheOption,
        };
        command.SetAction((parseResult, cancellationToken) => CliEndpoint.ExecuteAsync(
            sp => HandleUpdateCommandAsync(sp,
                parseResult.GetRequiredValue(vendorIdArgument),
                parseResult.GetRequiredValue(contentIdsArgument),
                parseResult.GetRequiredValue(searchIndexOption),
                parseResult.GetRequiredValue(exportCacheOption),
                parseResult.GetRequiredValue(hashCacheOption),
                cancellationToken),
            initializeServices: Initializations.InitializeServices));
        return command;
    }

    private static Task HandleUpdateCommandAsync(IServiceProvider serviceProvider,
        string vendorId, IEnumerable<string> contentIds, bool handleSearchIndex, bool handleExportCache, bool handleHashCache,
        CancellationToken cancellationToken)
    {
        IndexCacheFlags flags = IndexCacheFlags.None;
        if (handleSearchIndex) flags |= IndexCacheFlags.SearchIndex;
        if (handleExportCache) flags |= IndexCacheFlags.ExportCache;
        if (handleHashCache) flags |= IndexCacheFlags.HashCache;
        IIndexCacheManager indexCacheManager = serviceProvider.GetRequiredService<IIndexCacheManager>();
        return indexCacheManager.UpdateAsync(vendorId, contentIds, flags, cancellationToken);
    }

    private static Command CreateDeleteCommand()
    {
        Argument<string> vendorIdArgument = new("vendorId");
        Argument<IEnumerable<string>> contentIdsArgument = new("contentIds");
        Option<bool> searchIndexOption = CreateSearchIndexOption();
        Option<bool> exportCacheOption = CreateExportCacheOption();
        Option<bool> hashCacheOption = CreateHashCacheOption();
        Command command = new("delete")
        {
            vendorIdArgument,
            contentIdsArgument,
            searchIndexOption,
            exportCacheOption,
            hashCacheOption,
        };
        command.SetAction((parseResult, cancellationToken) => CliEndpoint.ExecuteAsync(
            sp => HandleDeleteCommandAsync(sp,
                parseResult.GetRequiredValue(vendorIdArgument),
                parseResult.GetRequiredValue(contentIdsArgument),
                parseResult.GetRequiredValue(searchIndexOption),
                parseResult.GetRequiredValue(exportCacheOption),
                parseResult.GetRequiredValue(hashCacheOption),
                cancellationToken),
            initializeServices: Initializations.InitializeServices));
        return command;
    }

    private static Task HandleDeleteCommandAsync(IServiceProvider serviceProvider,
        string vendorId, IEnumerable<string> contentIds, bool handleSearchIndex, bool handleExportCache, bool handleHashCache,
        CancellationToken cancellationToken)
    {
        IndexCacheFlags flags = IndexCacheFlags.None;
        if (handleSearchIndex) flags |= IndexCacheFlags.SearchIndex;
        if (handleExportCache) flags |= IndexCacheFlags.ExportCache;
        if (handleHashCache) flags |= IndexCacheFlags.HashCache;
        IIndexCacheManager indexCacheManager = serviceProvider.GetRequiredService<IIndexCacheManager>();
        return indexCacheManager.DeleteAsync(vendorId, contentIds, flags, cancellationToken);
    }

    private static Command CreateClearCommand()
    {
        Argument<string> vendorIdArgument = new("vendorId");
        Option<bool> searchIndexOption = CreateSearchIndexOption();
        Option<bool> exportCacheOption = CreateExportCacheOption();
        Option<bool> hashCacheOption = CreateHashCacheOption();
        Command command = new("clear")
        {
            vendorIdArgument,
            searchIndexOption,
            exportCacheOption,
            hashCacheOption,
        };
        command.SetAction((parseResult, cancellationToken) => CliEndpoint.ExecuteAsync(
            sp => HandleClearCommandAsync(sp,
                parseResult.GetRequiredValue(vendorIdArgument),
                parseResult.GetRequiredValue(searchIndexOption),
                parseResult.GetRequiredValue(exportCacheOption),
                parseResult.GetRequiredValue(hashCacheOption),
                cancellationToken),
            initializeServices: Initializations.InitializeServices));
        return command;
    }

    private static Task HandleClearCommandAsync(IServiceProvider serviceProvider,
        string vendorId, bool handleSearchIndex, bool handleExportCache, bool handleHashCache,
        CancellationToken cancellationToken)
    {
        IndexCacheFlags flags = IndexCacheFlags.None;
        if (handleSearchIndex) flags |= IndexCacheFlags.SearchIndex;
        if (handleExportCache) flags |= IndexCacheFlags.ExportCache;
        if (handleHashCache) flags |= IndexCacheFlags.HashCache;
        IIndexCacheManager indexCacheManager = serviceProvider.GetRequiredService<IIndexCacheManager>();
        return indexCacheManager.ClearAsync(vendorId, flags, cancellationToken);
    }

    private static Option<bool> CreateSearchIndexOption() => new("--search-index", "-s")
    {
        DefaultValueFactory = _ => false,
    };

    private static Option<bool> CreateExportCacheOption() => new("--export-cache", "-e")
    {
        DefaultValueFactory = _ => false,
    };

    private static Option<bool> CreateHashCacheOption() => new("--hash-cache", "-a")
    {
        DefaultValueFactory = _ => false,
    };
}
