using System.Reflection;

namespace PaymentService.Domain.Common;

// 📌 AGGREGATE ROOT BASE CLASS
/// <summary>
///  DDD de her aggregate root bu sınıtan türer
///  Domain event toplama mekanizması burada
///  
/// DDD'nin temel yapı taşları:
//Entity — kimliği olan nesne(Payment, Merchant)
//Value Object — değeriyle var olan nesne(Money, CardNumber)
//Aggregate Root — domain nesnelerinin giriş kapısı
//Domain Event — önemli bir şey olduğunda fırlatılan olay
//Repository — entity'leri saklama/getirme soyutlaması
//Domain Service — birden fazla entity'yi ilgilendiren iş mantığı

/// </summary>

public abstract class AggregateRoot
{
    private readonly List<DomainEvent> _domainEvents = new();    
    
    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvets() { _domainEvents.Clear(); }
}
