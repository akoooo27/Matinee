using Identity.Api.Database;

using JasperFx;
using JasperFx.CodeGeneration;

using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Persistence;
using Wolverine.Postgresql;

namespace Identity.Api.Messaging;

internal static class MessagingSetup
{
    public static IHostApplicationBuilder AddMessaging(this IHostApplicationBuilder builder)
    {
        return builder.UseWolverine(static options =>
        {
            // There are no application handlers to compile at runtime.
            options.CodeGeneration.TypeLoadMode = TypeLoadMode.Static;

            options.PersistMessagesWithPostgresqlUsingNamedConnection(DatabaseSetup.ConnectionName, Schemas.Wolverine);
            options.AutoBuildMessageStorageOnStartup = AutoCreate.CreateOrUpdate;

            // Aspire enables EF Core retries. Eager middleware would open a transaction outside that strategy.
            options.UseEntityFrameworkCoreTransactions(TransactionMiddlewareMode.Lightweight);

            options.Policies.UseDurableInboxOnAllListeners();
            options.Policies.UseDurableOutboxOnAllSendingEndpoints();
        });
    }
}
