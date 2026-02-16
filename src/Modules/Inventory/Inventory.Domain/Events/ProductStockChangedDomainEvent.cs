using Inventory.Domain.Enums;
using Users.Domain.Common;

namespace Inventory.Domain.Events;

public record ProductStockChangedDomainEvent(
    Guid ProductId,
    int OldQuantity,
    int NewQuantity,
    StockChangeReason Reason) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
