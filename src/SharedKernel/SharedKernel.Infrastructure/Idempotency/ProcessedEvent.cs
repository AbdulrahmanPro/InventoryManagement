using System.ComponentModel.DataAnnotations;

namespace SharedKernel.Infrastructure.Idempotency;

public class ProcessedEvent
{
    [Key]
    public Guid EventId { get; set; }

    [Required]
    [MaxLength(255)]
    public string EventType { get; set; } = string.Empty;

    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}