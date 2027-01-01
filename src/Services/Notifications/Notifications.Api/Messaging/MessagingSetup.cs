using JasperFx;
using JasperFx.CodeGeneration;

using Notifications.Api.Database;

using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Persistence;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

namespace Notifications.Api.Messaging;

internal static class MessagingSetup
{
    public static IHostApplicationBuilder AddMessaging(this IHostApplicationBuilder builder)
    {
        return builder.UseWolverine(static options =>
        {
            // There are no application handlers to compile at runtime.
            options.CodeGeneration.TypeLoadMode = TypeLoadMode.Static;

            options
                .UseRabbitMqUsingNamedConnection("rabbitmq")
                .UseSenderConnectionOnly()
                .DisableSystemRequestReplyQueueDeclaration()
                .ConfigureChannelCreation(static channel =>
                {
                    // Wait for broker acknowledgement before the outbox considers a send successful.
                    channel.PublisherConfirmationsEnabled = true;
                    channel.PublisherConfirmationTrackingEnabled = true;
                });

            options.PersistMessagesWithPostgresqlUsingNamedConnection(DatabaseSetup.ConnectionName, Schemas.Wolverine);
            options.AutoBuildMessageStorageOnStartup = AutoCreate.CreateOrUpdate;

            // Aspire enables EF Core retries. Eager middleware would open a transaction outside that strategy.
            options.UseEntityFrameworkCoreTransactions(TransactionMiddlewareMode.Lightweight);

            options.Policies.UseDurableInboxOnAllListeners();
            options.Policies.UseDurableOutboxOnAllSendingEndpoints();
        });
    }
}
