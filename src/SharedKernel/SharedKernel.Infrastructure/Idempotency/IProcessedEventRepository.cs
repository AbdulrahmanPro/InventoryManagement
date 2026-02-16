namespace SharedKernel.Infrastructure.Idempotency;

public interface IProcessedEventRepository
{
    Task<bool> IsEventProcessedAsync(Guid eventId, CancellationToken cancellationToken = default);
    Task MarkEventAsProcessedAsync(Guid eventId, string eventType, CancellationToken cancellationToken = default);
}