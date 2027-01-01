using ServiceDefaults;

namespace Notifications.Api.Email;

internal static class EmailSetup
{
    public static IHostApplicationBuilder AddEmail(this IHostApplicationBuilder builder)
    {
        IConfigurationSection email = builder.Configuration.GetSection("Email");

        builder.Services
            .AddFluentEmail(email.GetRequiredValue("FromAddress"), email["FromName"])
            .AddMailKitSender()
            .AddLiquidRendererWithEmbedded(static options =>
            {
                options.TemplateOptions = options.TemplateOptions.ToBuilder()
                    .WithStrictVariables()
                    .WithStrictFilters()
                    .Build();
            });

        return builder;
    }
}
