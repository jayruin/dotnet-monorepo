using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Apps;

internal static class ConfigurationBuilderExtensions
{
    extension(IConfigurationBuilder configurationBuilder)
    {
        public IConfigurationBuilder AddAppsettingsFileConfigurationSources(string appName, string directoryPath)
        {
            configurationBuilder
                .AddIniFile(Path.Join(directoryPath, "appsettings.ini"), true, true)
                .AddIniFile(Path.Join(directoryPath, $"appsettings.{appName}.ini"), true, true);
            if (RuntimeFeature.IsDynamicCodeSupported)
            {
                configurationBuilder
                    .AddXmlFile(Path.Join(directoryPath, "appsettings.xml"), true, true)
                    .AddXmlFile(Path.Join(directoryPath, $"appsettings.{appName}.xml"), true, true);
            }
            configurationBuilder
                .AddJsonFile(Path.Join(directoryPath, "appsettings.json"), true, true)
                .AddJsonFile(Path.Join(directoryPath, $"appsettings.{appName}.json"), true, true);
            return configurationBuilder;
        }

        public IConfigurationBuilder AddConfiguredConfigurationSources(IConfiguration configuration)
        {
            foreach (IConfigurationSection configurationSection in configuration.GetSection("ConfigurationSources").GetChildren())
            {
                string? type = configurationSection["type"];
                if ("JsonFile".Equals(type, StringComparison.OrdinalIgnoreCase))
                {
                    PathConfigurationSource? configurationSource = configurationSection.Get<PathConfigurationSource>();
                    if (string.IsNullOrWhiteSpace(configurationSource?.Path)) continue;
                    configurationBuilder.AddJsonFile(configurationSource.Path, configurationSource.Optional, configurationSource.ReloadOnChange);
                }
                if ("XmlFile".Equals(type, StringComparison.OrdinalIgnoreCase) && RuntimeFeature.IsDynamicCodeSupported)
                {
                    PathConfigurationSource? configurationSource = configurationSection.Get<PathConfigurationSource>();
                    if (string.IsNullOrWhiteSpace(configurationSource?.Path)) continue;
                    configurationBuilder.AddXmlFile(configurationSource.Path, configurationSource.Optional, configurationSource.ReloadOnChange);
                }
                if ("IniFile".Equals(type, StringComparison.OrdinalIgnoreCase))
                {
                    PathConfigurationSource? configurationSource = configurationSection.Get<PathConfigurationSource>();
                    if (string.IsNullOrWhiteSpace(configurationSource?.Path)) continue;
                    configurationBuilder.AddIniFile(configurationSource.Path, configurationSource.Optional, configurationSource.ReloadOnChange);
                }
                if ("KeyPerFile".Equals(type, StringComparison.OrdinalIgnoreCase))
                {
                    PathConfigurationSource? configurationSource = configurationSection.Get<PathConfigurationSource>();
                    if (string.IsNullOrWhiteSpace(configurationSource?.Path)) continue;
                    configurationBuilder.AddKeyPerFile(configurationSource.Path, configurationSource.Optional, configurationSource.ReloadOnChange);
                }
            }
            return configurationBuilder;
        }
    }

    internal sealed class PathConfigurationSource
    {
        public string? Path { get; set; }
        public bool Optional { get; set; }
        public bool ReloadOnChange { get; set; }
    }
}
