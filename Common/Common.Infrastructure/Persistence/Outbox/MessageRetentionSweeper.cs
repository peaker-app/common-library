using Common.Application.Abstractions;
using Common.Infrastructure.Persistence.Idempotency;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Common.Infrastructure.Persistence.Outbox;

public sealed class MessageRetentionSweeper<TContext>(
    IServiceScopeFactory scopeFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<OutboxOptions> options,
    ILogger<MessageRetentionSweeper<TContext>> logger) : BackgroundService
    where TContext : DbContext
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(options.Value.RetentionSweepInterval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
#pragma warning disable CA1031
            try
            {
                await SweepAsync(stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Message retention sweep failed");
            }
#pragma warning restore CA1031
        }
    }

    private async Task SweepAsync(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
        TContext context = scope.ServiceProvider.GetRequiredService<TContext>();
        DateTime before = dateTimeProvider.UtcNow - options.Value.Retention;

        int published = await PurgePublishedAsync(context, before, cancellationToken);
        int consumed = await PurgeConsumedAsync(context, before, cancellationToken);

        if (published + consumed > 0)
        {
            logger.LogInformation(
                "Purged {PublishedCount} published and {ConsumedCount} consumed messages",
                published,
                consumed);
        }
    }

    private static Task<int> PurgePublishedAsync(
        TContext context,
        DateTime before,
        CancellationToken cancellationToken) =>
        context.Set<OutboxMessage>()
            .Where(message => message.ProcessedAtUtc != null && message.ProcessedAtUtc < before)
            .ExecuteDeleteAsync(cancellationToken);

    private static Task<int> PurgeConsumedAsync(
        TContext context,
        DateTime before,
        CancellationToken cancellationToken) =>
        context.Model.FindEntityType(typeof(ProcessedMessage)) is null
            ? Task.FromResult(0)
            : context.Set<ProcessedMessage>()
                .Where(message => message.ProcessedAtUtc < before)
                .ExecuteDeleteAsync(cancellationToken);
}
