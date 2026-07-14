namespace PaymentService.Domain.Common;

public abstract class DomainEvent
{
    public Guid EventId { get; set; }
    public DateTime OccurredAt { get; set; }
}
