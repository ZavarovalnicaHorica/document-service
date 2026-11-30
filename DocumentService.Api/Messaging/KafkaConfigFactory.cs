using Confluent.Kafka;
using DocumentService.Logic.Options;

namespace DocumentService.Api.Messaging;

public static class KafkaConfigFactory
{
    public static ProducerConfig CreateProducerConfig(KafkaOptions opts)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = opts.BootstrapServers,
            ClientId = opts.ClientId,
            Acks = Acks.All,
            EnableIdempotence = true
        };
        ApplySecurity(config, opts);
        return config;
    }

    public static AdminClientConfig CreateAdminConfig(KafkaOptions opts)
    {
        var config = new AdminClientConfig
        {
            BootstrapServers = opts.BootstrapServers,
            ClientId = $"{opts.ClientId}-admin"
        };
        ApplySecurity(config, opts);
        return config;
    }

    private static void ApplySecurity(ClientConfig config, KafkaOptions opts)
    {
        if (Enum.TryParse<SecurityProtocol>(opts.SecurityProtocol, true, out var protocol))
            config.SecurityProtocol = protocol;
        if (Enum.TryParse<SaslMechanism>(opts.SaslMechanism, true, out var mechanism))
            config.SaslMechanism = mechanism;
        if (!string.IsNullOrWhiteSpace(opts.SaslUsername))
            config.SaslUsername = opts.SaslUsername;
        if (!string.IsNullOrWhiteSpace(opts.SaslPassword))
            config.SaslPassword = opts.SaslPassword;
    }
}