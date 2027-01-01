using Microsoft.Extensions.Configuration;

namespace ServiceDefaults;

public static class ConfigurationExtensions
{
    public static string GetRequiredValue(this IConfiguration configuration, string key)
    {
        IConfigurationSection section = configuration.GetSection(key);

        return section.Value
            ?? throw new InvalidOperationException($"{section.Path} is required.");
    }
}
