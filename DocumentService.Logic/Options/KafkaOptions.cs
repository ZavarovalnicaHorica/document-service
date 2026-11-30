namespace DocumentService.Logic.Options;

public sealed class KafkaOptions
{
    public const string SectionName = "Kafka";
    
    /// <summary>Set to false to run the API without Kafka (events are still written to the outbox table).</summary>
    public bool Enabled { get; set; } = true;
    public bool EnsureTopics { get; init; } = true;
    public int TopicPartitions { get; init; } = 3;
    public short TopicReplicationFactor { get; init; } = 1;
    public string BootstrapServers { get; init; } = "localhost:9092";
    public string ClientId { get; init; } = "document-service";
    public bool AutoCreateTopics { get; init; } = true;
    public int PublishBatchSize { get; init; } = 20;
    public int OutboxPollIntervalMs { get; init; } = 1000;
    public string? SecurityProtocol { get; init; }
    public string? SaslMechanism { get; init; }
    public string? SaslUsername { get; init; }
    public string? SaslPassword { get; init; }
}