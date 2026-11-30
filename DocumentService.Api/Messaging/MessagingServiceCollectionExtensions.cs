using Confluent.Kafka;
using DocumentService.Logic.Options;
using Microsoft.Extensions.Options;

namespace DocumentService.Api.Messaging;

public static class MessagingServiceCollectionExtensions
{
    public static IServiceCollection AddKafkaOutbox(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<KafkaOptions>(config.GetSection(KafkaOptions.SectionName));
        services.Configure<EventOptions>(config.GetSection(EventOptions.SectionName));

        var kafka = config.GetSection(KafkaOptions.SectionName).Get<KafkaOptions>() ?? new KafkaOptions();
        if (!kafka.Enabled)
            return services;

        services.AddSingleton<KafkaTopicInitializer>();
        services.AddSingleton<IProducer<string, string>>(sp =>
        {
            var opts = sp.GetRequiredService<IOptions<KafkaOptions>>().Value;
            var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Kafka.Producer");
            return new ProducerBuilder<string, string>(KafkaConfigFactory.CreateProducerConfig(opts))
                .SetErrorHandler((_, error) => logger.LogWarning("Kafka producer: {Reason}", error.Reason))
                .Build();
        });

        services.AddHostedService<OutboxPublisher>();
        return services;
    }
}