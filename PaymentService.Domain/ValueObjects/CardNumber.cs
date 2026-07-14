using PaymentService.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Domain.ValueObjects;

/// <summary>
/// // 📌 VALUE OBJECT — Kart numarası
///  Luhn algoritması validasyoınu tek yerde 
///  ToString() her zaman maskelenmiş döner - günvelik
/// </summary>
public sealed class CardNumber : IEquatable<CardNumber>
{
    public string Value { get; }
    public string Masked => $"****-****-****-{Value[^4..]}";
    public CardNumber(string value)
    {
        Value = value;
    } 
    
    public static CardNumber Create(string value)
    {
        var digits = value.Replace("-", "").Replace(" ", "");
        if (digits.Length != 16)
        {
            throw new DomainException("Kart no 16 hanekli olmalıdır");
        }
        if (!digits.All(char.IsDigit))
        {
            throw new DomainException("KArt numarası sadece rakam içermelidir");
        }
        if (!IsValidLuhn(digits))
        {
            throw new DomainException("Geçersiz kart numarası (Luhn)");
        }

        return new CardNumber(value);
    }

    /// <summary>
    /// 📌 LUHN ALGORİTMASI —kart no validasyonu
    /// </summary>
    /// <param name="number">kart no</param>
    /// <returns></returns>
    private static bool IsValidLuhn(string number)
    {
        int sum = 0;
        bool alternate = false;

        for (int i = number.Length - 1; i >= 0; i--)
        {
            int n = int.Parse(number[i].ToString());
            if (alternate)
            {
                n *= 2;
                if (n > 9) n -= 9;
            }
             
            sum += n; 
            alternate = !alternate;
        }
        return sum % 10 == 0;
    }

    public bool Equals(CardNumber? other)
    {
        return other != null && Value == other.Value;
    } 
    public override bool Equals(object? obj) => Equals(obj as CardNumber);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Masked;

}
