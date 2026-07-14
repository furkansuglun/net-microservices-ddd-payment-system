using PaymentService.Domain.Exceptions;

namespace PaymentService.Domain.ValueObjects;

/// <summary>
/// 
// 📌 VALUE OBJECT — Para birimi
// NEDEN? decimal yerine Money kullanırsak: 
// 1. valisayon tek yerde - DRY prensibi 
// 2. Para birimi kaybolmaz.
// 3. Fakrlı para birimleri toplanamaz

//SOLID-SRP : Sadece para birimi mantığı
/// </summary>
public sealed class Money : IEquatable<Money>
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    // 📌 FACTORY METHOD — kontrollü oluşturma
    public static Money Create(decimal amount, string currency)
    {
        if (amount < 0)
        {
            throw new DomainException("Tutar sıfırdan büyük olmalı");
        }
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
        {
            throw new DomainException("Geçersiz para birimi");
        }
        return new Money(amount, currency.ToUpperInvariant());
    }

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new DomainException("fakrlı para  birimleri toplanamaz");
        }
        return new Money(Amount + other.Amount, Currency);
    }

    public bool Equals(Money? other)
    {
        return other != null && Amount == other.Amount && Currency == other.Currency;
    }

    public override bool Equals(object? obj)
    {
        return base.Equals(obj as Money);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Amount, Currency);
    }

    public override string ToString()
    {
        return $"{Amount} {Currency}";
    }
}
