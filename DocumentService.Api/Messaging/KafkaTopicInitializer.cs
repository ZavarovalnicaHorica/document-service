using Confluent.Kafka;
using Confluent.Kafka.Admin;
using DocumentService.Logic.Options;
using Microsoft.Extensions.Options;

namespace DocumentService.Api.Messaging;

public sealed class KafkaTopicInitializer(
    IOptions<KafkaOptions> kafkaOptions,
    IOptions<EventOptions> eventOptions,
    ILogger<KafkaTopicInitializer> logger)
{
    private readonly KafkaOptions _kafka = kafkaOptions.Value;
    private readonly EventOptions _events = eventOptions.Value;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private bool _done;

    public async Task EnsureTopicsAsync(CancellationToken ct)
    {
        if (_done || !_kafka.EnsureTopics)
            return;

        await _gate.WaitAsync(ct);
        try
        {
            if (_done) return;

            var delaySeconds = 2.0;
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    using var admin = new AdminClientBuilder(KafkaConfigFactory.CreateAdminConfig(_kafka)).Build();
                    try
                    {
                        await admin.CreateTopicsAsync(
                            [new TopicSpecification { Name = _events.DocumentAddedTopic, NumPartitions = _kafka.TopicPartitions, ReplicationFactor = _kafka.TopicReplicationFactor }],
                            new CreateTopicsOptions { RequestTimeout = TimeSpan.FromSeconds(15) });
                    }
                    catch (CreateTopicsException ex) when (ex.Results.All(r => !r.Error.IsError || r.Error.Code == ErrorCode.TopicAlreadyExists))
                    {
                    }

                    _done = true;
                    logger.LogInformation("Kafka topic {Topic} is ready.", _events.DocumentAddedTopic);
                    return;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogWarning("Kafka is not ready yet ({Reason}). Retrying in {Delay}s.", ex.Message, delaySeconds);
                    await Task.Delay(TimeSpan.FromSeconds(delaySeconds), ct);
                    delaySeconds = Math.Min(30.0, delaySeconds * 2);
                }
            }
        }
        finally
        {
            _gate.Release();
        }
    }
}