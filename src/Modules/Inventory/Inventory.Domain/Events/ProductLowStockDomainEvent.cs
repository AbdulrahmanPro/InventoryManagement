using Users.Domain.Common;

namespace Inventory.Domain.Events;

public record ProductLowStockDomainEvent(
    Guid ProductId,
    int CurrentQuantity,
    int LowStockThreshold) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
