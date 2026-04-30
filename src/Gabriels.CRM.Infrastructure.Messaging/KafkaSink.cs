using Confluent.Kafka;
using Gabriels.CRM.Shared.Options;
using Microsoft.Extensions.Options;
using Serilog.Core;
using Serilog.Events;
using System.Text.Json;

namespace Gabriels.CRM.Infrastructure.Messaging;

/// <summary>
/// Custom Serilog sink using Confluent.Kafka.
/// Replaces log4net.Kafka appender (Kafka brokers: 172.18.18.46:9092, 172.18.20.46:9092).
/// No stable NuGet Serilog Kafka sink exists — this implementation is equivalent.
/// Topic: velocity_app_topic (from KafkaOptions).
/// </summary>
public sealed class KafkaSink : ILogEventSink, IDisposable
{
    private readonly IProducer<Null, string> _producer;
    private readonly string _topic;

    public KafkaSink(KafkaOptions opts)
    {
        _topic = opts.Topic;
        var config = new ProducerConfig
        {
            BootstrapServers = opts.BootstrapServers,
            Acks = Acks.Leader,
            MessageTimeoutMs = 5000
        };
        _producer = new ProducerBuilder<Null, string>(config).Build();
    }

    public void Emit(LogEvent logEvent)
    {
        try
        {
            var message = new
            {
                Timestamp = logEvent.Timestamp.UtcDateTime,
                Level = logEvent.Level.ToString(),
                Message = logEvent.RenderMessage(),
                Properties = logEvent.Properties.ToDictionary(
                    p => p.Key,
                    p => p.Value.ToString()),
                Exception = logEvent.Exception?.ToString()
            };

            var json = JsonSerializer.Serialize(message);
            _producer.Produce(_topic, new Message<Null, string> { Value = json });
        }
        catch
        {
            // Never throw from a log sink
        }
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(5));
        _producer.Dispose();
    }
}
