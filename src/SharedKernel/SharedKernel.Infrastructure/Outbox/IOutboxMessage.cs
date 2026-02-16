namespace SharedKernel.Infrastructure.Outbox;

public interface IOutboxMessage
{
    Guid Id { get; }
    string Type { get; }
    string Content { get; }
    DateTime OccurredOn { get; }
    DateTime? ProcessedOn { get; }
    string? Error { get; }
}