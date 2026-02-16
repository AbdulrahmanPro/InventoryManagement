using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using SharedKernel.IntegrationEvents;
using SharedKernel.Infrastructure.Messaging;

namespace SharedKernel.Infrastructure.Outbox;

public abstract class OutboxPublisherBase<TDbContext> : BackgroundService
    where TDbContext : class
{
    private readonly IServiceProvider _services;
    private readonly IRabbitMqConnection _rabbitMqConnection;
    private readonly ILogger<OutboxPublisherBase<TDbContext>> _logger;
    private readonly OutboxOptions _options;

    protected OutboxPublisherBase(
        IServiceProvider services,
        IRabbitMqConnection rabbitMqConnection,
        IOptions<OutboxOptions> options,
        ILogger<OutboxPublisherBase<TDbContext>> logger)
    {
        _services = services;
        _rabbitMqConnection = rabbitMqConnection;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox Publisher started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishPendingMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing outbox messages.");
            }

            await Task.Delay(_options.PollingInterval, stoppingToken);
        }

        _logger.LogInformation("Outbox Publisher stopped.");
    }

    private async Task PublishPendingMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope = _services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TDbContext>();

        var messages = await GetUnprocessedMessagesAsync(dbContext, _options.BatchSize, cancellationToken);
        if (!messages.Any())
            return;

        foreach (var message in messages)
        {
            try
            {
                await PublishToBrokerAsync(message, cancellationToken);
                await MarkAsProcessedAsync(dbContext, message.Id, null, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish outbox message {MessageId}.", message.Id);
                await MarkAsProcessedAsync(dbContext, message.Id, ex.Message, cancellationToken);
            }
        }

        await SaveChangesAsync(dbContext, cancellationToken);
    }

    protected abstract Task<List<IOutboxMessage>> GetUnprocessedMessagesAsync(
        TDbContext dbContext,
        int batchSize,
        CancellationToken cancellationToken);

    protected abstract Task MarkAsProcessedAsync(
        TDbContext dbContext,
        Guid messageId,
        string? error,
        CancellationToken cancellationToken);

    protected abstract Task SaveChangesAsync(
        TDbContext dbContext,
        CancellationToken cancellationToken);

    private async Task PublishToBrokerAsync(IOutboxMessage message, CancellationToken cancellationToken)
    {
        var eventType = Type.GetType(message.Type);
        if (eventType == null)
        {
            _logger.LogWarning("Could not resolve event type {Type} for message {MessageId}", message.Type, message.Id);
            return;
        }

        if (JsonSerializer.Deserialize(message.Content, eventType) is not IIntegrationEvent integrationEvent)
        {
            _logger.LogWarning("Failed to deserialize message {MessageId} to type {Type}", message.Id, message.Type);
            return;
        }

        var routingKey = GetRoutingKeyForEvent(integrationEvent);
        var exchangeName = _options.ExchangeName;

        await using var channel = await _rabbitMqConnection.CreateChannelAsync(cancellationToken);
        await channel.ExchangeDeclareAsync(
            exchange: exchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        var body = Encoding.UTF8.GetBytes(message.Content);
        var properties = new BasicProperties
        {
            Persistent = true,
            MessageId = message.Id.ToString(),
            Type = message.Type,
            Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
        };

        await channel.BasicPublishAsync(
            exchange: exchangeName,
            routingKey: routingKey,
            mandatory: false,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);

        _logger.LogDebug("Published outbox message {MessageId} to exchange {Exchange} with routing key {RoutingKey}",
            message.Id, exchangeName, routingKey);
    }

    protected virtual string GetRoutingKeyForEvent(IIntegrationEvent @event)
    {
        // Default: use event name as routing key
        return @event.GetType().Name;
    }
}

public class OutboxOptions
{
    public int BatchSize { get; set; } = 100;
    public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(5);
    public string ExchangeName { get; set; } = "integration_events";
}