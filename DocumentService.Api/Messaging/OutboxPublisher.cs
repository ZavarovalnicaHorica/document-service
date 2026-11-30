using System.Text;
using Confluent.Kafka;
using DocumentService.DataAccess.Data;
using DocumentService.Logic.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DocumentService.Api.Messaging;

public sealed class OutboxPublisher(
    IServiceScopeFactory scopeFactory,
    IProducer<string, string> producer,
    KafkaTopicInitializer topics,
    IOptions<KafkaOptions> kafkaOptions,
    TimeProvider timeProvider,
    ILogger<OutboxPublisher> logger) : BackgroundService
{
    private readonly KafkaOptions _options = kafkaOptions.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
            return;

        // Let the host finish starting before touching Kafka.
        await Task.Yield();

        try
        {
            await topics.EnsureTopicsAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        logger.LogInformation("Outbox publisher started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var published = 0;

            try
            {
                published = await PublishBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Publishing outbox messages failed; will retry.");
            }

            if (published == 0)
            {
                try
                {
                    await Task.Delay(Math.Max(200, _options.OutboxPollIntervalMs), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        try
        {
            producer.Flush(TimeSpan.FromSeconds(5));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Flushing the Kafka producer failed.");
        }
    }

    private async Task<int> PublishBatchAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocumentDbContext>();

        var batch = await db.OutboxMessages
            .Where(m => m.ProcessedAt == null)
            .OrderBy(m => m.CreatedAt)
            .Take(_options.PublishBatchSize)
            .ToListAsync(ct);

        var published = 0;

        foreach (var message in batch)
        {
            try
            {
                var kafkaMessage = new Message<string, string>
                {
                    Key = message.Key,
                    Value = message.PayloadJson,
                    Headers = new Headers
                    {
                        { "ce_id", Encoding.UTF8.GetBytes(message.Id.ToString()) },
                        { "ce_type", Encoding.UTF8.GetBytes(message.EventType) },
                        { "ce_specversion", Encoding.UTF8.GetBytes("1.0") }
                    }
                };

                await producer.ProduceAsync(message.Topic, kafkaMessage, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                message.RetryCount++;
                message.LastError = ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message;

                logger.LogWarning(
                    "Could not publish {EventType} {EventId} (attempt {Attempts}): {Reason}",
                    message.EventType,
                    message.Id,
                    message.RetryCount,
                    ex.Message);

                try
                {
                    await db.SaveChangesAsync(ct);
                }
                catch (Exception saveEx) when (saveEx is not OperationCanceledException)
                {
                    logger.LogWarning(saveEx, "Could not record the failed publish attempt.");
                }

                // Stop here to preserve per-claim event order; retry next loop.
                break;
            }

            message.ProcessedAt = timeProvider.GetUtcNow();
            message.RetryCount++;
            message.LastError = null;
            await db.SaveChangesAsync(ct);
            published++;

            logger.LogInformation("Published {EventType} {EventId} to {Topic}.", message.EventType, message.Id, message.Topic);
        }

        return published;
    }
}