using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedKernel.Infrastructure.Outbox;

public abstract class OutboxMessageBase : IOutboxMessage
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Type { get; set; } = string.Empty; // Full assembly name of event type

    [Required]
    [Column(TypeName = "nvarchar(max)")]
    public string Content { get; set; } = string.Empty; // JSON serialized event

    public DateTime OccurredOn { get; set; } = DateTime.UtcNow;

    public DateTime? ProcessedOn { get; set; }

    public string? Error { get; set; }
}