using ImgProj.Covers;
using ImgProj.Exporting;
using ImgProj.Loading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using umm.Vendors.Abstractions;

namespace umm.Vendors.ImgProj;

public static class ImgProjServiceCollectionExtensions
{
    public static IServiceCollection AddImgProj(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.TryAddTransient<IImgProjectLoader, ImgProjectLoader>();
        return serviceCollection
            .AddTransient<ICoverGenerator, CoverGenerator>()
            .AddTransient<ICoverResolver, CoverResolver>()
            .AddTransient<IDirectoryExporter, Epub3Exporter>()
            .AddTransient<IDirectoryExporter, CbzExporter>()
            .AddTransient<IExporter, Epub3Exporter>()
            .AddTransient<IExporter, CbzExporter>()
            .AddTransient<IExporter, JpegCoverExporter>()
            .AddTransient<IExporter, PngCoverExporter>()
            .AddTransient<IExporter, WebpCoverExporter>()
            .AddTransient<IMediaVendor, ImgProjVendor>();
    }
}
