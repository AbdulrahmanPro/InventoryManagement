using RabbitMQ.Client;

namespace SharedKernel.Infrastructure.Messaging;

public interface IRabbitMqConnection : IAsyncDisposable
{
    IConnection Connection { get; }
    bool IsConnected { get; }
    Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default);
}