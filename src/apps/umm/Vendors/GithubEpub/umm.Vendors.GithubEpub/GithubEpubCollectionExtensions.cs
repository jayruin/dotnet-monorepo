using GithubApi;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using umm.Vendors.Abstractions;
using umm.Vendors.Common;

namespace umm.Vendors.GithubEpub;

public static class GithubEpubServiceCollectionExtensions
{
    public static IServiceCollection AddGithubEpub(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        IConfigurationSection configurationSection = configuration
            .GetSection(MediaVendorConstants.ConfigurationPrefix)
            .GetSection(GithubEpubOptions.Key);
        serviceCollection.Configure<GithubEpubOptions>(configurationSection);
        serviceCollection.AddHttpClient<IGithubApiClient, GithubApiClient>((hc, sp) =>
        {
            GithubEpubOptions options = sp.GetRequiredService<IOptionsSnapshot<GithubEpubOptions>>().Value;
            return new GithubApiClient(hc, options.AuthToken, options.UserAgent);
        }).AddStandardResilienceHandler();
        return serviceCollection
            .AddTransient<IMediaVendor, GithubEpubVendor>();
    }

    internal sealed class GithubEpubOptions
    {
        public static readonly string Key = GithubEpubVendor.Id.Replace("-", string.Empty);
        public string? AuthToken { get; set; }
        public string? UserAgent { get; set; }
    }
}
